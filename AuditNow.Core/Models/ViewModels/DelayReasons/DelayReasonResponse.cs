namespace AuditNow.Core.Models.ViewModels.DelayReasons;

/// <summary>
/// Read model for displaying delay reason data
/// </summary>
public record DelayReasonResponse
{
    public int DelayReasonID { get; init; }
    public string DelayReasonName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool? IsOther { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
}
