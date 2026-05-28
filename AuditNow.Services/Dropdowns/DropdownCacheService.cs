using AuditNow.Core.Caching;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;
using AuditNow.Core.Models.ViewModels.AuditGroup;
using AuditNow.Core.Models.ViewModels.CoverLetters;
using AuditNow.Core.Models.ViewModels.Miscellaneous;

using AutoMapper;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System.Collections.Immutable;

namespace AuditNow.Services.Dropdowns;

using AuditNow.Core.Common;
using AuditNow.Core.Models.ViewModels.Audits;
using AuditNow.Core.Models.ViewModels.BusinessTypes;
using AuditNow.Core.Models.ViewModels.Dropdowns;
using AuditNow.Core.Models.ViewModels.GeoLocations;
using AuditNow.Core.Models.ViewModels.Sites;
using AuditNow.Core.Models.ViewModels.UserProfiles;
using AuditNow.Core.Models.ViewModels.Users;

using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Provides cached access to dropdown data such as audit groups, report profiles, users, and cover letters, account groups,
/// accounts, ectc for use in UI components.
/// </summary>
/// <remarks>This service maintains an in-memory cache of dropdown data to improve performance and reduce repeated
/// API calls. The cache must be initialized by calling InitializeCacheAsync before accessing the data. Thread safety is
/// ensured for cache access. Use RefreshCacheAsync to update the cached data when changes occur in the underlying data
/// sources.
/// 
/// To keep data fresh, it implementing periodic refresh logic or event-driven updates based on data changes.
/// </remarks>
public class DropdownCacheService : IDropdownCacheService
{
    #region Fields
    private readonly IHttpClientFactory mHttpClientFactory;
    private readonly IServiceScopeFactory mScopeFactory;
    private readonly IMapper mMapper;
    private readonly ILogger<DropdownCacheService> mLogger;
    private readonly JsonSerializer mJsonSerializer;
    private readonly int mCacheEntryDurationMinutes;
    // TODO: Consider using MemoryCache or DistributedCache for more advanced caching scenarios. Add expiration policies, cache expiry in settings, etc.

    // Cache storage
    //private IEnumerable<AuditGroupViewModel> mAuditGroupsCache = Enumerable.Empty<AuditGroupViewModel>();
    private volatile ImmutableCacheEntry<AuditGroupViewModel> mAuditGroups
        = new(ImmutableArray<AuditGroupViewModel>.Empty, TimeSpan.Zero);
    //private IEnumerable<ReportProfileViewModel> mReportProfilesCache = Enumerable.Empty<ReportProfileViewModel>();
    private volatile ImmutableCacheEntry<ReportProfileViewModel> mReportProfiles
        = new(ImmutableArray<ReportProfileViewModel>.Empty, TimeSpan.Zero);
    //private IEnumerable<UserViewModel> mUsersCache = Enumerable.Empty<UserViewModel>();
    private volatile ImmutableCacheEntry<UserViewModel> mUsers
        = new(ImmutableArray<UserViewModel>.Empty, TimeSpan.Zero);
    //private IEnumerable<CoverLetterViewModel> mCoverLettersCache = Enumerable.Empty<CoverLetterViewModel>();
    private volatile ImmutableCacheEntry<CoverLetterViewModel> mCoverLetters
        = new(ImmutableArray<CoverLetterViewModel>.Empty, TimeSpan.Zero);
    //private IEnumerable<AccountGroupViewModel> mAccountGroupsCache = Enumerable.Empty<AccountGroupViewModel>();
    private volatile ImmutableCacheEntry<AccountGroupViewModel> mAccountGroups
        = new(ImmutableArray<AccountGroupViewModel>.Empty, TimeSpan.Zero);
    //private IEnumerable<AccountsViewModel> mAccountsCache = Enumerable.Empty<AccountsViewModel>();
    private volatile ImmutableCacheEntry<AccountsViewModel> mAccounts
        = new(ImmutableArray<AccountsViewModel>.Empty, TimeSpan.Zero);
    //private IEnumerable<QuestionCategoryViewModel> mQuestionCategoryCache = Enumerable.Empty<QuestionCategoryViewModel>();
    private volatile ImmutableCacheEntry<QuestionCategoryViewModel> mQuestionCategories
        = new(ImmutableArray<QuestionCategoryViewModel>.Empty, TimeSpan.Zero);
    //private IEnumerable<RiskPriorityTypeViewModel> mRiskPriorityTypeCache = Enumerable.Empty<RiskPriorityTypeViewModel>();
    private volatile ImmutableCacheEntry<RiskPriorityTypeViewModel> mRiskPriorityTypes
        = new(ImmutableArray<RiskPriorityTypeViewModel>.Empty, TimeSpan.Zero);
    //private IEnumerable<PriorityViewModel> mPrioritiesCache = Enumerable.Empty<PriorityViewModel>();
    private volatile ImmutableCacheEntry<PriorityViewModel> mPriorities
        = new(ImmutableArray<PriorityViewModel>.Empty, TimeSpan.Zero);
    //private IEnumerable<RiskViewModel> mRisksCache = Enumerable.Empty<RiskViewModel>();
    private volatile ImmutableCacheEntry<RiskViewModel> mRisks
        = new(ImmutableArray<RiskViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<UnitTypeViewModel> mUnitTypes
        = new(ImmutableArray<UnitTypeViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<QuestionDropdownViewModel> mQuestions
        = new(ImmutableArray<QuestionDropdownViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<ClauseDropdownViewModel> mClauses
        = new(ImmutableArray<ClauseDropdownViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<AccountSelectFieldTypesViewModel> mAccountSelectFieldTypes
        = new(ImmutableArray<AccountSelectFieldTypesViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<AuditorSelectFieldTypeViewModel> mAuditorSelectFieldTypes
        = new(ImmutableArray<AuditorSelectFieldTypeViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<ContactSelectFieldTypeViewModel> mContactSelectFieldTypes
        = new(ImmutableArray<ContactSelectFieldTypeViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<SiteAuditSelectFieldTypeViewModel> mSiteAuditSelectFieldTypes
        = new(ImmutableArray<SiteAuditSelectFieldTypeViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<SiteSelectFieldTypeViewModel> mSiteSelectFieldTypes
        = new(ImmutableArray<SiteSelectFieldTypeViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<HandheldViewModel> mHandhelds
        = new(ImmutableArray<HandheldViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<ResponsiblePersonViewModel> mResponsiblePersons
        = new(ImmutableArray<ResponsiblePersonViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<UserManagerViewModel> mUserManagers
        = new(ImmutableArray<UserManagerViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<UserHandheldProfilesViewModel> mUserHandheldProfiles
        = new(ImmutableArray<UserHandheldProfilesViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<SitesViewModel> mSites
        = new(ImmutableArray<SitesViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<SitesViewModel> mSitesByAccount
    = new(ImmutableArray<SitesViewModel>.Empty, TimeSpan.Zero);

    private volatile ImmutableCacheEntry<AuditViewModel> mAudits
        = new(ImmutableArray<AuditViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<UserProfileViewModel> mUserProfiles
        = new(ImmutableArray<UserProfileViewModel>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<BusinessTypeResponse> mBusinessTypes
        = new(ImmutableArray<BusinessTypeResponse>.Empty, TimeSpan.Zero);
    private volatile ImmutableCacheEntry<GeoLocationResponse> mGeoLocations
        = new(ImmutableArray<GeoLocationResponse>.Empty, TimeSpan.Zero);

    // Thread-safe locking
    private readonly object mCacheLock = new object();
    #endregion

    #region Ctor
    public DropdownCacheService(
        IHttpClientFactory httpClientFactory,
        IServiceScopeFactory scopeFactory,
        IMapper mapper,
        JsonSerializer jsonSerializer,
        ILogger<DropdownCacheService> logger,
        IOptions<DropdownCacheOptions> options)
    {
        mHttpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        mScopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        mMapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        mJsonSerializer = jsonSerializer ?? throw new ArgumentNullException(nameof(jsonSerializer));
        mLogger = logger ?? throw new ArgumentNullException(nameof(logger));

        var tOptions = options?.Value ?? new DropdownCacheOptions();
        mCacheEntryDurationMinutes = tOptions.CacheEntryDurationMinutes > 0 ? tOptions.CacheEntryDurationMinutes : 30;

        // initialize the volatile cache entries with configured duration
        var tEntrySpan = TimeSpan.FromMinutes(mCacheEntryDurationMinutes);
        mAuditGroups = new ImmutableCacheEntry<AuditGroupViewModel>(ImmutableArray<AuditGroupViewModel>.Empty, tEntrySpan);
        mReportProfiles = new ImmutableCacheEntry<ReportProfileViewModel>(ImmutableArray<ReportProfileViewModel>.Empty, tEntrySpan);
        mUsers = new ImmutableCacheEntry<UserViewModel>(ImmutableArray<UserViewModel>.Empty, tEntrySpan);
        mCoverLetters = new ImmutableCacheEntry<CoverLetterViewModel>(ImmutableArray<CoverLetterViewModel>.Empty, tEntrySpan);
        mAccountGroups = new ImmutableCacheEntry<AccountGroupViewModel>(ImmutableArray<AccountGroupViewModel>.Empty, tEntrySpan);
        mAccounts = new ImmutableCacheEntry<AccountsViewModel>(ImmutableArray<AccountsViewModel>.Empty, tEntrySpan);
        mQuestionCategories = new ImmutableCacheEntry<QuestionCategoryViewModel>(ImmutableArray<QuestionCategoryViewModel>.Empty, tEntrySpan);
        mRiskPriorityTypes = new ImmutableCacheEntry<RiskPriorityTypeViewModel>(ImmutableArray<RiskPriorityTypeViewModel>.Empty, tEntrySpan);
        mPriorities = new ImmutableCacheEntry<PriorityViewModel>(ImmutableArray<PriorityViewModel>.Empty, tEntrySpan);
        mRisks = new ImmutableCacheEntry<RiskViewModel>(ImmutableArray<RiskViewModel>.Empty, tEntrySpan);
        mUnitTypes = new ImmutableCacheEntry<UnitTypeViewModel>(ImmutableArray<UnitTypeViewModel>.Empty, tEntrySpan);
        mQuestions = new ImmutableCacheEntry<QuestionDropdownViewModel>(ImmutableArray<QuestionDropdownViewModel>.Empty, tEntrySpan);
        mClauses = new ImmutableCacheEntry<ClauseDropdownViewModel>(ImmutableArray<ClauseDropdownViewModel>.Empty, tEntrySpan);
        mAccountSelectFieldTypes = new ImmutableCacheEntry<AccountSelectFieldTypesViewModel>(ImmutableArray<AccountSelectFieldTypesViewModel>.Empty, tEntrySpan);
        mAuditorSelectFieldTypes = new ImmutableCacheEntry<AuditorSelectFieldTypeViewModel>(ImmutableArray<AuditorSelectFieldTypeViewModel>.Empty, tEntrySpan);
        mContactSelectFieldTypes = new ImmutableCacheEntry<ContactSelectFieldTypeViewModel>(ImmutableArray<ContactSelectFieldTypeViewModel>.Empty, tEntrySpan);
        mSiteAuditSelectFieldTypes = new ImmutableCacheEntry<SiteAuditSelectFieldTypeViewModel>(ImmutableArray<SiteAuditSelectFieldTypeViewModel>.Empty, tEntrySpan);
        mSiteSelectFieldTypes = new ImmutableCacheEntry<SiteSelectFieldTypeViewModel>(ImmutableArray<SiteSelectFieldTypeViewModel>.Empty, tEntrySpan);
        mHandhelds = new ImmutableCacheEntry<HandheldViewModel>(ImmutableArray<HandheldViewModel>.Empty, tEntrySpan);
        mResponsiblePersons = new ImmutableCacheEntry<ResponsiblePersonViewModel>(ImmutableArray<ResponsiblePersonViewModel>.Empty, tEntrySpan);
        mUserManagers = new ImmutableCacheEntry<UserManagerViewModel>(ImmutableArray<UserManagerViewModel>.Empty, tEntrySpan);
        mUserHandheldProfiles = new ImmutableCacheEntry<UserHandheldProfilesViewModel>(ImmutableArray<UserHandheldProfilesViewModel>.Empty, tEntrySpan);
        mSites = new ImmutableCacheEntry<SitesViewModel>(ImmutableArray<SitesViewModel>.Empty, tEntrySpan);
        mUserProfiles = new ImmutableCacheEntry<UserProfileViewModel>(ImmutableArray<UserProfileViewModel>.Empty, tEntrySpan);
        mBusinessTypes = new ImmutableCacheEntry<BusinessTypeResponse>(ImmutableArray<BusinessTypeResponse>.Empty, tEntrySpan);
        mGeoLocations = new ImmutableCacheEntry<GeoLocationResponse>(ImmutableArray<GeoLocationResponse>.Empty, tEntrySpan);
    }
    #endregion

    #region Utilities

    #region Public Fetch Methods
    public IEnumerable<AuditGroupViewModel> GetAuditGroups()
    {
        //lock(mCacheLock)
        //{
        //    return mAuditGroupsCache;
        //}
        // No lock needed due to use of ImmutableCacheEntry. Reads O(1), lock-free, and wait-free.
        return mAuditGroups.Data;
    }

    public IEnumerable<ReportProfileViewModel> GetReportProfiles()
    {
        //lock(mCacheLock)
        //{
        //    return mReportProfilesCache;
        //}
        return mReportProfiles.Data;
    }

    public IEnumerable<UserProfileViewModel> GetUserProfiles()
    {
        //lock(mCacheLock)
        //{
        //    return mUserProfilesCache;
        //}
        return mUserProfiles.Data;
    }

    public IEnumerable<SitesViewModel> GetSitesByAccountId(int accountId)
    {
        return mSites.Data.Where(site => site.AccountID == accountId);
    }

    //    IEnumerable<AuditViewModel> GetAuditsByAuditGroupId(int auditGroupId);
    public IEnumerable<AuditViewModel> GetAuditsByAuditGroupId(int auditGroupId)
    {
        return FetchAuditsByAuditGroupIdAsync(auditGroupId).Result;
    }

    public IEnumerable<UserViewModel> GetUsers()
    {
        return mUsers.Data;
    }

    public IEnumerable<UserManagerViewModel> GetUserManagersById(int id)
    {
        return FetchUserManagersAsync(id).Result;
    }

    public IEnumerable<CoverLetterViewModel> GetCoverLetters()
    {
        //lock(mCacheLock)
        //{
        //    return mCoverLettersCache;
        //}
        return mCoverLetters.Data;
    }

    public IEnumerable<AccountGroupViewModel> GetAccountGroups()
    {
        //lock(mCacheLock)
        //{
        //    return mAccountGroupsCache;
        //}
        return mAccountGroups.Data;
    }

    public IEnumerable<AccountsViewModel> GetAccounts()
    {
        //lock(mCacheLock)
        //{
        //    return mAccountsCache;
        //}
        return mAccounts.Data;
    }

    public IEnumerable<QuestionCategoryViewModel> GetQuestionCategories()
    {
        //lock(mCacheLock)
        //{
        //    return mQuestionCategoryCache;
        //}
        return mQuestionCategories.Data;
    }

    public IEnumerable<RiskPriorityTypeViewModel> GetRiskPriorityTypes()
    {
        //lock(mCacheLock)
        //{
        //    return mRiskPriorityTypeCache;
        //}
        return mRiskPriorityTypes.Data;
    }

    public IEnumerable<PriorityViewModel> GetPriorities()
    {
        //lock(mCacheLock)
        //{
        //    return mPrioritiesCache;
        //}
        return mPriorities.Data;
    }

    public IEnumerable<RiskViewModel> GetRisks()
    {
        //lock(mCacheLock)
        //{
        //    return mRisksCache;
        //}
        return mRisks.Data;
    }

    public IEnumerable<UnitTypeViewModel> GetUnitTypes()
    {
        return mUnitTypes.Data;
    }

    public IEnumerable<QuestionDropdownViewModel> GetQuestions()
    {
        return mQuestions.Data;
    }

    public IEnumerable<ClauseDropdownViewModel> GetClauses()
    {
        return mClauses.Data;
    }

    public IEnumerable<AccountSelectFieldTypesViewModel> GetAccountSelectFieldTypes()
    {
        return mAccountSelectFieldTypes.Data;
    }

    public IEnumerable<SiteSelectFieldTypeViewModel> GetSiteSelectFieldType()
    {
        return mSiteSelectFieldTypes.Data;
    }

    public IEnumerable<SiteAuditSelectFieldTypeViewModel> GetSiteAuditSelectFieldType()
    {
        return mSiteAuditSelectFieldTypes.Data;
    }

    public IEnumerable<AuditorSelectFieldTypeViewModel> GetAuditorSelectFieldType()
    {
        return mAuditorSelectFieldTypes.Data;
    }

    public IEnumerable<ContactSelectFieldTypeViewModel> GetContactSelectFieldType()
    {
        return mContactSelectFieldTypes.Data;
    }

    public IEnumerable<HandheldViewModel> GetHandhelds()
    {
        return mHandhelds.Data;
    }

    public IEnumerable<ResponsiblePersonViewModel> GetResponsiblePersons()
    {
        return mResponsiblePersons.Data;
    }

    public IEnumerable<UserManagerViewModel> GetUserManagers()
    {
        return mUserManagers.Data;
    }

    public IEnumerable<UserHandheldProfilesViewModel> GetUserHandheldProfiles()
    {
        return mUserHandheldProfiles.Data;
    }

    public IEnumerable<BusinessTypeResponse> GetBusinessTypes()
    {
        return mBusinessTypes.Data;
    }

    public IEnumerable<GeoLocationResponse> GetGeoLocations()
    {
        return mGeoLocations.Data;
    }

    public async Task InitializeCacheAsync()
    {
        mLogger.LogInformation("Initializing dropdown cache...");

        try
        {
            // We are logging each fetch start to help diagnose which call fails
            mLogger.LogInformation("Fetching audit groups...");
            var tAuditGroupsTask = FetchAuditGroupsAsync();
            mLogger.LogInformation("Fetching report profiles...");
            var tReportProfilesTask = FetchReportProfilesAsync();
            mLogger.LogInformation("Fetching users...");
            var tUsersTask = FetchUsersAsync();
            mLogger.LogInformation("Fetching cover letters...");
            var tCoverLettersTask = FetchCoverLettersAsync();
            mLogger.LogInformation("Fetching account groups...");
            var tAccountGroupsTask = FetchAccountGroupsAsync();
            mLogger.LogInformation("Fetching accounts...");
            var tAccountsTask = FetchAccountsAsync();
            mLogger.LogInformation("Fetching question categories...");
            var tQuestionCategoryTask = FetchQuestionCategoryAsync();
            mLogger.LogInformation("Fetching risk priority types...");
            var tRiskPriorityTypeTask = FetchRiskPriorityTypeAsync();
            mLogger.LogInformation("Fetching priorities...");
            var tPriorityTask = FetchPriorityAsync();
            mLogger.LogInformation("Fetching risks...");
            var tRiskTask = FetchRiskAsync();
            mLogger.LogInformation("Fetching unit types...");
            var tUnitTypesTask = FetchUnitTypesAsync();
            mLogger.LogInformation("Fetching questions...");
            var tQuestionsTask = FetchQuestionsAsync();
            mLogger.LogInformation("Fetching clauses...");
            var tClausesTask = FetchClausesAsync();

            mLogger.LogInformation("Fetching account select field types...");
            var tAccountSelectFieldTypesTask = FetchAccountSelectFieldTypesAsync();
            mLogger.LogInformation("Fetching auditor select field types...");
            var tAuditorSelectFieldTypesTask = FetchAuditorSelectFieldTypesAsync();
            mLogger.LogInformation("Fetching contact select field types...");
            var tContactSelectFieldTypesTask = FetchContactSelectFieldTypesAsync();
            mLogger.LogInformation("Fetching site audit select field types...");
            var tSiteAuditSelectFieldTypesTask = FetchSiteAuditSelectFieldTypesAsync();
            mLogger.LogInformation("Fetching site select field types...");
            var tSiteSelectFieldTypesTask = FetchSiteSelectFieldTypesAsync();

            mLogger.LogInformation("Fetching handhelds...");
            var tHandheldsTask = FetchHandheldsAsync();
            mLogger.LogInformation("Fetching responsible persons...");
            var tResponsiblePersonsTask = FetchResponsiblePersonsAsync();
            mLogger.LogInformation("Fetching user managers...");
            var tUserManagersTask = FetchUserManagersAsync();
            mLogger.LogInformation("Fetching user handheld profiles...");
            var tUserHandheldProfilesTask = FetchUserHandheldProfilesAsync();
            mLogger.LogInformation("Fetching sites...");
            var tSitesTask = FetchSitesAsync(); // Fetch all sites - we will filter by auditGroupId in GetSitesByAccountId
            mLogger.LogInformation("Fetching audits...");
            var tAuditsTask = FetchAuditsAsync();
            mLogger.LogInformation("Fetching user profiles...");
            var tUserProfilesTask = FetchUserProfilesAsync();
            mLogger.LogInformation("Fetching business types...");
            var tBusinessTypesTask = FetchBusinessTypesAsync();
            mLogger.LogInformation("Fetching geo locations...");
            var tGeoLocationsTask = FetchGeoLocationsAsync();

            await Task.WhenAll(tAuditGroupsTask,
                               tReportProfilesTask,
                               tUsersTask,
                               tCoverLettersTask,
                               tAccountGroupsTask,
                               tAccountsTask,
                               tQuestionCategoryTask,
                               tRiskPriorityTypeTask,
                               tPriorityTask,
                               tRiskTask,
                               tUnitTypesTask,
                               tQuestionsTask,
                               tClausesTask,
                               tAccountSelectFieldTypesTask,
                               tAuditorSelectFieldTypesTask,
                               tContactSelectFieldTypesTask,
                               tSiteAuditSelectFieldTypesTask,
                               tSiteSelectFieldTypesTask,
                               tHandheldsTask,
                               tResponsiblePersonsTask,
                               tUserManagersTask,
                               tUserHandheldProfilesTask,
                               tSitesTask,
                               tAuditsTask,
                               tUserProfilesTask,
                               tBusinessTypesTask,
                               tGeoLocationsTask)
                .ConfigureAwait(false);

            lock (mCacheLock)
            {
                var tEntrySpan = TimeSpan.FromMinutes(mCacheEntryDurationMinutes);
                mAuditGroups = new ImmutableCacheEntry<AuditGroupViewModel>(
                    tAuditGroupsTask.Result.ToImmutableArray(), tEntrySpan);
                mReportProfiles = new ImmutableCacheEntry<ReportProfileViewModel>(
                    tReportProfilesTask.Result.ToImmutableArray(), tEntrySpan);
                mUsers = new ImmutableCacheEntry<UserViewModel>(
                    tUsersTask.Result.ToImmutableArray(), tEntrySpan);
                mCoverLetters = new ImmutableCacheEntry<CoverLetterViewModel>(
                    tCoverLettersTask.Result.ToImmutableArray(), tEntrySpan);
                mAccountGroups = new ImmutableCacheEntry<AccountGroupViewModel>(
                    tAccountGroupsTask.Result.ToImmutableArray(), tEntrySpan);
                mAccounts = new ImmutableCacheEntry<AccountsViewModel>(
                    tAccountsTask.Result.ToImmutableArray(), tEntrySpan);
                mQuestionCategories = new ImmutableCacheEntry<QuestionCategoryViewModel>(
                    tQuestionCategoryTask.Result.ToImmutableArray(), tEntrySpan);
                mRiskPriorityTypes = new ImmutableCacheEntry<RiskPriorityTypeViewModel>(
                    tRiskPriorityTypeTask.Result.ToImmutableArray(), tEntrySpan);
                mPriorities = new ImmutableCacheEntry<PriorityViewModel>(
                    tPriorityTask.Result.ToImmutableArray(), tEntrySpan);
                mRisks = new ImmutableCacheEntry<RiskViewModel>(
                    tRiskTask.Result.ToImmutableArray(), tEntrySpan);
                mUnitTypes = new ImmutableCacheEntry<UnitTypeViewModel>(
                    tUnitTypesTask.Result.ToImmutableArray(), tEntrySpan);
                mQuestions = new ImmutableCacheEntry<QuestionDropdownViewModel>(
                    tQuestionsTask.Result.ToImmutableArray(), tEntrySpan);
                mClauses = new ImmutableCacheEntry<ClauseDropdownViewModel>(
                    tClausesTask.Result.ToImmutableArray(), tEntrySpan);
                mAuditorSelectFieldTypes = new ImmutableCacheEntry<AuditorSelectFieldTypeViewModel>(
                    tAuditorSelectFieldTypesTask.Result.ToImmutableArray(), tEntrySpan);
                mAccountSelectFieldTypes = new ImmutableCacheEntry<AccountSelectFieldTypesViewModel>(
                    tAccountSelectFieldTypesTask.Result.ToImmutableArray(), tEntrySpan);
                mSiteAuditSelectFieldTypes = new ImmutableCacheEntry<SiteAuditSelectFieldTypeViewModel>(
                    tSiteAuditSelectFieldTypesTask.Result.ToImmutableArray(), tEntrySpan);
                mSiteSelectFieldTypes = new ImmutableCacheEntry<SiteSelectFieldTypeViewModel>(
                    tSiteSelectFieldTypesTask.Result.ToImmutableArray(), tEntrySpan);
                mContactSelectFieldTypes = new ImmutableCacheEntry<ContactSelectFieldTypeViewModel>(
                    tContactSelectFieldTypesTask.Result.ToImmutableArray(), tEntrySpan);
                mHandhelds = new ImmutableCacheEntry<HandheldViewModel>(
                    tHandheldsTask.Result.ToImmutableArray(), tEntrySpan);
                mResponsiblePersons = new ImmutableCacheEntry<ResponsiblePersonViewModel>(
                    tResponsiblePersonsTask.Result.ToImmutableArray(), tEntrySpan);
                mUserHandheldProfiles = new ImmutableCacheEntry<UserHandheldProfilesViewModel>(
                    tUserHandheldProfilesTask.Result.ToImmutableArray(), tEntrySpan);
                mUserManagers = new ImmutableCacheEntry<UserManagerViewModel>(
                    tUserManagersTask.Result.ToImmutableArray(), tEntrySpan);
                mSites = new ImmutableCacheEntry<SitesViewModel>(
                    tSitesTask.Result.ToImmutableArray(), tEntrySpan);
                mAudits = new ImmutableCacheEntry<AuditViewModel>(
                   tAuditsTask.Result.ToImmutableArray(), tEntrySpan);
                mUserProfiles = new ImmutableCacheEntry<UserProfileViewModel>(
                    tUserProfilesTask.Result.ToImmutableArray(), tEntrySpan);
                mBusinessTypes = new ImmutableCacheEntry<BusinessTypeResponse>(
                    tBusinessTypesTask.Result.ToImmutableArray(), tEntrySpan);
                mGeoLocations = new ImmutableCacheEntry<GeoLocationResponse>(
                    tGeoLocationsTask.Result.ToImmutableArray(), tEntrySpan);

                // Log summary (get counts - if there are records successful fetches will have a count > 0 )
                mLogger.LogInformation("Dropdown cache initialized successfully.  " +
                    $"AuditGroups: {{AuditGroupCount}}, " +
                    $"ReportProfiles: {{ReportProfileCount}}, " +
                    $"Users: {{UserCount}}, " +
                    $"CoverLetters: {{CoverLetterCount}}, " +
                    $"AccountGroups: {{AccountGroupCount}}, " +
                    $"Accounts: {{AccountsCount}}, " +
                    $"QuestionCategories: {{QuestionCategoryCount}}, " +
                    $"RiskPriorityTypes: {{RiskPriorityTypeCount}}, " +
                    $"RiskPriorities: {{RiskPriorityCount}}, " +
                    $"Risks: {{RisksCount}}, " +
                    $"UnitTypes: {{UnitTypesCount}}, " +
                    $"Questions: {{QuestionsCount}}, " +
                    $"Clauses: {{ClausesCount}}, " +
                    $"AuditorSelectFieldTypes: {{AuditorSelectFieldTypesCount}}, " +
                    $"ContactSelectFieldTypes: {{ContactSelectFieldTypesCount}}, " +
                    $"SiteSelectFieldTypes: {{SiteSelectFieldTypesCount}}, " +
                    $"SiteAuditSelectFieldTypes: {{SiteAuditSelectFieldTypesCount}}, " +
                    $"AccountSelectFieldTypes: {{AccountSelectFieldTypesCount}}, " +
                    $"Handhelds: {{HandheldsCount}}, " +
                    $"ResponsiblePersons: {{ResponsiblePersonsCount}}, " +
                    $"UserHandheldProfiles: {{UserHandheldProfilesCount}}, " +
                    $"UserManagers: {{UserManagersCount}}, " +
                    $"Sites: {{SitesCount}}, " +
                    $"Audits: {{AuditsCount}}, " +
                    $"UserProfiles: {{UserProfilesCount}}, " +
                    $"BusinessTypes: {{BusinessTypesCount}}, " +
                    $"GeoLocations: {{GeoLocationsCount}}",
                    mAuditGroups.Data.Count(),
                    mReportProfiles.Data.Count(),
                    mUsers.Data.Count(),
                    mCoverLetters.Data.Count(),
                    mAccountGroups.Data.Count(),
                    mAccounts.Data.Count(),
                    mQuestionCategories.Data.Count(),
                    mRiskPriorityTypes.Data.Count(),
                    mPriorities.Data.Count(),
                    mRisks.Data.Count(),
                    mUnitTypes.Data.Count(),
                    mQuestions.Data.Count(),
                    mClauses.Data.Count(),
                    mAuditorSelectFieldTypes.Data.Count(),
                    mContactSelectFieldTypes.Data.Count(),
                    mSiteSelectFieldTypes.Data.Count(),
                    mSiteAuditSelectFieldTypes.Data.Count(),
                    mAccountSelectFieldTypes.Data.Count(),
                    mHandhelds.Data.Count(),
                    mResponsiblePersons.Data.Count(),
                    mUserHandheldProfiles.Data.Count(),
                    mUserManagers.Data.Count(),
                    mSites.Data.Count(),
                    mAudits.Data.Count(),
                    mUserProfiles.Data.Count(),
                    mBusinessTypes.Data.Count(),
                    mGeoLocations.Data.Count());
            }
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error initializing dropdown cache");
            // Do not rethrow here so the hosted service can continue and retry later,
            // unless you explicitly prefer the service to stop on first failure.
            // throw;
        }
    }

    public async Task InitializeCacheAsync(DropdownCacheName cacheName)
    {
        var tEntrySpan = TimeSpan.FromMinutes(mCacheEntryDurationMinutes);

        switch (cacheName)
        {
            case DropdownCacheName.BusinessTypes:
                mLogger.LogInformation("Refreshing BusinessTypes cache...");
                var businessTypes = await FetchBusinessTypesAsync();
                lock (mCacheLock)
                {
                    mBusinessTypes = new ImmutableCacheEntry<BusinessTypeResponse>(businessTypes.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.AuditGroups:
                mLogger.LogInformation("Refreshing AuditGroups cache...");
                var auditGroups = await FetchAuditGroupsAsync();
                lock (mCacheLock)
                {
                    mAuditGroups = new ImmutableCacheEntry<AuditGroupViewModel>(auditGroups.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.ReportProfiles:
                mLogger.LogInformation("Refreshing ReportProfiles cache...");
                var reportProfiles = await FetchReportProfilesAsync();
                lock (mCacheLock)
                {
                    mReportProfiles = new ImmutableCacheEntry<ReportProfileViewModel>(reportProfiles.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.Users:
                mLogger.LogInformation("Refreshing Users cache...");
                var users = await FetchUsersAsync();
                lock (mCacheLock)
                {
                    mUsers = new ImmutableCacheEntry<UserViewModel>(users.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.CoverLetters:
                mLogger.LogInformation("Refreshing CoverLetters cache...");
                var coverLetters = await FetchCoverLettersAsync();
                lock (mCacheLock)
                {
                    mCoverLetters = new ImmutableCacheEntry<CoverLetterViewModel>(coverLetters.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.AccountGroups:
                mLogger.LogInformation("Refreshing AccountGroups cache...");
                var accountGroups = await FetchAccountGroupsAsync();
                lock (mCacheLock)
                {
                    mAccountGroups = new ImmutableCacheEntry<AccountGroupViewModel>(accountGroups.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.Accounts:
                mLogger.LogInformation("Refreshing Accounts cache...");
                var accounts = await FetchAccountsAsync();
                lock (mCacheLock)
                {
                    mAccounts = new ImmutableCacheEntry<AccountsViewModel>(accounts.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.QuestionCategories:
                mLogger.LogInformation("Refreshing QuestionCategories cache...");
                var questionCategories = await FetchQuestionCategoryAsync();
                lock (mCacheLock)
                {
                    mQuestionCategories = new ImmutableCacheEntry<QuestionCategoryViewModel>(questionCategories.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.RiskPriorityTypes:
                mLogger.LogInformation("Refreshing RiskPriorityTypes cache...");
                var riskPriorityTypes = await FetchRiskPriorityTypeAsync();
                lock (mCacheLock)
                {
                    mRiskPriorityTypes = new ImmutableCacheEntry<RiskPriorityTypeViewModel>(riskPriorityTypes.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.Priorities:
                mLogger.LogInformation("Refreshing Priorities cache...");
                var priorities = await FetchPriorityAsync();
                lock (mCacheLock)
                {
                    mPriorities = new ImmutableCacheEntry<PriorityViewModel>(priorities.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.Risks:
                mLogger.LogInformation("Refreshing Risks cache...");
                var risks = await FetchRiskAsync();
                lock (mCacheLock)
                {
                    mRisks = new ImmutableCacheEntry<RiskViewModel>(risks.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.UnitTypes:
                mLogger.LogInformation("Refreshing UnitTypes cache...");
                var unitTypes = await FetchUnitTypesAsync();
                lock (mCacheLock)
                {
                    mUnitTypes = new ImmutableCacheEntry<UnitTypeViewModel>(unitTypes.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.Questions:
                mLogger.LogInformation("Refreshing Questions cache...");
                var questions = await FetchQuestionsAsync();
                lock (mCacheLock)
                {
                    mQuestions = new ImmutableCacheEntry<QuestionDropdownViewModel>(questions.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.Clauses:
                mLogger.LogInformation("Refreshing Clauses cache...");
                var clauses = await FetchClausesAsync();
                lock (mCacheLock)
                {
                    mClauses = new ImmutableCacheEntry<ClauseDropdownViewModel>(clauses.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.AccountSelectFieldTypes:
                mLogger.LogInformation("Refreshing AccountSelectFieldTypes cache...");
                var accountSelectFieldTypes = await FetchAccountSelectFieldTypesAsync();
                lock (mCacheLock)
                {
                    mAccountSelectFieldTypes = new ImmutableCacheEntry<AccountSelectFieldTypesViewModel>(accountSelectFieldTypes.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.AuditorSelectFieldTypes:
                mLogger.LogInformation("Refreshing AuditorSelectFieldTypes cache...");
                var auditorSelectFieldTypes = await FetchAuditorSelectFieldTypesAsync();
                lock (mCacheLock)
                {
                    mAuditorSelectFieldTypes = new ImmutableCacheEntry<AuditorSelectFieldTypeViewModel>(auditorSelectFieldTypes.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.ContactSelectFieldTypes:
                mLogger.LogInformation("Refreshing ContactSelectFieldTypes cache...");
                var contactSelectFieldTypes = await FetchContactSelectFieldTypesAsync();
                lock (mCacheLock)
                {
                    mContactSelectFieldTypes = new ImmutableCacheEntry<ContactSelectFieldTypeViewModel>(contactSelectFieldTypes.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.SiteAuditSelectFieldTypes:
                mLogger.LogInformation("Refreshing SiteAuditSelectFieldTypes cache...");
                var siteAuditSelectFieldTypes = await FetchSiteAuditSelectFieldTypesAsync();
                lock (mCacheLock)
                {
                    mSiteAuditSelectFieldTypes = new ImmutableCacheEntry<SiteAuditSelectFieldTypeViewModel>(siteAuditSelectFieldTypes.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.SiteSelectFieldTypes:
                mLogger.LogInformation("Refreshing SiteSelectFieldTypes cache...");
                var siteSelectFieldTypes = await FetchSiteSelectFieldTypesAsync();
                lock (mCacheLock)
                {
                    mSiteSelectFieldTypes = new ImmutableCacheEntry<SiteSelectFieldTypeViewModel>(siteSelectFieldTypes.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.Handhelds:
                mLogger.LogInformation("Refreshing Handhelds cache...");
                var handhelds = await FetchHandheldsAsync();
                lock (mCacheLock)
                {
                    mHandhelds = new ImmutableCacheEntry<HandheldViewModel>(handhelds.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.ResponsiblePersons:
                mLogger.LogInformation("Refreshing ResponsiblePersons cache...");
                var responsiblePersons = await FetchResponsiblePersonsAsync();
                lock (mCacheLock)
                {
                    mResponsiblePersons = new ImmutableCacheEntry<ResponsiblePersonViewModel>(responsiblePersons.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.UserManagers:
                mLogger.LogInformation("Refreshing UserManagers cache...");
                var userManagers = await FetchUserManagersAsync();
                lock (mCacheLock)
                {
                    mUserManagers = new ImmutableCacheEntry<UserManagerViewModel>(userManagers.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.UserHandheldProfiles:
                mLogger.LogInformation("Refreshing UserHandheldProfiles cache...");
                var userHandheldProfiles = await FetchUserHandheldProfilesAsync();
                lock (mCacheLock)
                {
                    mUserHandheldProfiles = new ImmutableCacheEntry<UserHandheldProfilesViewModel>(userHandheldProfiles.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.Sites:
                mLogger.LogInformation("Refreshing Sites cache...");
                var sites = await FetchSitesAsync();
                lock (mCacheLock)
                {
                    mSites = new ImmutableCacheEntry<SitesViewModel>(sites.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.Audits:
                mLogger.LogInformation("Refreshing Audits cache...");
                var audits = await FetchAuditsAsync();
                lock (mCacheLock)
                {
                    mAudits = new ImmutableCacheEntry<AuditViewModel>(audits.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.UserProfiles:
                mLogger.LogInformation("Refreshing UserProfiles cache...");
                var userProfiles = await FetchUserProfilesAsync();
                lock (mCacheLock)
                {
                    mUserProfiles = new ImmutableCacheEntry<UserProfileViewModel>(userProfiles.ToImmutableArray(), tEntrySpan);
                }
                break;
            case DropdownCacheName.GeoLocations:
                mLogger.LogInformation("Refreshing GeoLocations cache...");
                var geoLocations = await FetchGeoLocationsAsync();
                lock (mCacheLock)
                {
                    mGeoLocations = new ImmutableCacheEntry<GeoLocationResponse>(geoLocations.ToImmutableArray(), tEntrySpan);
                }
                break;
            default:
                throw new ArgumentException($"Unknown cache name: {cacheName}");
        }
    }

    public async Task RefreshCacheAsync()
    {
        mLogger.LogInformation("Refreshing dropdown cache...");
        await InitializeCacheAsync().ConfigureAwait(false);
    }
    #endregion

    #region API Fetch Methods
    private async Task<IEnumerable<AuditGroupViewModel>> FetchAuditGroupsAsync()
    {
        return await FetchAndMapAsync<AuditGroup, AuditGroupViewModel>(
            "api/auditgroup/GetAllAuditGroupsAsync",
            nameof(FetchAuditGroupsAsync));
    }

    private async Task<IEnumerable<ReportProfileViewModel>> FetchReportProfilesAsync()
    {
        return await FetchAndMapAsync<ReportProfile, ReportProfileViewModel>(
            "api/reportprofile/GetAllReportProfilesAsync",
            nameof(FetchReportProfilesAsync));
    }

    private async Task<IEnumerable<UserViewModel>> FetchUsersAsync()
    {
        return await FetchAndMapAsync<User, UserViewModel>(
            "api/user/GetAllUsersAsync",
            nameof(FetchUsersAsync));
    }

    private async Task<IEnumerable<CoverLetterViewModel>> FetchCoverLettersAsync()
    {
        return await FetchAndMapAsync<CoverLetter, CoverLetterViewModel>(
            "api/coverletter/GetAllCoverLettersAsync",
            nameof(FetchCoverLettersAsync));
    }

    private async Task<IEnumerable<AccountGroupViewModel>> FetchAccountGroupsAsync()
    {
        return await FetchAndMapAsync<AccountGroup, AccountGroupViewModel>(
            "api/accountgroup/GetAllAccountGroupsAsync",
            nameof(FetchAccountGroupsAsync));
    }

    private async Task<IEnumerable<AccountsViewModel>> FetchAccountsAsync()
    {
        return await FetchAndMapAsync<Account, AccountsViewModel>(
            "api/account/GetAllAccountsAsync",
            nameof(FetchAccountsAsync));
    }

    private async Task<IEnumerable<QuestionCategoryViewModel>> FetchQuestionCategoryAsync()
    {
        return await FetchAndMapAsync<QuestionCategory, QuestionCategoryViewModel>(
            "api/questioncategory/GetAllQuestionCategoriesAsync",
            nameof(FetchQuestionCategoryAsync));
    }

    private async Task<IEnumerable<RiskPriorityTypeViewModel>> FetchRiskPriorityTypeAsync()
    {
        return await FetchAndMapAsync<RiskPriorityType, RiskPriorityTypeViewModel>(
            "api/riskprioritytype/GetAllRiskPriorityTypesAsync",
            nameof(FetchRiskPriorityTypeAsync));
    }

    private async Task<IEnumerable<PriorityViewModel>> FetchPriorityAsync()
    {
        return await FetchAndMapAsync<Core.Models.Priority, PriorityViewModel>(
            "api/priority/GetAllPrioritiesAsync",
            nameof(FetchPriorityAsync));
    }

    private async Task<IEnumerable<RiskViewModel>> FetchRiskAsync()
    {
        return await FetchAndMapAsync<Core.Models.Risk, RiskViewModel>(
            "api/risk/GetAllRisksAsync",
            nameof(FetchRiskAsync));
    }

    private async Task<IEnumerable<UnitTypeViewModel>> FetchUnitTypesAsync()
    {
        return await FetchViewModelsAsync<UnitTypeViewModel>(
            "api/dropdown/GetAllUnitTypesAsync",
            nameof(FetchUnitTypesAsync));
    }

    private async Task<IEnumerable<QuestionDropdownViewModel>> FetchQuestionsAsync()
    {
        return await FetchViewModelsAsync<QuestionDropdownViewModel>(
            "api/dropdown/GetAllQuestionsAsync",
            nameof(FetchQuestionsAsync));
    }

    private async Task<IEnumerable<ClauseDropdownViewModel>> FetchClausesAsync()
    {
        return await FetchViewModelsAsync<ClauseDropdownViewModel>(
            "api/dropdown/GetAllClausesAsync",
            nameof(FetchClausesAsync));
    }

    private async Task<IEnumerable<SiteSelectFieldTypeViewModel>> FetchSiteSelectFieldTypesAsync()
    {
        return await FetchAndMapAsync<Core.Models.Site, SiteSelectFieldTypeViewModel>(
            "api/dropdown/GetAllPrioritiesAsync",
            nameof(FetchSiteSelectFieldTypesAsync));
    }

    private async Task<IEnumerable<SiteAuditSelectFieldTypeViewModel>> FetchSiteAuditSelectFieldTypesAsync()
    {
        return await FetchAndMapAsync<Core.Models.SiteAudit, SiteAuditSelectFieldTypeViewModel>(
            "api/dropdown/GetSiteAuditSelectFieldTypesAsync",
            nameof(FetchSiteAuditSelectFieldTypesAsync));
    }

    private async Task<IEnumerable<ContactSelectFieldTypeViewModel>> FetchContactSelectFieldTypesAsync()
    {
        return await FetchAndMapAsync<Core.Models.Contact, ContactSelectFieldTypeViewModel>(
            "api/dropdown/GetContactSelectFieldTypesAsync",
            nameof(FetchContactSelectFieldTypesAsync));
    }

    private async Task<IEnumerable<AuditorSelectFieldTypeViewModel>> FetchAuditorSelectFieldTypesAsync()
    {
        return await FetchAndMapAsync<Core.Models.User, AuditorSelectFieldTypeViewModel>(
            "api/dropdown/GetAuditorSelectFieldTypesAsync",
            nameof(FetchAuditorSelectFieldTypesAsync));
    }

    private async Task<IEnumerable<AccountSelectFieldTypesViewModel>> FetchAccountSelectFieldTypesAsync()
    {
        return await FetchAndMapAsync<Core.Models.Account, AccountSelectFieldTypesViewModel>(
            "api/dropdown/GetAccountSelectFieldTypesAsync",
            nameof(FetchAccountSelectFieldTypesAsync));
    }

    private async Task<IEnumerable<HandheldViewModel>> FetchHandheldsAsync()
    {
        return await FetchAndMapAsync<Core.Models.Handheld, HandheldViewModel>(
            "api/dropdown/GetAllHandheldsAsync",
            nameof(FetchHandheldsAsync));
    }

    private async Task<IEnumerable<ResponsiblePersonViewModel>> FetchResponsiblePersonsAsync()
    {
        return await FetchViewModelsAsync<ResponsiblePersonViewModel>(
            "api/user/GetResponsiblePersonsAsync",
            nameof(FetchResponsiblePersonsAsync));
    }

    private async Task<IEnumerable<AuditViewModel>> FetchAuditsByAuditGroupIdAsync(int auditGroupId = 1)
    {
        return await FetchAndMapAsync<Core.Models.Audit, AuditViewModel>(
            $"api/audit/GetAuditsByGroupIdAsync?auditGroupId={auditGroupId}",
            nameof(FetchAuditsByAuditGroupIdAsync));
    }

    private async Task<IEnumerable<UserManagerViewModel>> FetchUserManagersAsync(int userId = 1)
    {
        return await FetchViewModelsAsync<UserManagerViewModel>(
            $"api/user/GetUserManagerByIdAsync?id={userId}",
            nameof(FetchUserManagersAsync));
    }

    private async Task<IEnumerable<UserHandheldProfilesViewModel>> FetchUserHandheldProfilesAsync()
    {
        return await FetchAndMapAsync<Core.Models.HandheldProfile, UserHandheldProfilesViewModel>(
            "api/handheldprofile/GetUserHandheldProfilesForComboAsync",
            nameof(FetchUserHandheldProfilesAsync));
    }

    private async Task<IEnumerable<UserProfileViewModel>> FetchUserProfilesAsync()
    {
        return await FetchAndMapAsync<Core.Models.UserProfile, UserProfileViewModel>(
            "api/userprofile/GetAllUserProfilesAsync",
            nameof(FetchUserProfilesAsync));
    }

    private async Task<IEnumerable<BusinessTypeResponse>> FetchBusinessTypesAsync()
    {
        return await FetchAndMapAsync<Core.Models.BusinessType, BusinessTypeResponse>(
            "api/businesstype/GetAllBusinessTypesAsync",
            nameof(FetchBusinessTypesAsync));
    }

    private async Task<IEnumerable<GeoLocationResponse>> FetchGeoLocationsAsync()
    {
        return await FetchAndMapAsync<Core.Models.GeoLocation, GeoLocationResponse>(
            "api/geolocation/GetAllGeoLocationsAsync",
            nameof(FetchGeoLocationsAsync));
    }

    private async Task<IEnumerable<SitesViewModel>> FetchSitesAsync()
    {
        return await FetchAndMapAsync<Core.Models.Site, SitesViewModel>(
            $"api/site/GetAllSitesAsync",
            nameof(FetchSitesAsync));
    }

    private async Task<IEnumerable<AuditViewModel>> FetchAuditsAsync()
    {
        return await FetchAndMapAsync<Core.Models.Audit, AuditViewModel>(
            $"api/audit/GetAllAuditsAsync",
            nameof(FetchAuditsAsync));
    }

    /// <summary>
    /// Generic method to fetch, deserialize, and map API responses
    /// </summary>
    private async Task<IEnumerable<TViewModel>> FetchAndMapAsync<TModel, TViewModel>(
        string endpoint,
        string methodName)
        where TViewModel : class
        where TModel : class
    {
        try
        {
            var tClient = mHttpClientFactory.CreateClient("AuditNowApiClient");
            var tResponse = await tClient.GetAsync(endpoint).ConfigureAwait(false);

            if (!tResponse.IsSuccessStatusCode)
            {
                mLogger.LogWarning("{MethodName} failed: {Status} {Reason}",
                    methodName, tResponse.StatusCode, tResponse.ReasonPhrase);
                return Enumerable.Empty<TViewModel>();
            }

            var tJsonResult = await tResponse.Content.ReadAsStringAsync().ConfigureAwait(false);

            // Parse the root.  API might return { result: [... ], count: N } or just an array [...]
            var tRootToken = JToken.Parse(tJsonResult);
            JArray tResultArray;

            if (tRootToken.Type == JTokenType.Object && tRootToken["result"] != null)
            {
                tResultArray = (JArray)tRootToken["result"]!;
            }
            else if (tRootToken.Type == JTokenType.Array)
            {
                tResultArray = (JArray)tRootToken;
            }
            else
            {
                mLogger.LogWarning("{MethodName} returned unexpected shape", methodName);
                return Enumerable.Empty<TViewModel>();
            }

            // Deserialize and map
            var tModels = tResultArray?.ToObject<List<TModel>>(mJsonSerializer) ?? new List<TModel>();
            var tViewModels = mMapper.Map<IEnumerable<TViewModel>>(tModels);

            return tViewModels;
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error in {MethodName}", methodName);
            return Enumerable.Empty<TViewModel>();
        }
    }

    private async Task<IEnumerable<TViewModel>> FetchViewModelsAsync<TViewModel>(
        string endpoint,
        string methodName)
        where TViewModel : class
    {
        try
        {
            var tClient = mHttpClientFactory.CreateClient("AuditNowApiClient");
            var tResponse = await tClient.GetAsync(endpoint).ConfigureAwait(false);

            if (!tResponse.IsSuccessStatusCode)
            {
                mLogger.LogWarning("{MethodName} failed: {Status} {Reason}",
                    methodName, tResponse.StatusCode, tResponse.ReasonPhrase);
                return Enumerable.Empty<TViewModel>();
            }

            var tJsonResult = await tResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
            var tRootToken = JToken.Parse(tJsonResult);
            JArray tResultArray;

            if (tRootToken.Type == JTokenType.Object && tRootToken["result"] != null)
                tResultArray = (JArray)tRootToken["result"]!;
            else if (tRootToken.Type == JTokenType.Array)
                tResultArray = (JArray)tRootToken;
            else
            {
                mLogger.LogWarning("{MethodName} returned unexpected shape", methodName);
                return Enumerable.Empty<TViewModel>();
            }

            return tResultArray.ToObject<List<TViewModel>>(mJsonSerializer) ?? Enumerable.Empty<TViewModel>();
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error in {MethodName}", methodName);
            return Enumerable.Empty<TViewModel>();
        }
    }
    #endregion

    #region Cache Clearing Methods
    public async Task ClearCache(string cacheName, bool reloadCache = false)
    {
        var tEntrySpan = TimeSpan.FromMinutes(mCacheEntryDurationMinutes);
        switch (Enum.Parse<DropdownCacheName>(cacheName))
        {
            case DropdownCacheName.BusinessTypes:
                mBusinessTypes = new ImmutableCacheEntry<BusinessTypeResponse>(ImmutableArray<BusinessTypeResponse>.Empty, tEntrySpan);
                if (reloadCache)
                    await InitializeCacheAsync(DropdownCacheName.BusinessTypes);
                break;
            case DropdownCacheName.AuditGroups:
                mAuditGroups = new ImmutableCacheEntry<AuditGroupViewModel>(ImmutableArray<AuditGroupViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await InitializeCacheAsync(DropdownCacheName.AuditGroups);
                break;
            case DropdownCacheName.ReportProfiles:
                mReportProfiles = new ImmutableCacheEntry<ReportProfileViewModel>(ImmutableArray<ReportProfileViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchReportProfilesAsync();
                break;
            case DropdownCacheName.Users:
                mUsers = new ImmutableCacheEntry<UserViewModel>(ImmutableArray<UserViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchUsersAsync();
                break;
            case DropdownCacheName.CoverLetters:
                mCoverLetters = new ImmutableCacheEntry<CoverLetterViewModel>(ImmutableArray<CoverLetterViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchCoverLettersAsync();
                break;
            case DropdownCacheName.AccountGroups:
                mAccountGroups = new ImmutableCacheEntry<AccountGroupViewModel>(ImmutableArray<AccountGroupViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchAccountGroupsAsync();
                break;
            case DropdownCacheName.Accounts:
                mAccounts = new ImmutableCacheEntry<AccountsViewModel>(ImmutableArray<AccountsViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchAccountsAsync();
                break;
            case DropdownCacheName.QuestionCategories:
                mQuestionCategories = new ImmutableCacheEntry<QuestionCategoryViewModel>(ImmutableArray<QuestionCategoryViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchQuestionCategoryAsync();
                break;
            case DropdownCacheName.RiskPriorityTypes:
                mRiskPriorityTypes = new ImmutableCacheEntry<RiskPriorityTypeViewModel>(ImmutableArray<RiskPriorityTypeViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchRiskPriorityTypeAsync();
                break;
            case DropdownCacheName.Priorities:
                mPriorities = new ImmutableCacheEntry<PriorityViewModel>(ImmutableArray<PriorityViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchPriorityAsync();
                break;
            case DropdownCacheName.Risks:
                mRisks = new ImmutableCacheEntry<RiskViewModel>(ImmutableArray<RiskViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchRiskAsync();
                break;
            case DropdownCacheName.UnitTypes:
                mUnitTypes = new ImmutableCacheEntry<UnitTypeViewModel>(ImmutableArray<UnitTypeViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchUnitTypesAsync();
                break;
            case DropdownCacheName.Questions:
                mQuestions = new ImmutableCacheEntry<QuestionDropdownViewModel>(ImmutableArray<QuestionDropdownViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchQuestionsAsync();
                break;
            case DropdownCacheName.Clauses:
                mClauses = new ImmutableCacheEntry<ClauseDropdownViewModel>(ImmutableArray<ClauseDropdownViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchClausesAsync();
                break;
            case DropdownCacheName.AccountSelectFieldTypes:
                mAccountSelectFieldTypes = new ImmutableCacheEntry<AccountSelectFieldTypesViewModel>(ImmutableArray<AccountSelectFieldTypesViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchAccountSelectFieldTypesAsync();
                break;
            case DropdownCacheName.AuditorSelectFieldTypes:
                mAuditorSelectFieldTypes = new ImmutableCacheEntry<AuditorSelectFieldTypeViewModel>(ImmutableArray<AuditorSelectFieldTypeViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchAuditorSelectFieldTypesAsync();
                break;
            case DropdownCacheName.ContactSelectFieldTypes:
                mContactSelectFieldTypes = new ImmutableCacheEntry<ContactSelectFieldTypeViewModel>(ImmutableArray<ContactSelectFieldTypeViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchContactSelectFieldTypesAsync();
                break;
            case DropdownCacheName.SiteAuditSelectFieldTypes:
                mSiteAuditSelectFieldTypes = new ImmutableCacheEntry<SiteAuditSelectFieldTypeViewModel>(ImmutableArray<SiteAuditSelectFieldTypeViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchSiteAuditSelectFieldTypesAsync();
                break;
            case DropdownCacheName.SiteSelectFieldTypes:
                mSiteSelectFieldTypes = new ImmutableCacheEntry<SiteSelectFieldTypeViewModel>(ImmutableArray<SiteSelectFieldTypeViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchSiteSelectFieldTypesAsync();
                break;
            case DropdownCacheName.Handhelds:
                mHandhelds = new ImmutableCacheEntry<HandheldViewModel>(ImmutableArray<HandheldViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchHandheldsAsync();
                break;
            case DropdownCacheName.ResponsiblePersons:
                mResponsiblePersons = new ImmutableCacheEntry<ResponsiblePersonViewModel>(ImmutableArray<ResponsiblePersonViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchResponsiblePersonsAsync();
                break;
            case DropdownCacheName.UserManagers:
                mUserManagers = new ImmutableCacheEntry<UserManagerViewModel>(ImmutableArray<UserManagerViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchUserManagersAsync();
                break;
            case DropdownCacheName.UserHandheldProfiles:
                mUserHandheldProfiles = new ImmutableCacheEntry<UserHandheldProfilesViewModel>(ImmutableArray<UserHandheldProfilesViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchUserHandheldProfilesAsync();
                break;
            case DropdownCacheName.Sites:
                mSites = new ImmutableCacheEntry<SitesViewModel>(ImmutableArray<SitesViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchSitesAsync();
                break;
            case DropdownCacheName.Audits:
                mAudits = new ImmutableCacheEntry<AuditViewModel>(ImmutableArray<AuditViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchAuditsAsync();
                break;
            case DropdownCacheName.UserProfiles:
                mUserProfiles = new ImmutableCacheEntry<UserProfileViewModel>(ImmutableArray<UserProfileViewModel>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchUserProfilesAsync();
                break;
            case DropdownCacheName.GeoLocations:
                mGeoLocations = new ImmutableCacheEntry<GeoLocationResponse>(ImmutableArray<GeoLocationResponse>.Empty, tEntrySpan);
                if (reloadCache)
                    await FetchGeoLocationsAsync();
                break;
            default:
                throw new ArgumentException($"Unknown cache name: {cacheName}");
        }
    }

    public async Task ClearAllCaches(bool reloadCache = false)
    {
        mBusinessTypes = new ImmutableCacheEntry<BusinessTypeResponse>(ImmutableArray<BusinessTypeResponse>.Empty, TimeSpan.Zero);
        mGeoLocations = new ImmutableCacheEntry<GeoLocationResponse>(ImmutableArray<GeoLocationResponse>.Empty, TimeSpan.Zero);
        mAuditGroups = new ImmutableCacheEntry<AuditGroupViewModel>(ImmutableArray<AuditGroupViewModel>.Empty, TimeSpan.Zero);
        mUnitTypes = new ImmutableCacheEntry<UnitTypeViewModel>(ImmutableArray<UnitTypeViewModel>.Empty, TimeSpan.Zero);
        mQuestions = new ImmutableCacheEntry<QuestionDropdownViewModel>(ImmutableArray<QuestionDropdownViewModel>.Empty, TimeSpan.Zero);
        mClauses = new ImmutableCacheEntry<ClauseDropdownViewModel>(ImmutableArray<ClauseDropdownViewModel>.Empty, TimeSpan.Zero);
        // ...clear other caches as needed

        if (reloadCache)
        {
            // Optionally reload all caches
            await InitializeCacheAsync();
        }
    }
    #endregion

    #endregion
}

#region Extension Methods to Convert Select Field Type ViewModels to SelectListItems for Dropdowns
public static class SelectListItemExtensions
{
    public static IEnumerable<SelectListItem> ToAccountSelectListItems(this IEnumerable<AccountSelectFieldTypesViewModel> items)
    {
        var selectList = new List<SelectListItem>();

        foreach (var item in items)
        {
            var properties = item.GetType().GetProperties();
            foreach (var prop in properties)
            {
                var value = prop.GetValue(item) as string;
                if (!string.IsNullOrEmpty(value))
                {
                    selectList.Add(new SelectListItem
                    {
                        Text = prop.Name,
                        Value = prop.Name
                    });
                }
            }
        }

        // Remove duplicates (if multiple items have the same property)
        return selectList.GroupBy(x => x.Value).Select(g => g.First()).ToList();
    }

    public static IEnumerable<SelectListItem> ToAuditorSelectListItems(this IEnumerable<AuditorSelectFieldTypeViewModel> items)
    {
        var selectList = new List<SelectListItem>();

        foreach (var item in items)
        {
            var properties = item.GetType().GetProperties();
            foreach (var prop in properties)
            {
                var value = prop.GetValue(item) as string;
                if (!string.IsNullOrEmpty(value))
                {
                    selectList.Add(new SelectListItem
                    {
                        Text = prop.Name,
                        Value = prop.Name
                    });
                }
            }
        }

        // Remove duplicates (if multiple items have the same property)
        return selectList.GroupBy(x => x.Value).Select(g => g.First()).ToList();
    }

    public static IEnumerable<SelectListItem> ToContactSelectListItems(this IEnumerable<ContactSelectFieldTypeViewModel> items)
    {
        var selectList = new List<SelectListItem>();

        foreach (var item in items)
        {
            var properties = item.GetType().GetProperties();
            foreach (var prop in properties)
            {
                var value = prop.GetValue(item) as string;
                if (!string.IsNullOrEmpty(value))
                {
                    selectList.Add(new SelectListItem
                    {
                        Text = prop.Name,
                        Value = prop.Name
                    });
                }
            }
        }

        // Remove duplicates (if multiple items have the same property)
        return selectList.GroupBy(x => x.Value).Select(g => g.First()).ToList();
    }

    public static IEnumerable<SelectListItem> ToSiteAuditSelectListItems(this IEnumerable<SiteAuditSelectFieldTypeViewModel> items)
    {
        var selectList = new List<SelectListItem>();

        foreach (var item in items)
        {
            var properties = item.GetType().GetProperties();
            foreach (var prop in properties)
            {
                var value = prop.GetValue(item) as string;
                if (!string.IsNullOrEmpty(value))
                {
                    selectList.Add(new SelectListItem
                    {
                        Text = prop.Name,
                        Value = prop.Name
                    });
                }
            }
        }

        // Remove duplicates (if multiple items have the same property)
        return selectList.GroupBy(x => x.Value).Select(g => g.First()).ToList();
    }

    public static IEnumerable<SelectListItem> ToSiteSelectListItems(this IEnumerable<SiteSelectFieldTypeViewModel> items)
    {
        var selectList = new List<SelectListItem>();

        foreach (var item in items)
        {
            var properties = item.GetType().GetProperties();
            foreach (var prop in properties)
            {
                var value = prop.GetValue(item) as string;
                if (!string.IsNullOrEmpty(value))
                {
                    selectList.Add(new SelectListItem
                    {
                        Text = prop.Name,
                        Value = prop.Name
                    });
                }
            }
        }

        // Remove duplicates (if multiple items have the same property)
        return selectList.GroupBy(x => x.Value).Select(g => g.First()).ToList();
    }
}
#endregion
