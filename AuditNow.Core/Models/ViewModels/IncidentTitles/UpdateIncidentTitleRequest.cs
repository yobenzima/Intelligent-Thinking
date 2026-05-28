namespace AuditNow.Core.Models.ViewModels.IncidentTitles;

/// <summary>
/// Command model for updating an existing incident title
/// </summary>
public record UpdateIncidentTitleRequest
{
    public int IncidentTitleID { get; init; }
    public string IncidentTitleName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool? IsOther { get; init; }
    public bool? IsiThNkActionIncident { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
