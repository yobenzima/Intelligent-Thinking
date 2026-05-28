namespace AuditNow.Core.Models.ViewModels.Statuses;

/// <summary>
/// Read model for displaying status data
/// </summary>
public record StatusResponse
{
    public int StatusID { get; init; }
    public string StatusName { get; init; } = string.Empty;
    public string Colour { get; init; } = string.Empty;
    public bool IsOpen { get; init; }
    public bool IsClosed { get; init; }
    public bool IsPendingClosure { get; init; }
    public string? Comments { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public DateTime LastUpdated { get; init; }
    public bool Active { get; init; }
}
