using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Our.Umbraco.Jupix.Configuration;
using Our.Umbraco.Jupix.Models;

namespace Our.Umbraco.Jupix.Services;

/// <summary>
/// Default implementation of <see cref="IJupixService"/>. Fetches and caches
/// listings in memory; delta-guards on the feed content hash so identical
/// payloads are not re-parsed.
/// </summary>
public class JupixService : IJupixService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IJupixFeedParser _parser;
    private readonly IOptionsMonitor<JupixOptions> _options;
    private readonly ILogger<JupixService> _logger;

    private readonly SemaphoreSlim _syncLock = new(1, 1);
    private IReadOnlyList<PropertyListing> _cache = Array.Empty<PropertyListing>();
    private Dictionary<string, PropertyListing> _cacheById = new(StringComparer.OrdinalIgnoreCase);
    private string? _lastHash;

    public JupixService(
        IHttpClientFactory httpClientFactory,
        IJupixFeedParser parser,
        IOptionsMonitor<JupixOptions> options,
        ILogger<JupixService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _parser = parser;
        _options = options;
        _logger = logger;
    }

    public DateTime? LastSyncedAt { get; private set; }

    public Task<IReadOnlyList<PropertyListing>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_cache);

    public Task<PropertyListing?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        _cacheById.TryGetValue(id, out var listing);
        return Task.FromResult(listing);
    }

    public async Task<int> SyncNowAsync(CancellationToken cancellationToken = default)
    {
        var opts = _options.CurrentValue;
        if (string.IsNullOrWhiteSpace(opts.FeedUrl))
        {
            _logger.LogWarning("Jupix:FeedUrl is not configured; skipping sync");
            return 0;
        }

        await _syncLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            using var client = _httpClientFactory.CreateClient(nameof(JupixService));
            client.Timeout = TimeSpan.FromSeconds(opts.HttpTimeoutSeconds);

            using var request = new HttpRequestMessage(HttpMethod.Get, opts.FeedUrl);
            if (!string.IsNullOrWhiteSpace(opts.ApiKey))
            {
                request.Headers.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", opts.ApiKey);
            }

            _logger.LogInformation("Fetching JUPIX feed from {Url}", opts.FeedUrl);
            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            var feed = await _parser.ParseAsync(content, cancellationToken).ConfigureAwait(false);

            if (!string.IsNullOrEmpty(_lastHash)
                && string.Equals(_lastHash, feed.ContentHash, StringComparison.Ordinal))
            {
                _logger.LogDebug("JUPIX feed unchanged since last sync (hash {Hash}); skipping update",
                    feed.ContentHash);
                LastSyncedAt = DateTime.UtcNow;
                return _cache.Count;
            }

            _cache = feed.Listings;
            _cacheById = feed.Listings.ToDictionary(l => l.Id, StringComparer.OrdinalIgnoreCase);
            _lastHash = feed.ContentHash;
            LastSyncedAt = DateTime.UtcNow;

            _logger.LogInformation("JUPIX sync complete: {Count} listings loaded", _cache.Count);
            return _cache.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "JUPIX sync failed");
            throw;
        }
        finally
        {
            _syncLock.Release();
        }
    }
}
