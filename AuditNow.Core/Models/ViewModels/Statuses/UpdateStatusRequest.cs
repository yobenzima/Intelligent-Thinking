namespace AuditNow.Core.Models.ViewModels.Statuses;

/// <summary>
/// Command model for updating an existing status
/// </summary>
public record UpdateStatusRequest
{
    public int StatusID { get; init; }
    public string StatusName { get; init; } = string.Empty;
    public string Colour { get; init; } = string.Empty;
    public bool IsOpen { get; init; }
    public bool IsClosed { get; init; }
    public bool IsPendingClosure { get; init; }
    public string? Comments { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
