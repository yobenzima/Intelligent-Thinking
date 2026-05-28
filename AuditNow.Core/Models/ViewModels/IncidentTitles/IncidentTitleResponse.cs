namespace AuditNow.Core.Models.ViewModels.IncidentTitles;

/// <summary>
/// Read model for displaying incident title data
/// </summary>
public record IncidentTitleResponse
{
    public int IncidentTitleID { get; init; }
    public string IncidentTitleName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool? IsOther { get; init; }
    public bool? IsiThNkActionIncident { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
}
