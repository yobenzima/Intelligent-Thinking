namespace AuditNow.Core.Models.ViewModels.AuditGroup;

/// <summary>
/// Read model for displaying audit group data
/// </summary>
public record AuditGroupResponse
{
    public int AuditGroupID { get; init; }
    public string AuditGroupName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
}