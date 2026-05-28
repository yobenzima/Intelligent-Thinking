namespace AuditNow.Core.Models.ViewModels.GeoLocations;

/// <summary>
/// Command model for creating a new geo location
/// </summary>
public record CreateGeoLocationRequest
{
    public string Location { get; init; } = string.Empty;
    public int? ParentLocationID { get; init; }
    // Active defaults to true (set in service/controller)
    // LocationID, LastUpdated, UpdatedBy, ReplID are set by the system
}
