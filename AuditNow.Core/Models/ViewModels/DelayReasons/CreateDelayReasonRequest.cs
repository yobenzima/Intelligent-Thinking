namespace AuditNow.Core.Models.ViewModels.DelayReasons;

/// <summary>
/// Command model for creating a new delay reason
/// </summary>
public record CreateDelayReasonRequest
{
    public string DelayReasonName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool? IsOther { get; init; }
    // Active defaults to true (set in service/controller)
    // DelayReasonID, LastUpdated, UpdatedBy are set by the system
}
