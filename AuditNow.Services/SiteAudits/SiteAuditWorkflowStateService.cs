using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.SiteAudits;
using AuditNow.Data;

using Microsoft.EntityFrameworkCore;

namespace AuditNow.Services.SiteAudits;

public sealed class SiteAuditWorkflowStateService : ISiteAuditWorkflowStateService
{
    private readonly AuditNowDbContext mDbContext;
    private readonly ISiteAuditWorkflowDefinitionProvider mWorkflowDefinitionProvider;

    public SiteAuditWorkflowStateService(
        AuditNowDbContext dbContext,
        ISiteAuditWorkflowDefinitionProvider workflowDefinitionProvider)
    {
        mDbContext = dbContext;
        mWorkflowDefinitionProvider = workflowDefinitionProvider;
    }

    public async Task<SiteAuditWorkflowStateResponse> GetWorkflowStateAsync(
        int siteAuditId,
        string? selectedParentNodeType = null,
        string? currentStepKey = null,
        string workflowSystemName = "SiteAudit.Default",
        CancellationToken cancellationToken = default)
    {
        var tWorkflow = await mWorkflowDefinitionProvider
            .GetWorkflowAsync(workflowSystemName, cancellationToken)
            .ConfigureAwait(false);

        var tStepLookup = tWorkflow.Steps.ToDictionary(x => x.StepKey, StringComparer.OrdinalIgnoreCase);

        if (tWorkflow.Steps.Count == 0)
            throw new InvalidOperationException($"Workflow '{workflowSystemName}' has no active steps configured.");

        var tStateRows = siteAuditId > 0
            ? await mDbContext.SiteAuditWorkflowStepState
                .AsNoTracking()
                .Where(x => x.SiteAuditID == siteAuditId && x.WorkflowDefinitionID == tWorkflow.Definition.WorkflowDefinitionID)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false)
            : [];

        var tPersistedPhases = tStateRows
            .Where(x => x.IsPersisted)
            .Select(x => x.StepKey)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        SiteAuditWorkflowStepDefinition tCurrentStep;

        if (!string.IsNullOrWhiteSpace(currentStepKey) && tStepLookup.TryGetValue(currentStepKey.Trim(), out var tRequestedStep))
        {
            tCurrentStep = tRequestedStep;
        }
        else
        {
            var tHighestPersisted = tWorkflow.Steps
                .Where(step => tPersistedPhases.Contains(step.StepKey, StringComparer.OrdinalIgnoreCase))
                .OrderByDescending(step => step.StepOrder)
                .FirstOrDefault();

            tCurrentStep = tHighestPersisted ?? tWorkflow.Steps.OrderBy(x => x.StepOrder).First();
        }

        var tTransitions = tWorkflow.Transitions
            .Where(x => string.Equals(x.FromStepKey, tCurrentStep.StepKey, StringComparison.OrdinalIgnoreCase))
            .Select(x =>
            {
                var tToStepName = tStepLookup.TryGetValue(x.ToStepKey, out var tToStep)
                    ? tToStep.StepName
                    : x.ToStepKey;

                var tRequires = x.RequiresPersistedPhaseKey;
                var tIsAllowed = string.IsNullOrWhiteSpace(tRequires)
                    || tPersistedPhases.Contains(tRequires, StringComparer.OrdinalIgnoreCase);

                var tBlockedReason = tIsAllowed
                    ? null
                    : $"Persist phase '{tRequires}' before moving to '{tToStepName}'.";

                return new SiteAuditWorkflowTransitionStateResponse
                {
                    ToStepKey = x.ToStepKey,
                    ToStepName = tToStepName,
                    IsAllowed = tIsAllowed,
                    RequiresPersistedPhaseKey = tRequires,
                    BlockedReason = tBlockedReason
                };
            })
            .OrderBy(x => x.ToStepName)
            .ToList();

        string? tBlockedReason = null;
        if (tTransitions.Count == 0)
            tBlockedReason = "No transitions are configured for the current step.";
        else if (tTransitions.All(x => !x.IsAllowed))
            tBlockedReason = tTransitions.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.BlockedReason))?.BlockedReason
                ?? "No allowed transitions from the current step.";

        var tNextChildBehavior = ResolveNextChildBehavior(tWorkflow.Levels, selectedParentNodeType);

        return new SiteAuditWorkflowStateResponse
        {
            SiteAuditID = siteAuditId,
            WorkflowSystemName = tWorkflow.Definition.SystemName,
            WorkflowDefinitionID = tWorkflow.Definition.WorkflowDefinitionID,
            CurrentStepKey = tCurrentStep.StepKey,
            CurrentStepName = tCurrentStep.StepName,
            PersistedPhases = tPersistedPhases,
            Transitions = tTransitions,
            NextChildBehavior = tNextChildBehavior,
            BlockedReason = tBlockedReason
        };
    }

    private static SiteAuditWorkflowTargetLevelBehaviorResponse? ResolveNextChildBehavior(
        IReadOnlyList<SiteAuditWorkflowLevelDefinition> levels,
        string? selectedParentNodeType)
    {
        if (levels.Count == 0)
            return null;

        var tParentNodeType = NormalizeParentNodeType(selectedParentNodeType);

        SiteAuditWorkflowLevelDefinition? tTargetLevel;
        if (tParentNodeType is null)
        {
            tTargetLevel = levels.OrderBy(x => x.LevelOrder).FirstOrDefault();
            tParentNodeType = string.IsNullOrWhiteSpace(tTargetLevel?.ParentNodeType)
                ? "SiteAudit"
                : tTargetLevel.ParentNodeType!.Trim();
        }
        else
        {
            tTargetLevel = levels
                .Where(x => string.Equals(
                    string.IsNullOrWhiteSpace(x.ParentNodeType) ? "SiteAudit" : x.ParentNodeType,
                    tParentNodeType,
                    StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.LevelOrder)
                .FirstOrDefault();
        }

        if (tTargetLevel is null)
            return null;

        var tSelectionMode = string.Equals(tTargetLevel.AfterCreateSelectionMode, "StayOnParent", StringComparison.OrdinalIgnoreCase)
            ? "StayOnParent"
            : "SelectCreatedNode";

        return new SiteAuditWorkflowTargetLevelBehaviorResponse
        {
            ParentNodeType = tParentNodeType ?? "SiteAudit",
            NodeType = tTargetLevel.NodeType,
            AllowBatchCreate = tTargetLevel.AllowBatchCreate,
            DefaultBatchCreateCount = Math.Clamp(tTargetLevel.DefaultBatchCreateCount, 1, 100),
            AllowManualNumberOverride = tTargetLevel.AllowManualNumberOverride,
            AfterCreateSelectionMode = tSelectionMode
        };
    }

    private static string? NormalizeParentNodeType(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return value.Trim().ToLowerInvariant() switch
        {
            "siteaudit" => "SiteAudit",
            "section" => "Section",
            "subsection" => "SubSection",
            "paragraph" => "Paragraph",
            "clause" => "Clause",
            "question" => "Question",
            _ => value.Trim()
        };
    }
}
