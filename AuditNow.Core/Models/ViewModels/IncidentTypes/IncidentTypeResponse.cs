namespace AuditNow.Core.Models.ViewModels.IncidentTypes;

/// <summary>
/// Read model for displaying incident type data
/// </summary>
public record IncidentTypeResponse
{
    public int IncidentTypeID { get; init; }
    public string IncidentTypeName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool ManageNowIncidentSource { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
}
