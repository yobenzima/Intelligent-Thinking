using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.CrossCutting.Identity;
using AuditNow.Services.Accounts;
using AuditNow.Services.ActionsImpl;
using AuditNow.Services.AffectedParties;
using AuditNow.Services.API.Security.Authorization;
using AuditNow.Services.AuditGroups;
using AuditNow.Services.Audits;
using AuditNow.Services.BusinessTypes;
using AuditNow.Services.Contacts;
using AuditNow.Services.CoverLetters;
using AuditNow.Services.DelayReasons;
using AuditNow.Services.DistributionLists;
using AuditNow.Services.Dropdowns;
using AuditNow.Services.Emails;
using AuditNow.Services.Events;
using AuditNow.Services.GeoLocations;
using AuditNow.Services.Handhelds;
using AuditNow.Services.Incidents;
using AuditNow.Services.JwtTokens;
using AuditNow.Services.Locations;
using AuditNow.Services.MergeFields;
using AuditNow.Services.MiscellaneousTypes;
using AuditNow.Services.Priorities;
using AuditNow.Services.ProductGroups;
using AuditNow.Services.Profiles;
using AuditNow.Services.Questions;
using AuditNow.Services.ResponsiblePersons;
using AuditNow.Services.Reporting;
using AuditNow.Services.RootCauses;
using AuditNow.Services.Risks;
using AuditNow.Services.Security;
using AuditNow.Services.Sites;
using AuditNow.Services.Statuses;
using AuditNow.Services.TemplateTypes;
using AuditNow.Services.TitleAlignments;
using AuditNow.Services.UserRoles;

using Autofac.Core;

using Microsoft.AspNetCore.Authorization;
using AuditNow.Services.SiteAudits;
using AuditNow.Services.AuditTrees;
using AuditNow.Services.Configuration;
using AuditNow.Services.RiskPriorities;

namespace AuditNow.Services.API.Configurations;

public static class RepositoryConfig
{
    public static WebApplicationBuilder RegisterRepositories(this WebApplicationBuilder builder)
    {
        Guard.Against.Null(builder, nameof(builder));

        // Register repositories
        builder.Services.AddTransient<IEntityService<Audit>, AuditService>();
        builder.Services.AddTransient<IEntityReadService<Audit>, AuditService>();
        builder.Services.AddTransient<IEntityWriteService<Audit>, AuditService>();
        builder.Services.AddTransient<IEntityTreeService<Audit>, AuditService>();

        builder.Services.AddTransient<IEntityReadService<SiteAudit>, SiteAuditService>();
        builder.Services.AddTransient<IEntityWriteService<SiteAudit>, SiteAuditService>();

        builder.Services.AddScoped<SiteAuditService>();
        builder.Services.AddScoped<ISiteAuditSectionDataService, SiteAuditSectionDataService>();
        builder.Services.AddScoped<ISiteAuditSubSectionDataService, SiteAuditSubSectionDataService>();
        builder.Services.AddScoped<ISiteAuditParagraphDataService, SiteAuditParagraphDataService>();
        builder.Services.AddScoped<ISiteAuditClauseDataService, SiteAuditClauseDataService>();
        builder.Services.AddScoped<ISiteAuditQuestionDataService, SiteAuditQuestionDataService>();
        builder.Services.AddScoped<ISiteAuditWorkflowDefinitionProvider, SiteAuditWorkflowDefinitionProvider>();
        builder.Services.AddScoped<ISiteAuditWorkflowStateService, SiteAuditWorkflowStateService>();
        builder.Services.AddScoped<DropdownHelperService>();

        // Currently for testing
        builder.Services.AddScoped<IAuditHierarchyService, AuditHierarchyService>();

        builder.Services.AddTransient<IEntityService<AuditGroup>, AuditGroupService>();
        builder.Services.AddTransient<IEntityService<ReportProfile>, ReportProfileService>();
        builder.Services.AddTransient<IEntityService<User>, UserService>();
        builder.Services.AddTransient<IEntityService<UserProfile>, UserProfileService>();
        builder.Services.AddTransient<IEntityService<CoverLetter>, CoverLetterService>();
        builder.Services.AddTransient<IEntityService<AccountGroup>, AccountGroupService>();
        builder.Services.AddTransient<IEntityService<Account>, AccountService>();
        builder.Services.AddTransient<IEntityService<QuestionCategory>, QuestionCategoryService>();
        builder.Services.AddTransient<IEntityService<RiskPriorityType>, RiskPriorityTypeService>();
        builder.Services.AddTransient<IEntityService<Risk>, RiskService>();
        builder.Services.AddTransient<IEntityService<Priority>, PriorityService>();
        builder.Services.AddTransient<IEntityService<Contact>, ContactService>();
        builder.Services.AddTransient<IEntityService<DelayReason>, DelayReasonService>();
        builder.Services.AddTransient<IEntityService<Location>, LocationService>();
        builder.Services.AddTransient<IEntityService<GeoLocation>, GeoLocationService>();
        builder.Services.AddTransient<IEntityService<DistributionList>, DistributionListService>();
        builder.Services.AddTransient<IEntityService<IncidentType>, IncidentTypeService>();
        builder.Services.AddTransient<IEntityService<Incident>, IncidentService>();
        builder.Services.AddTransient<IEntityService<IncidentActions>, IncidentActionsService>();
        builder.Services.AddTransient<IEntityService<IncidentSource>, IncidentSourceService>();
        builder.Services.AddTransient<IEntityService<IncidentTitle>, IncidentTitleService>();
        builder.Services.AddTransient<IEntityService<Handheld>, HandheldService>();
        builder.Services.AddTransient<IEntityService<HandheldProfile>, HandheldProfileService>();
        builder.Services.AddTransient<IEntityService<MergeField>, MergeFieldService>();
        builder.Services.AddTransient<IEntityService<Profile>, ProfileService>();
        builder.Services.AddScoped<IEntityService<Site>, SiteService>();
        builder.Services.AddTransient<IEntityService<Actions>, ActionsService>();
        builder.Services.AddTransient<IEntityService<ActionsQuestionCategory>, ActionsQuestionCategoryService>();
        builder.Services.AddTransient<IEntityService<RootCause>, RootCauseService>();
        builder.Services.AddTransient<IEntityService<TemplateType>, TemplateTypeService>();
        builder.Services.AddTransient<IEntityService<EmailTemplate>, EmailTemplateService>();
        builder.Services.AddTransient<IEntityService<AffectedParty>, AffectedPartyService>();
        builder.Services.AddTransient<IEntityService<BusinessType>, BusinessTypeService>();
        builder.Services.AddTransient<IEntityService<ProductGroup>, ProductGroupService>();
        builder.Services.AddTransient<IEntityService<ResponsiblePerson>, ResponsiblePersonService>();
        builder.Services.AddTransient<IEntityService<Status>, StatusService>();
        builder.Services.AddTransient<IEntityService<QuestionType>, QuestionTypeService>();
        builder.Services.AddTransient<IEntityService<NonConformanceType>, NonConformanceTypeService>();

        // Exact-name scaffold services
        builder.Services.AddScoped<AccountsService>();
        builder.Services.AddScoped<RiskPriorityService>();
        builder.Services.AddScoped<TitleAlignmentService>();
        builder.Services.AddScoped<UserRoleService>();

        builder.Services.AddSingleton<IEventPublisher, EventPublisher>();

        return builder;
    }

    public static WebApplicationBuilder RegisterServices(this WebApplicationBuilder builder)
    {
        Guard.Against.Null(builder, nameof(builder));

        builder.Services.AddSingleton<IEmailService, EmailService>();
        builder.Services.AddScoped<ITokenService, TokenService>();
        builder.Services.AddScoped<IUserAuthorizationService, UserAuthorizationService>();
        //builder.Services.AddScoped<ISettingService, SettingService>();

        return builder;
    }

    public static WebApplicationBuilder RegisterSecurityHandlers(this WebApplicationBuilder builder)
    {
        Guard.Against.Null(builder, nameof(builder));
        // Register security handlers
        builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("Permission", policy =>
                policy.Requirements.Add(new PermissionRequirement("")));
        });
        builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        return builder;
    }
}
