using Our.Umbraco.Jupix.Models;

namespace Our.Umbraco.Jupix.Services;

/// <summary>
/// Primary consumer-facing API for accessing JUPIX property data.
/// </summary>
public interface IJupixService
{
    /// <summary>
    /// Returns all cached listings. Does not trigger a fetch.
    /// </summary>
    Task<IReadOnlyList<PropertyListing>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a single listing by its JUPIX id, or null if not found in cache.
    /// </summary>
    Task<PropertyListing?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// UTC timestamp of the last successful sync, or null if none has run.
    /// </summary>
    DateTime? LastSyncedAt { get; }

    /// <summary>
    /// Forces a feed fetch now, bypassing the scheduled interval.
    /// Returns the number of listings loaded.
    /// </summary>
    Task<int> SyncNowAsync(CancellationToken cancellationToken = default);
}
