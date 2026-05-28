using AuditNow.Core.Models.ViewModels.SiteAudits;

namespace AuditNow.Services.SiteAudits;

public interface ISiteAuditWorkflowStateService
{
    Task<SiteAuditWorkflowStateResponse> GetWorkflowStateAsync(
        int siteAuditId,
    string? selectedParentNodeType = null,
        string? currentStepKey = null,
        string workflowSystemName = "SiteAudit.Default",
        CancellationToken cancellationToken = default);
}
