using Our.Umbraco.Jupix.Models;

namespace Our.Umbraco.Jupix.Services;

/// <summary>
/// Parses a raw feed payload into strongly-typed property listings.
/// Register a custom implementation to support non-standard JUPIX exports.
/// </summary>
public interface IJupixFeedParser
{
    /// <summary>
    /// Parse the feed content (UTF-8 encoded string) into a <see cref="JupixFeed"/>.
    /// </summary>
    Task<JupixFeed> ParseAsync(string content, CancellationToken cancellationToken = default);
}
