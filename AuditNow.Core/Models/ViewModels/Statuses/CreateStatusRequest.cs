namespace AuditNow.Core.Models.ViewModels.Statuses;

/// <summary>
/// Command model for creating a new status
/// </summary>
public record CreateStatusRequest
{
    public string StatusName { get; init; } = string.Empty;
    public string Colour { get; init; } = string.Empty;
    public bool IsOpen { get; init; }
    public bool IsClosed { get; init; }
    public bool IsPendingClosure { get; init; }
    public string? Comments { get; init; }
    // Active defaults to true (set in service/controller)
    // StatusID, LastUpdated, UpdatedBy are set by the system
}
