namespace AuditNow.Core.Models.ViewModels.Risks;

/// <summary>
/// Command model for updating an existing risk
/// </summary>
public record UpdateRiskRequest
{
    public int RiskID { get; init; }
    public string RiskName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int RiskPriorityTypeID { get; init; }
    public int OrderBy { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
