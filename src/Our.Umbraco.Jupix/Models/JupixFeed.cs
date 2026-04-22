namespace Our.Umbraco.Jupix.Models;

/// <summary>
/// The result of parsing a JUPIX feed fetch.
/// </summary>
public class JupixFeed
{
    public DateTime FetchedAt { get; set; } = DateTime.UtcNow;
    public IReadOnlyList<PropertyListing> Listings { get; set; } = Array.Empty<PropertyListing>();

    /// <summary>
    /// ETag or content hash used by the service to detect feed deltas.
    /// </summary>
    public string? ContentHash { get; set; }
}
