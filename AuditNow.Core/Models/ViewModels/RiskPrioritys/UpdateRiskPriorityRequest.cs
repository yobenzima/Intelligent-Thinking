namespace AuditNow.Core.Models.ViewModels.RiskPrioritys;

public record UpdateRiskPriorityRequest
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public bool Active { get; init; } = true;
}
