namespace AuditNow.Core.Models.ViewModels.GeoLocations;

/// <summary>
/// Read model for displaying geo location data
/// </summary>
public record GeoLocationResponse
{
    public int LocationID { get; init; }
    public string Location { get; init; } = string.Empty;
    public int? ParentLocationID { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
    public Guid ReplID { get; init; }
}
