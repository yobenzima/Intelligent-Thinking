namespace AuditNow.Core.Models.ViewModels.DelayReasons;

/// <summary>
/// Command model for updating an existing delay reason
/// </summary>
public record UpdateDelayReasonRequest
{
    public int DelayReasonID { get; init; }
    public string DelayReasonName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool? IsOther { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
