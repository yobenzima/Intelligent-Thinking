namespace AuditNow.Core.Models.ViewModels.IncidentTypes;

/// <summary>
/// Command model for updating an existing incident type
/// </summary>
public record UpdateIncidentTypeRequest
{
    public int IncidentTypeID { get; init; }
    public string IncidentTypeName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool ManageNowIncidentSource { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
