namespace AuditNow.Core.Models.ViewModels.AuditGroup;

/// <summary>
/// Command model for creating a new audit group
/// </summary>
public record CreateAuditGroupRequest
{
    public string AuditGroupName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    // Active defaults to true (set in service/controller)
    // ID, LastUpdated, UpdatedBy are set by the system
}