namespace AuditNow.Core.Models.ViewModels.SiteAudits;

public record SiteAuditWorkflowTransitionStateResponse
{
    public string ToStepKey { get; init; } = string.Empty;
    public string ToStepName { get; init; } = string.Empty;
    public bool IsAllowed { get; init; }
    public string? RequiresPersistedPhaseKey { get; init; }
    public string? BlockedReason { get; init; }
}

public record SiteAuditWorkflowStateResponse
{
    public int SiteAuditID { get; init; }
    public string WorkflowSystemName { get; init; } = string.Empty;
    public int WorkflowDefinitionID { get; init; }
    public string CurrentStepKey { get; init; } = string.Empty;
    public string CurrentStepName { get; init; } = string.Empty;
    public IReadOnlyList<string> PersistedPhases { get; init; } = [];
    public IReadOnlyList<SiteAuditWorkflowTransitionStateResponse> Transitions { get; init; } = [];
    public SiteAuditWorkflowTargetLevelBehaviorResponse? NextChildBehavior { get; init; }
    public string? BlockedReason { get; init; }
}

public record SiteAuditWorkflowTargetLevelBehaviorResponse
{
    public string ParentNodeType { get; init; } = string.Empty;
    public string NodeType { get; init; } = string.Empty;
    public bool AllowBatchCreate { get; init; }
    public int DefaultBatchCreateCount { get; init; } = 1;
    public bool AllowManualNumberOverride { get; init; } = true;
    public string AfterCreateSelectionMode { get; init; } = "SelectCreatedNode";
}
