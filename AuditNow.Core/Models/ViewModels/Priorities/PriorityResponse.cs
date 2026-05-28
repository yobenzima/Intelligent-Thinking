namespace AuditNow.Core.Models.ViewModels.Priorities;

/// <summary>
/// Read model for displaying priority data
/// </summary>
public record PriorityResponse
{
    public int PriorityID { get; init; }
    public string PriorityName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public long TimeToEscalate { get; init; }
    public int RiskPriorityTypeID { get; init; }
    public int OrderBy { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public DateTime LastUpdated { get; init; }
    public bool Active { get; init; }
}
