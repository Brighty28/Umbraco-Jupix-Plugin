namespace Our.Umbraco.Jupix.Configuration;

/// <summary>
/// Strongly-typed configuration for the JUPIX integration.
/// Bound from the "Jupix" section of appsettings.json.
/// </summary>
public class JupixOptions
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Jupix";

    /// <summary>
    /// The URL to the JUPIX property feed (XML or JSON).
    /// </summary>
    public string FeedUrl { get; set; } = string.Empty;

    /// <summary>
    /// Optional API key / bearer token for feeds that require authentication.
    /// Sent as an "Authorization: Bearer" header when non-empty.
    /// </summary>
    public string? ApiKey { get; set; }

    /// <summary>
    /// How often the background service polls the feed, in minutes.
    /// </summary>
    public int SyncIntervalMinutes { get; set; } = 30;

    /// <summary>
    /// Whether to run the background sync service. Disable in local dev if desired.
    /// </summary>
    public bool EnableBackgroundSync { get; set; } = true;

    /// <summary>
    /// HTTP request timeout for feed fetches, in seconds.
    /// </summary>
    public int HttpTimeoutSeconds { get; set; } = 60;
}
