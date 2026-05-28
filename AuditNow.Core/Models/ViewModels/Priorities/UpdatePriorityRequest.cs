namespace AuditNow.Core.Models.ViewModels.Priorities;

/// <summary>
/// Command model for updating an existing priority
/// </summary>
public record UpdatePriorityRequest
{
    public int PriorityID { get; init; }
    public string PriorityName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public long TimeToEscalate { get; init; }
    public int RiskPriorityTypeID { get; init; }
    public int OrderBy { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
