using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using Our.Umbraco.Jupix.Models;

namespace Our.Umbraco.Jupix.Services;

/// <summary>
/// Default XML parser for JUPIX property feeds. Handles the common element names
/// produced by JUPIX exports; override individual methods (or replace the whole
/// parser) to support custom schemas.
/// </summary>
public class JupixXmlFeedParser : IJupixFeedParser
{
    private readonly ILogger<JupixXmlFeedParser> _logger;

    public JupixXmlFeedParser(ILogger<JupixXmlFeedParser> logger)
    {
        _logger = logger;
    }

    public Task<JupixFeed> ParseAsync(string content, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return Task.FromResult(new JupixFeed { ContentHash = string.Empty });
        }

        XDocument doc;
        try
        {
            doc = XDocument.Parse(content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse JUPIX feed XML");
            throw;
        }

        var root = doc.Root;
        var listings = new List<PropertyListing>();

        if (root is not null)
        {
            // JUPIX feeds typically use <property> or <listing> elements.
            var items = root.Descendants()
                .Where(e => string.Equals(e.Name.LocalName, "property", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(e.Name.LocalName, "listing", StringComparison.OrdinalIgnoreCase));

            foreach (var item in items)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var listing = ParseListing(item);
                if (listing is not null)
                {
                    listings.Add(listing);
                }
            }
        }

        return Task.FromResult(new JupixFeed
        {
            FetchedAt = DateTime.UtcNow,
            Listings = listings,
            ContentHash = ComputeHash(content),
        });
    }

    private PropertyListing? ParseListing(XElement el)
    {
        var id = GetString(el, "id", "propertyId", "ref");
        if (string.IsNullOrWhiteSpace(id))
        {
            _logger.LogWarning("Skipping listing without an id");
            return null;
        }

        var listing = new PropertyListing
        {
            Id = id!,
            Reference = GetString(el, "reference", "agentRef"),
            Transaction = ParseTransaction(GetString(el, "transactionType", "marketingMode", "transaction")),
            Status = ParseStatus(GetString(el, "status", "availability")),
            DisplayAddress = GetString(el, "displayAddress", "addressDisplay"),
            Price = GetDecimal(el, "price", "askingPrice"),
            PriceQualifier = GetString(el, "priceQualifier"),
            Currency = GetString(el, "currency") ?? "GBP",
            Bedrooms = GetInt(el, "bedrooms", "beds"),
            Bathrooms = GetInt(el, "bathrooms", "baths"),
            Receptions = GetInt(el, "receptions"),
            PropertyType = GetString(el, "propertyType", "type"),
            Tenure = GetString(el, "tenure"),
            Summary = GetString(el, "summary", "shortDescription"),
            Description = GetString(el, "description", "longDescription"),
            AvailableFrom = GetDate(el, "availableFrom", "availableDate"),
            CreatedDate = GetDate(el, "createdDate", "created"),
            LastUpdated = GetDate(el, "lastUpdated", "modified"),
            Address = ParseAddress(el),
            Features = ParseFeatures(el),
            Media = ParseMedia(el),
        };

        return listing;
    }

    private static Address ParseAddress(XElement el)
    {
        var addressEl = el.Elements().FirstOrDefault(e =>
            string.Equals(e.Name.LocalName, "address", StringComparison.OrdinalIgnoreCase)) ?? el;

        return new Address
        {
            Line1 = GetString(addressEl, "line1", "addressLine1", "street"),
            Line2 = GetString(addressEl, "line2", "addressLine2"),
            Town = GetString(addressEl, "town", "city"),
            County = GetString(addressEl, "county", "region"),
            Postcode = GetString(addressEl, "postcode", "postalCode", "zip"),
            Country = GetString(addressEl, "country"),
            Latitude = GetDouble(addressEl, "latitude", "lat"),
            Longitude = GetDouble(addressEl, "longitude", "lng", "lon"),
        };
    }

    private static List<string> ParseFeatures(XElement el)
    {
        var container = el.Elements().FirstOrDefault(e =>
            string.Equals(e.Name.LocalName, "features", StringComparison.OrdinalIgnoreCase));
        if (container is null) return new List<string>();

        return container.Elements()
            .Select(f => f.Value?.Trim())
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v!)
            .ToList();
    }

    private static List<Media> ParseMedia(XElement el)
    {
        var result = new List<Media>();
        var mediaContainers = el.Elements().Where(e =>
            string.Equals(e.Name.LocalName, "media", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(e.Name.LocalName, "images", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(e.Name.LocalName, "photos", StringComparison.OrdinalIgnoreCase));

        var order = 0;
        foreach (var container in mediaContainers)
        {
            foreach (var item in container.Elements())
            {
                var url = GetString(item, "url", "src", "href") ?? item.Value?.Trim();
                if (string.IsNullOrWhiteSpace(url)) continue;

                result.Add(new Media
                {
                    Url = url!,
                    Type = ParseMediaType(item.Name.LocalName, GetString(item, "type")),
                    Caption = GetString(item, "caption", "title"),
                    SortOrder = GetInt(item, "order", "sortOrder") ?? order++,
                });
            }
        }
        return result;
    }

    private static MediaType ParseMediaType(string? elementName, string? typeAttr)
    {
        var value = typeAttr ?? elementName ?? string.Empty;
        return value.ToLowerInvariant() switch
        {
            "floorplan" or "floor-plan" or "plan" => MediaType.FloorPlan,
            "brochure" or "pdf" => MediaType.Brochure,
            "epc" => MediaType.Epc,
            "virtualtour" or "virtual-tour" or "tour" => MediaType.VirtualTour,
            "video" => MediaType.Video,
            "photo" or "image" or "picture" => MediaType.Photo,
            _ => MediaType.Photo,
        };
    }

    private static ListingTransaction ParseTransaction(string? value) =>
        value?.ToLowerInvariant() switch
        {
            "lettings" or "letting" or "rent" or "rental" or "tolet" or "to-let" => ListingTransaction.Lettings,
            _ => ListingTransaction.Sale,
        };

    private static ListingStatus ParseStatus(string? value) =>
        value?.ToLowerInvariant() switch
        {
            "underoffer" or "under-offer" or "sstc" => ListingStatus.UnderOffer,
            "sold" => ListingStatus.Sold,
            "let" or "letagreed" or "let-agreed" => ListingStatus.Let,
            "withdrawn" or "off-market" => ListingStatus.Withdrawn,
            _ => ListingStatus.Available,
        };

    private static string? GetString(XElement el, params string[] names)
    {
        foreach (var name in names)
        {
            var child = el.Elements().FirstOrDefault(e =>
                string.Equals(e.Name.LocalName, name, StringComparison.OrdinalIgnoreCase));
            if (child is not null && !string.IsNullOrWhiteSpace(child.Value))
            {
                return child.Value.Trim();
            }

            var attr = el.Attributes().FirstOrDefault(a =>
                string.Equals(a.Name.LocalName, name, StringComparison.OrdinalIgnoreCase));
            if (attr is not null && !string.IsNullOrWhiteSpace(attr.Value))
            {
                return attr.Value.Trim();
            }
        }
        return null;
    }

    private static decimal? GetDecimal(XElement el, params string[] names)
    {
        var raw = GetString(el, names);
        return decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : null;
    }

    private static int? GetInt(XElement el, params string[] names)
    {
        var raw = GetString(el, names);
        return int.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : null;
    }

    private static double? GetDouble(XElement el, params string[] names)
    {
        var raw = GetString(el, names);
        return double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : null;
    }

    private static DateTime? GetDate(XElement el, params string[] names)
    {
        var raw = GetString(el, names);
        return DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var v)
            ? v.ToUniversalTime()
            : null;
    }

    private static string ComputeHash(string content)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(content));
        return Convert.ToHexString(bytes);
    }
}
