namespace AuditNow.Core.Models.ViewModels.RootCauses;

/// <summary>
/// Command model for creating a new root cause
/// </summary>
public record CreateRootCauseRequest
{
    public string RootCauseName { get; init; } = string.Empty;
    public string? Description { get; init; }
    // Active defaults to true (set in service/controller)
    // RootCauseID, LastUpdated, UpdatedBy are set by the system
}
