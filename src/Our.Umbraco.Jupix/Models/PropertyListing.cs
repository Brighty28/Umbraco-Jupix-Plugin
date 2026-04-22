namespace Our.Umbraco.Jupix.Models;

/// <summary>
/// A property listing from the JUPIX feed.
/// </summary>
public class PropertyListing
{
    /// <summary>
    /// JUPIX-assigned unique identifier for the property.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Agent's internal reference number.
    /// </summary>
    public string? Reference { get; set; }

    public ListingTransaction Transaction { get; set; } = ListingTransaction.Sale;
    public ListingStatus Status { get; set; } = ListingStatus.Available;

    public string? DisplayAddress { get; set; }
    public Address Address { get; set; } = new();

    public decimal? Price { get; set; }
    public string? PriceQualifier { get; set; }
    public string? Currency { get; set; } = "GBP";

    public int? Bedrooms { get; set; }
    public int? Bathrooms { get; set; }
    public int? Receptions { get; set; }

    public string? PropertyType { get; set; }
    public string? Tenure { get; set; }

    public string? Summary { get; set; }
    public string? Description { get; set; }

    public List<string> Features { get; set; } = new();
    public List<Media> Media { get; set; } = new();

    public DateTime? AvailableFrom { get; set; }
    public DateTime? CreatedDate { get; set; }
    public DateTime? LastUpdated { get; set; }

    /// <summary>
    /// The primary (first photo) image URL if any, otherwise null.
    /// </summary>
    public string? PrimaryImageUrl =>
        Media.Where(m => m.Type == MediaType.Photo)
             .OrderBy(m => m.SortOrder)
             .FirstOrDefault()?.Url;
}

public enum ListingTransaction
{
    Sale,
    Lettings,
}

public enum ListingStatus
{
    Available,
    UnderOffer,
    Sold,
    Let,
    Withdrawn,
}
