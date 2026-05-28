namespace AuditNow.Core.Models.ViewModels.IncidentTitles;

/// <summary>
/// Command model for creating a new incident title
/// </summary>
public record CreateIncidentTitleRequest
{
    public string IncidentTitleName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool? IsOther { get; init; }
    public bool? IsiThNkActionIncident { get; init; }
    // Active defaults to true (set in service/controller)
    // IncidentTitleID, LastUpdated, UpdatedBy are set by the system
}
