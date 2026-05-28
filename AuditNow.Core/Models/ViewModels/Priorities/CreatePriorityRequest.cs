namespace AuditNow.Core.Models.ViewModels.Priorities;

/// <summary>
/// Command model for creating a new priority
/// </summary>
public record CreatePriorityRequest
{
    public string PriorityName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public long TimeToEscalate { get; init; }
    public int RiskPriorityTypeID { get; init; }
    public int OrderBy { get; init; }
    // Active defaults to true (set in service/controller)
    // PriorityID, LastUpdated, UpdatedBy are set by the system
}
