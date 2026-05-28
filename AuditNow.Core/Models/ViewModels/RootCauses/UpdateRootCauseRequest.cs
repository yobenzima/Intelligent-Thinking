namespace AuditNow.Core.Models.ViewModels.RootCauses;

/// <summary>
/// Command model for updating an existing root cause
/// </summary>
public record UpdateRootCauseRequest
{
    public int RootCauseID { get; init; }
    public string RootCauseName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
