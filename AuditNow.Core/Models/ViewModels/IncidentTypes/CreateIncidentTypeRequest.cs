namespace AuditNow.Core.Models.ViewModels.IncidentTypes;

/// <summary>
/// Command model for creating a new incident type
/// </summary>
public record CreateIncidentTypeRequest
{
    public string IncidentTypeName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool ManageNowIncidentSource { get; init; }
    // Active defaults to true (set in service/controller)
    // IncidentTypeID, LastUpdated, UpdatedBy are set by the system
}
