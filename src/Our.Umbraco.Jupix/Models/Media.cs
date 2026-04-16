namespace Our.Umbraco.Jupix.Models;

/// <summary>
/// A piece of media (photo, floor plan, brochure, EPC) attached to a property.
/// </summary>
public class Media
{
    public string Url { get; set; } = string.Empty;
    public MediaType Type { get; set; } = MediaType.Photo;
    public string? Caption { get; set; }
    public int SortOrder { get; set; }
}

public enum MediaType
{
    Photo,
    FloorPlan,
    Brochure,
    Epc,
    VirtualTour,
    Video,
    Other,
}
