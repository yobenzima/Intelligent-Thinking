namespace AuditNow.Core.Models.ViewModels.IncidentSources;

/// <summary>
/// Command model for updating an existing incident source
/// </summary>
public record UpdateIncidentSourceRequest
{
    public int IncidentSourceID { get; init; }
    public bool? ManageNowIncidentSource { get; init; }
    public string IncidentSourceName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
