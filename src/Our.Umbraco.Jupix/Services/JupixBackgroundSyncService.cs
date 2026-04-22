using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Our.Umbraco.Jupix.Configuration;

namespace Our.Umbraco.Jupix.Services;

/// <summary>
/// Background service that periodically calls <see cref="IJupixService.SyncNowAsync"/>
/// on the interval configured in <see cref="JupixOptions.SyncIntervalMinutes"/>.
/// </summary>
public class JupixBackgroundSyncService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly IOptionsMonitor<JupixOptions> _options;
    private readonly ILogger<JupixBackgroundSyncService> _logger;

    public JupixBackgroundSyncService(
        IServiceProvider services,
        IOptionsMonitor<JupixOptions> options,
        ILogger<JupixBackgroundSyncService> logger)
    {
        _services = services;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.CurrentValue.EnableBackgroundSync)
        {
            _logger.LogInformation("JUPIX background sync is disabled via configuration");
            return;
        }

        // Small startup delay so Umbraco has time to boot before we hit the network.
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<IJupixService>();
                await service.SyncNowAsync(stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                // Swallow and retry on the next tick — we never want the host to crash
                // because the remote feed had a blip.
                _logger.LogError(ex, "JUPIX background sync tick failed; will retry next interval");
            }

            var interval = Math.Max(1, _options.CurrentValue.SyncIntervalMinutes);
            try
            {
                await Task.Delay(TimeSpan.FromMinutes(interval), stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}
