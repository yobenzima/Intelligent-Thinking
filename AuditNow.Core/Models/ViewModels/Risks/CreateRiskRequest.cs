namespace AuditNow.Core.Models.ViewModels.Risks;

/// <summary>
/// Command model for creating a new risk
/// </summary>
public record CreateRiskRequest
{
    public string RiskName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int RiskPriorityTypeID { get; init; }
    public int OrderBy { get; init; }
    // Active defaults to true (set in service/controller)
    // RiskID, LastUpdated, UpdatedBy are set by the system
}
