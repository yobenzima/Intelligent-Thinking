namespace AuditNow.Core.Models.ViewModels.Risks;

/// <summary>
/// Read model for displaying risk data
/// </summary>
public record RiskResponse
{
    public int RiskID { get; init; }
    public string RiskName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int RiskPriorityTypeID { get; init; }
    public int OrderBy { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public DateTime LastUpdated { get; init; }
    public bool Active { get; init; }
}
