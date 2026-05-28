namespace AuditNow.Core.Models.ViewModels.IncidentSources;

/// <summary>
/// Command model for creating a new incident source
/// </summary>
public record CreateIncidentSourceRequest
{
    public bool? ManageNowIncidentSource { get; init; }
    public string IncidentSourceName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    // Active defaults to true (set in service/controller)
    // IncidentSourceID, LastUpdated, UpdatedBy are set by the system
}
