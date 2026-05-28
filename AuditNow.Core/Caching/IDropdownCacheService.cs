using AuditNow.Core.Models.ViewModels;
using AuditNow.Core.Models.ViewModels.AuditGroup;
using AuditNow.Core.Models.ViewModels.Audits;
using AuditNow.Core.Models.ViewModels.BusinessTypes;
using AuditNow.Core.Models.ViewModels.CoverLetters;
using AuditNow.Core.Models.ViewModels.Dropdowns;
using AuditNow.Core.Models.ViewModels.GeoLocations;
using AuditNow.Core.Models.ViewModels.Miscellaneous;
using AuditNow.Core.Models.ViewModels.Sites;
using AuditNow.Core.Models.ViewModels.UserProfiles;
using AuditNow.Core.Models.ViewModels.Users;

namespace AuditNow.Core.Caching;

/// <summary>
/// Service for caching dropdown list data in memory
/// </summary>
public interface IDropdownCacheService
{
    IEnumerable<AuditGroupViewModel> GetAuditGroups();
    IEnumerable<ReportProfileViewModel> GetReportProfiles();
    IEnumerable<UserViewModel> GetUsers();
    IEnumerable<CoverLetterViewModel> GetCoverLetters();
    IEnumerable<AccountGroupViewModel> GetAccountGroups();
    IEnumerable<AccountsViewModel> GetAccounts();
    IEnumerable<QuestionCategoryViewModel> GetQuestionCategories();
    IEnumerable<RiskPriorityTypeViewModel> GetRiskPriorityTypes();
    IEnumerable<PriorityViewModel> GetPriorities();
    IEnumerable<RiskViewModel> GetRisks();
    IEnumerable<UnitTypeViewModel> GetUnitTypes();
    IEnumerable<QuestionDropdownViewModel> GetQuestions();
    IEnumerable<ClauseDropdownViewModel> GetClauses();
    IEnumerable<BusinessTypeResponse> GetBusinessTypes();
    IEnumerable<GeoLocationResponse> GetGeoLocations();

    IEnumerable<AccountSelectFieldTypesViewModel> GetAccountSelectFieldTypes();
    IEnumerable<SiteSelectFieldTypeViewModel> GetSiteSelectFieldType();
    IEnumerable<SiteAuditSelectFieldTypeViewModel> GetSiteAuditSelectFieldType();
    IEnumerable<AuditorSelectFieldTypeViewModel> GetAuditorSelectFieldType();
    IEnumerable<ContactSelectFieldTypeViewModel> GetContactSelectFieldType();

    IEnumerable<HandheldViewModel> GetHandhelds();
    IEnumerable<ResponsiblePersonViewModel> GetResponsiblePersons();
    IEnumerable<UserManagerViewModel> GetUserManagers();
    IEnumerable<UserManagerViewModel> GetUserManagersById(int id);
    IEnumerable<UserHandheldProfilesViewModel> GetUserHandheldProfiles();
    IEnumerable<UserProfileViewModel> GetUserProfiles();
    IEnumerable<SitesViewModel> GetSitesByAccountId(int accountId);
    IEnumerable<AuditViewModel> GetAuditsByAuditGroupId(int auditGroupId);
    Task InitializeCacheAsync();
    Task RefreshCacheAsync();
    Task ClearCache(string cacheName, bool reloadCache = false);
    Task ClearAllCaches(bool reloadCache = false);
}

