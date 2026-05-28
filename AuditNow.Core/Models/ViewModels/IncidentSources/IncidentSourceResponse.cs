namespace AuditNow.Core.Models.ViewModels.IncidentSources;

/// <summary>
/// Read model for displaying incident source data
/// </summary>
public record IncidentSourceResponse
{
    public int IncidentSourceID { get; init; }
    public bool? ManageNowIncidentSource { get; init; }
    public string IncidentSourceName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public DateTime LastUpdated { get; init; }
    public bool Active { get; init; }
}
