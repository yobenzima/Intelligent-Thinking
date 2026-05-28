using AuditNow.Core.Models.ViewModels.SiteAudits;

namespace AuditNow.Services.SiteAudits;

public interface ISiteAuditSectionDataService
{
    Task<IList<SiteAuditHierarchyNodeResponse>> GetByAuditIdAsync(int auditId);
    Task<IList<SiteAuditHierarchyNodeResponse>> GetBySiteAuditIdAsync(int siteAuditId);
    Task<IList<SiteAuditHierarchyNodeResponse>> GetByAuditIdOrSiteAuditIdAsync(int auditId, int? siteAuditId, bool preferSiteAuditScope = false, bool fallbackToAuditScope = true);
}

public interface ISiteAuditSubSectionDataService
{
    Task<IList<SiteAuditHierarchyNodeResponse>> GetBySectionIdAsync(int sectionId);
}

public interface ISiteAuditParagraphDataService
{
    Task<IList<SiteAuditHierarchyNodeResponse>> GetBySubSectionIdAsync(int subSectionId);
}

public interface ISiteAuditClauseDataService
{
    Task<IList<SiteAuditHierarchyNodeResponse>> GetByParagraphIdAsync(int paragraphId);
}

public interface ISiteAuditQuestionDataService
{
    Task<IList<SiteAuditHierarchyNodeResponse>> GetByClauseIdAsync(int clauseId);
}
