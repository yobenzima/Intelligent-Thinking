namespace AuditNow.Core.Models.ViewModels.GeoLocations;

/// <summary>
/// Command model for updating an existing geo location
/// </summary>
public record UpdateGeoLocationRequest
{
    public int LocationID { get; init; }
    public string Location { get; init; } = string.Empty;
    public int? ParentLocationID { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy, ReplID are set by the system
}
