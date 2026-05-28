namespace AuditNow.Core.Models.ViewModels.AuditGroup;

/// <summary>
/// Command model for updating an existing audit group
/// </summary>
public record UpdateAuditGroupRequest
{
    public int AuditGroupID { get; init; }
    public string AuditGroupName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    public bool Active { get; init; }
    // LastUpdated and UpdatedBy are set by the system
}