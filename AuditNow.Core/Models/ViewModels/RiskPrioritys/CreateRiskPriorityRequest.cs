namespace AuditNow.Core.Models.ViewModels.RiskPrioritys;

public record CreateRiskPriorityRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public bool Active { get; init; } = true;
}
