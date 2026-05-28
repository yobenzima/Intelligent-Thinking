using AuditNow.Core.Models;

namespace AuditNow.Services.SiteAudits;

public interface ISiteAuditWorkflowDefinitionProvider
{
    Task<SiteAuditWorkflowDefinitionSnapshot> GetWorkflowAsync(string systemName = "SiteAudit.Default", CancellationToken cancellationToken = default);
}

public sealed record SiteAuditWorkflowDefinitionSnapshot
{
    public required SiteAuditWorkflowDefinition Definition { get; init; }
    public required IReadOnlyList<SiteAuditWorkflowStepDefinition> Steps { get; init; }
    public required IReadOnlyList<SiteAuditWorkflowTransitionRule> Transitions { get; init; }
    public required IReadOnlyList<SiteAuditWorkflowLevelDefinition> Levels { get; init; }
}
