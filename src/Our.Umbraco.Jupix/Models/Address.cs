namespace Our.Umbraco.Jupix.Models;

/// <summary>
/// Postal address for a property listing.
/// </summary>
public class Address
{
    public string? Line1 { get; set; }
    public string? Line2 { get; set; }
    public string? Town { get; set; }
    public string? County { get; set; }
    public string? Postcode { get; set; }
    public string? Country { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    /// <summary>
    /// Returns a single-line display form of the address, skipping empty parts.
    /// </summary>
    public string ToDisplayString()
    {
        var parts = new[] { Line1, Line2, Town, County, Postcode, Country }
            .Where(p => !string.IsNullOrWhiteSpace(p));
        return string.Join(", ", parts);
    }
}
