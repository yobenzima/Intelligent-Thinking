namespace AuditNow.Core.Models.ViewModels.Actions;

/// <summary>
/// Command model for updating an existing action
/// </summary>
public record UpdateActionsRequest
{
    public int ActionsID { get; init; }
    public string ActionsName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool IsActionTaken { get; init; }
    public bool IsGlobal { get; init; }
    public bool IsActionReassignment { get; init; }
    public bool IsActionReactivation { get; init; }
    public bool? IsActionEscalation { get; init; }
    public bool? IsActionDelayEscalation { get; init; }
    public bool IsFeedbackAction { get; init; }
    public bool? IsRootCause { get; init; }
    public bool? IsStatusAction { get; init; }
    public DateTime? LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; } = true;
}
