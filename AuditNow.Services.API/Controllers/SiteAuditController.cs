using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;
using AuditNow.Core.Models.ViewModels.SiteAudits;
using AuditNow.Data;
using AuditNow.Services.API.Helpers;
using AuditNow.Services.SiteAudits;
using AuditNow.Services.Sites;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using System.Globalization;

namespace AuditNow.Services.API.Controllers;

[Route("api/siteaudit")]
[ApiController]
public class SiteAuditController : ControllerBase
{
    private readonly SiteAuditService mSiteAuditService;
    private readonly ISiteAuditSectionDataService mSectionDataService;
    private readonly ISiteAuditSubSectionDataService mSubSectionDataService;
    private readonly ISiteAuditParagraphDataService mParagraphDataService;
    private readonly ISiteAuditClauseDataService mClauseDataService;
    private readonly ISiteAuditQuestionDataService mQuestionDataService;
    private readonly AuditNowDbContext mDbContext;
    private readonly ILogger<SiteAuditController> mLogger;
    private readonly DashboardFilterDefaultsOptions mDashboardFilterDefaults;
    private readonly IValidator<CreateSiteAuditDraftRequest> mCreateSiteAuditDraftRequestValidator;
    private readonly IValidator<CreateSiteAuditRequest> mCreateSiteAuditRequestValidator;
    private readonly IValidator<UpdateSiteAuditRequest> mUpdateSiteAuditRequestValidator;
    private readonly IValidator<UpsertSiteAuditHierarchyNodeRequest> mUpsertSiteAuditHierarchyNodeRequestValidator;
    private readonly ISiteAuditWorkflowStateService mSiteAuditWorkflowStateService;

    public SiteAuditController(
        SiteAuditService siteAuditService,
        ISiteAuditSectionDataService sectionDataService,
        ISiteAuditSubSectionDataService subSectionDataService,
        ISiteAuditParagraphDataService paragraphDataService,
        ISiteAuditClauseDataService clauseDataService,
        ISiteAuditQuestionDataService questionDataService,
        AuditNowDbContext dbContext,
        ILogger<SiteAuditController> logger,
        IOptions<DashboardFilterDefaultsOptions> dashboardFilterDefaults,
        IValidator<CreateSiteAuditDraftRequest> createSiteAuditDraftRequestValidator,
        IValidator<CreateSiteAuditRequest> createSiteAuditRequestValidator,
        IValidator<UpdateSiteAuditRequest> updateSiteAuditRequestValidator,
        IValidator<UpsertSiteAuditHierarchyNodeRequest> upsertSiteAuditHierarchyNodeRequestValidator,
        ISiteAuditWorkflowStateService siteAuditWorkflowStateService
        )
    {
        mSiteAuditService = siteAuditService;
        mSectionDataService = sectionDataService;
        mSubSectionDataService = subSectionDataService;
        mParagraphDataService = paragraphDataService;
        mClauseDataService = clauseDataService;
        mQuestionDataService = questionDataService;
        mDbContext = dbContext;
        mLogger = logger;
        mDashboardFilterDefaults = dashboardFilterDefaults.Value;
        mCreateSiteAuditDraftRequestValidator = createSiteAuditDraftRequestValidator;
        mCreateSiteAuditRequestValidator = createSiteAuditRequestValidator;
        mUpdateSiteAuditRequestValidator = updateSiteAuditRequestValidator;
        mUpsertSiteAuditHierarchyNodeRequestValidator = upsertSiteAuditHierarchyNodeRequestValidator;
        mSiteAuditWorkflowStateService = siteAuditWorkflowStateService;
    }

    [HttpGet("GetWorkflowStateAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetWorkflowStateAsync([FromQuery] int siteAuditId, [FromQuery] string? selectedParentNodeType = null, [FromQuery] string? currentStepKey = null, [FromQuery] string workflowSystemName = "SiteAudit.Default")
    {
        if (siteAuditId < 0)
        {
            return this.ToActionResult(this.FailureResult<SiteAuditWorkflowStateResponse>(
                "Invalid site audit identifier.",
                ErrorCodes.ValidationError,
                "siteAuditId must be zero or greater."));
        }

        try
        {
            var tState = await mSiteAuditWorkflowStateService
                .GetWorkflowStateAsync(siteAuditId, selectedParentNodeType, currentStepKey, workflowSystemName)
                .ConfigureAwait(false);

            return this.ToActionResult(this.SuccessResult(tState));
        }
        catch (InvalidOperationException ex)
        {
            mLogger.LogWarning(ex,
                "Workflow state request failed. SiteAuditID={SiteAuditID}, CurrentStepKey={CurrentStepKey}, WorkflowSystemName={WorkflowSystemName}",
                siteAuditId,
                currentStepKey,
                workflowSystemName);

            return this.ToActionResult(this.FailureResult<SiteAuditWorkflowStateResponse>(
                "Workflow definition is not available.",
                ErrorCodes.NotFound,
                ex.Message));
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex,
                "Workflow state request failed unexpectedly. SiteAuditID={SiteAuditID}, CurrentStepKey={CurrentStepKey}, WorkflowSystemName={WorkflowSystemName}",
                siteAuditId,
                currentStepKey,
                workflowSystemName);

            return this.ToActionResult(this.FailureResult<SiteAuditWorkflowStateResponse>(
                "An unexpected error occurred while loading workflow state.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [HttpPost("SaveDraftSiteAuditAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SaveDraftSiteAuditAsync([FromBody] CreateSiteAuditDraftRequest request)
    {
        if (request is null)
        {
            var tNullResult = Result<SiteAuditResponse>.Failure(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Draft request payload was null.",
                httpStatus: StatusCodes.Status400BadRequest,
                traceId: HttpContext.TraceIdentifier);

            return BadRequest(tNullResult);
        }

        var tValidationResult = await mCreateSiteAuditDraftRequestValidator.ValidateAsync(request).ConfigureAwait(false);

        if (!tValidationResult.IsValid)
        {
            var tValidationErrors = tValidationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());

            var tErrorMessage = string.Join("; ", tValidationResult.Errors.Select(e => e.ErrorMessage));

            var tValidationFailure = Result<SiteAuditResponse>.Failure(
                "Validation failed.",
                ErrorCodes.ValidationError,
                tErrorMessage,
                tValidationErrors,
                StatusCodes.Status400BadRequest,
                HttpContext.TraceIdentifier);

            return BadRequest(tValidationFailure);
        }

        var tNow = DateTime.Now;
        var tEffectiveDateDue = request.DateDue ?? request.OriginalDateDue ?? tNow.Date;
        var tEffectiveOriginalDateDue = request.OriginalDateDue ?? request.DateDue ?? tNow.Date;

        if (request.SiteAuditID.GetValueOrDefault() > 0)
        {
            var tExisting = await mSiteAuditService.GetByIdAsync(request.SiteAuditID.Value).ConfigureAwait(false);
            if (tExisting is null)
            {
                return this.ToActionResult(this.FailureResult<SiteAuditResponse>(
                    "Site audit not found.",
                    ErrorCodes.NotFound,
                    $"No SiteAudit record found with ID {request.SiteAuditID.Value}."));
            }

            tExisting.AccountID = request.AccountID;
            tExisting.SiteID = request.SiteID;
            tExisting.AuditID = request.AuditID;
            tExisting.AssignedUserID = request.AssignedUserID;
            tExisting.GeoLocationID = request.GeoLocationID;

            tExisting.AuditScore = request.AuditScore;
            tExisting.AuditPercentage = request.AuditPercentage;
            tExisting.AuditPassmark = request.AuditPassmark;
            tExisting.AuditRefNo = request.AuditRefNo;

            tExisting.DateDue = tEffectiveDateDue;
            tExisting.OriginalDateDue = tEffectiveOriginalDateDue;
            tExisting.AuditStartDate = request.AuditStartDate;
            tExisting.AuditEndDate = request.AuditEndDate;
            tExisting.DateComplete = request.DateComplete;

            tExisting.IsComplete = request.IsComplete ?? tExisting.IsComplete;
            tExisting.IsScheduled = request.IsScheduled;
            tExisting.AuditApproved = request.AuditApproved ?? tExisting.AuditApproved;
            tExisting.ApprovedBy = request.ApprovedBy;
            tExisting.ApprovedDate = request.ApprovedDate;
            tExisting.IsAuditReportSent = request.IsAuditReportSent;
            tExisting.Published = request.Published;
            tExisting.PublishBy = request.PublishBy;
            tExisting.PublishDate = request.PublishDate;
            tExisting.PublishURL = request.PublishURL;
            tExisting.SpecialInstructions = request.SpecialInstructions;
            tExisting.AuditComments = request.AuditComments;
            tExisting.ActionsNotRequired = request.ActionsNotRequired ?? tExisting.ActionsNotRequired;
            tExisting.CommentsNotRequired = request.CommentsNotRequired ?? tExisting.CommentsNotRequired;
            tExisting.LaboratoryID = request.LaboratoryID;
            tExisting.IncidentsLogged = request.IncidentsLogged ?? tExisting.IncidentsLogged;
            tExisting.IsExpired = request.IsExpired ?? tExisting.IsExpired;
            tExisting.Active = request.Active ?? tExisting.Active;
            tExisting.LastUpdated = tNow;
            tExisting.UpdatedBy = GetCurrentUsername();

            var tUpdateResult = await mSiteAuditService.UpdateAsync(tExisting.SiteAuditID, tExisting).ConfigureAwait(false);
            if (!tUpdateResult.IsSuccess)
            {
                return this.ToActionResult(this.FailureResult<SiteAuditResponse>(
                    tUpdateResult.Message ?? "Failed to save site audit draft.",
                    tUpdateResult.ErrorCode,
                    tUpdateResult.ErrorMessage,
                    tUpdateResult.ValidationErrors));
            }

            var tUpdatedResponse = BuildSiteAuditResponse(tExisting, tExisting.SiteAuditID);
            return this.ToActionResult(this.SuccessResult(tUpdatedResponse, "Site audit draft saved successfully."));
        }

        var tEntity = new SiteAudit
        {
            AccountID = request.AccountID,
            SiteID = request.SiteID,
            AuditID = request.AuditID,
            AssignedUserID = request.AssignedUserID,
            GeoLocationID = request.GeoLocationID,
            AuditScore = request.AuditScore,
            AuditPercentage = request.AuditPercentage,
            AuditPassmark = request.AuditPassmark,
            AuditRefNo = request.AuditRefNo,
            DateDue = tEffectiveDateDue,
            OriginalDateDue = tEffectiveOriginalDateDue,
            AuditStartDate = request.AuditStartDate,
            AuditEndDate = request.AuditEndDate,
            IsComplete = request.IsComplete ?? false,
            DateComplete = request.DateComplete,
            IsScheduled = request.IsScheduled,
            AuditApproved = request.AuditApproved ?? false,
            ApprovedBy = request.ApprovedBy,
            ApprovedDate = request.ApprovedDate,
            IsAuditReportSent = request.IsAuditReportSent,
            Published = request.Published,
            PublishBy = request.PublishBy,
            PublishDate = request.PublishDate,
            PublishURL = request.PublishURL,
            SpecialInstructions = request.SpecialInstructions,
            AuditComments = request.AuditComments,
            ActionsNotRequired = request.ActionsNotRequired ?? false,
            CommentsNotRequired = request.CommentsNotRequired ?? false,
            LaboratoryID = request.LaboratoryID,
            IncidentsLogged = request.IncidentsLogged ?? false,
            LastUpdated = tNow,
            UpdatedBy = GetCurrentUsername(),
            IsExpired = request.IsExpired ?? false,
            Active = request.Active ?? true
        };

        var tCreateResult = await mSiteAuditService.InsertAsync(tEntity).ConfigureAwait(false);
        if (!tCreateResult.IsSuccess || tCreateResult.Value <= 0)
        {
            return this.ToActionResult(this.FailureResult<SiteAuditResponse>(
                tCreateResult.Message ?? "Failed to save site audit draft.",
                tCreateResult.ErrorCode,
                tCreateResult.ErrorMessage,
                tCreateResult.ValidationErrors));
        }

        var tResponse = BuildSiteAuditResponse(tEntity, tCreateResult.Value);
        return this.ToActionResult(this.SuccessResult(tResponse, "Site audit draft saved successfully."));
    }

    [HttpPost("CreateSiteAuditAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateSiteAuditAsync([FromBody] CreateSiteAuditRequest request)
    {
        if (request is null)
        {
            var tNullResult = Result<SiteAuditResponse>.Failure(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Create request payload was null.",
                httpStatus: StatusCodes.Status400BadRequest,
                traceId: HttpContext.TraceIdentifier);

            return BadRequest(tNullResult);
        }

        var tValidationResult = await mCreateSiteAuditRequestValidator.ValidateAsync(request).ConfigureAwait(false);

        if (!tValidationResult.IsValid)
        {
            var tValidationErrors = tValidationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());

            var tErrorMessage = string.Join("; ", tValidationResult.Errors.Select(e => e.ErrorMessage));

            var tValidationFailure = Result<SiteAuditResponse>.Failure(
                "Validation failed.",
                ErrorCodes.ValidationError,
                tErrorMessage,
                tValidationErrors,
                StatusCodes.Status400BadRequest,
                HttpContext.TraceIdentifier);

            return BadRequest(tValidationFailure);
        }

        var tEntity = new SiteAudit
        {
            AccountID = request.AccountID,
            SiteID = request.SiteID,
            AuditID = request.AuditID,
            AuditScore = request.AuditScore,
            AuditPercentage = request.AuditPercentage,
            AuditPassmark = request.AuditPassmark,
            AuditRefNo = request.AuditRefNo,
            AssignedUserID = request.AssignedUserID,
            GeoLocationID = request.GeoLocationID,
            OriginalDateDue = request.OriginalDateDue,
            DateDue = request.DateDue,
            AuditStartDate = request.AuditStartDate,
            AuditEndDate = request.AuditEndDate,
            IsComplete = request.IsComplete,
            DateComplete = request.DateComplete,
            AuditApproved = request.AuditApproved,
            ApprovedBy = request.ApprovedBy,
            ApprovedDate = request.ApprovedDate,
            IsAuditReportSent = request.IsAuditReportSent,
            Published = request.Published,
            PublishBy = request.PublishBy,
            PublishDate = request.PublishDate,
            PublishURL = request.PublishURL,
            ActionsNotRequired = request.ActionsNotRequired,
            CommentsNotRequired = request.CommentsNotRequired,
            LaboratoryID = request.LaboratoryID,
            IncidentsLogged = request.IncidentsLogged,
            LastUpdated = DateTime.Now,
            UpdatedBy = GetCurrentUsername(),
            IsExpired = request.IsExpired,
            Active = request.Active,
            IsScheduled = request.IsScheduled,
            SpecialInstructions = request.SpecialInstructions,
            AuditComments = request.AuditComments
        };

        var tCreateResult = await mSiteAuditService.InsertAsync(tEntity).ConfigureAwait(false);
        if (!tCreateResult.IsSuccess || tCreateResult.Value <= 0)
        {
            var tFailure = Result<SiteAuditResponse>.Failure(
                tCreateResult.Message ?? "Failed to create site audit.",
                tCreateResult.ErrorCode,
                tCreateResult.ErrorMessage,
                tCreateResult.ValidationErrors,
                tCreateResult.HttpStatus,
                HttpContext.TraceIdentifier);

            return this.ToActionResult(tFailure);
        }

        var tResponse = new SiteAuditResponse
        {
            SiteAuditID = tCreateResult.Value,
            AccountID = tEntity.AccountID,
            SiteID = tEntity.SiteID,
            AuditID = tEntity.AuditID,
            AuditScore = tEntity.AuditScore,
            AuditPercentage = tEntity.AuditPercentage,
            AuditPassmark = tEntity.AuditPassmark,
            AuditRefNo = tEntity.AuditRefNo,
            AssignedUserID = tEntity.AssignedUserID,
            GeoLocationID = tEntity.GeoLocationID,
            OriginalDateDue = tEntity.OriginalDateDue,
            DateDue = tEntity.DateDue,
            AuditStartDate = tEntity.AuditStartDate,
            AuditEndDate = tEntity.AuditEndDate,
            IsComplete = tEntity.IsComplete,
            DateComplete = tEntity.DateComplete,
            IsScheduled = tEntity.IsScheduled,
            AuditApproved = tEntity.AuditApproved,
            ApprovedBy = tEntity.ApprovedBy,
            ApprovedDate = tEntity.ApprovedDate,
            IsAuditReportSent = tEntity.IsAuditReportSent,
            Published = tEntity.Published,
            PublishBy = tEntity.PublishBy,
            PublishDate = tEntity.PublishDate,
            PublishURL = tEntity.PublishURL,
            SpecialInstructions = tEntity.SpecialInstructions,
            AuditComments = tEntity.AuditComments,
            ActionsNotRequired = tEntity.ActionsNotRequired,
            CommentsNotRequired = tEntity.CommentsNotRequired,
            LaboratoryID = tEntity.LaboratoryID,
            IncidentsLogged = tEntity.IncidentsLogged,
            LastUpdated = tEntity.LastUpdated,
            UpdatedBy = GetCurrentUsername(),
            IsExpired = tEntity.IsExpired,
            Active = tEntity.Active
        };

        var tSuccess = this.SuccessResult(tResponse, "Site audit created successfully.");
        return this.ToActionResult(tSuccess);
    }

    [HttpGet("GetHierarchyRootByAuditAsync/{auditId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetHierarchyRootByAuditAsync(int auditId)
    {
        var tNodes = await mSectionDataService.GetByAuditIdAsync(auditId).ConfigureAwait(false);
        var tResponse = new SiteAuditHierarchyViewResponse
        {
            AuditID = auditId,
            Nodes = tNodes.ToList()
        };

        return this.ToActionResult(this.SuccessResult(tResponse));
    }

    [HttpGet("GetHierarchyRootBySiteAuditAsync/{siteAuditId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetHierarchyRootBySiteAuditAsync(int siteAuditId)
    {
        var tNodes = await mSectionDataService.GetBySiteAuditIdAsync(siteAuditId).ConfigureAwait(false);

        var tResponse = new SiteAuditHierarchyViewResponse
        {
            AuditID = 0,
            Nodes = tNodes.ToList()
        };

        return this.ToActionResult(this.SuccessResult(tResponse));
    }

    [HttpGet("GetHierarchyRootDualReadAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetHierarchyRootDualReadAsync([FromQuery] int auditId, [FromQuery] int? siteAuditId, [FromQuery] bool preferSiteAuditScope = false, [FromQuery] bool fallbackToAuditScope = true)
    {
        IList<SiteAuditHierarchyNodeResponse> tNodes;
        string? tDebugWarning = null;
        var tSiteAuditId = siteAuditId.GetValueOrDefault();

        if (preferSiteAuditScope && tSiteAuditId > 0)
        {
            var tSiteAuditNodes = await mSectionDataService.GetBySiteAuditIdAsync(tSiteAuditId).ConfigureAwait(false);
            if (tSiteAuditNodes.Count == 0)
            {
                tDebugWarning = $"SiteAudit-scoped hierarchy returned zero rows for SiteAuditID={tSiteAuditId}."
                    + (fallbackToAuditScope ? " Fallback to audit scope was applied." : " Fallback to audit scope is disabled.");

                mLogger.LogWarning(
                    "SiteAudit-scoped hierarchy returned zero rows. AuditID={AuditID}, SiteAuditID={SiteAuditID}, PreferSiteAuditScope={PreferSiteAuditScope}, FallbackToAuditScope={FallbackToAuditScope}",
                    auditId,
                    tSiteAuditId,
                    preferSiteAuditScope,
                    fallbackToAuditScope);

                tNodes = fallbackToAuditScope
                    ? await mSectionDataService.GetByAuditIdAsync(auditId).ConfigureAwait(false)
                    : tSiteAuditNodes;
            }
            else
            {
                tNodes = tSiteAuditNodes;
            }
        }
        else
        {
            tNodes = await mSectionDataService
                .GetByAuditIdOrSiteAuditIdAsync(auditId, siteAuditId, preferSiteAuditScope, fallbackToAuditScope)
                .ConfigureAwait(false);
        }

        var tResponse = new SiteAuditHierarchyViewResponse
        {
            AuditID = auditId,
            Nodes = tNodes.ToList(),
            DebugWarning = tDebugWarning
        };

        return this.ToActionResult(this.SuccessResult(tResponse));
    }

    private static string BuildHierarchicalNumber(string? parentNumber, int ordinal)
    {
        var tOrdinal = Math.Max(ordinal, 1);
        var tSegment = tOrdinal.ToString(CultureInfo.InvariantCulture);

        if (string.IsNullOrWhiteSpace(parentNumber))
            return tSegment;

        return parentNumber.Trim().TrimEnd('.') + "." + tSegment;
    }

    private sealed record WorkflowLevelBehavior(
        string AfterCreateSelectionMode,
        bool AllowManualNumberOverride,
        bool AllowBatchCreate,
        int DefaultBatchCreateCount);

    // ── Workflow Level Definition Admin ──────────────────────────────────────

    [HttpGet("GetWorkflowLevelDefinitionsAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWorkflowLevelDefinitionsAsync([FromQuery] string workflowSystemName = "SiteAudit.Default")
    {
        var tData = await (
            from def in mDbContext.SiteAuditWorkflowDefinition.AsNoTracking()
            where def.SystemName == workflowSystemName
            join lvl in mDbContext.SiteAuditWorkflowLevelDefinition.AsNoTracking()
                on def.WorkflowDefinitionID equals lvl.WorkflowDefinitionID
            orderby lvl.LevelOrder
            select lvl
        ).ToListAsync().ConfigureAwait(false);

        return Ok(tData);
    }

    [HttpPost("UpdateWorkflowLevelDefinitionAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateWorkflowLevelDefinitionAsync([FromBody] UpdateWorkflowLevelDefinitionRequest request)
    {
        if (request is null || request.WorkflowLevelDefinitionID <= 0)
            return BadRequest("Invalid request.");

        var tRow = await mDbContext.SiteAuditWorkflowLevelDefinition
            .FirstOrDefaultAsync(x => x.WorkflowLevelDefinitionID == request.WorkflowLevelDefinitionID)
            .ConfigureAwait(false);

        if (tRow is null)
            return NotFound($"WorkflowLevelDefinitionID {request.WorkflowLevelDefinitionID} not found.");

        tRow.AfterCreateSelectionMode = request.AfterCreateSelectionMode ?? tRow.AfterCreateSelectionMode;
        tRow.AllowBatchCreate = request.AllowBatchCreate;
        tRow.DefaultBatchCreateCount = Math.Max(1, request.DefaultBatchCreateCount);
        tRow.AllowManualNumberOverride = request.AllowManualNumberOverride;
        tRow.AutoRenumberOnInsert = request.AutoRenumberOnInsert;
        tRow.IsEnabled = request.IsEnabled;

        await mDbContext.SaveChangesAsync().ConfigureAwait(false);
        return Ok(tRow);
    }


    private sealed record WorkflowLevelNumberingBehavior(
        string? NumberPattern,
        string Separator,
        int? PadWidth,
        bool AllowOverride,
        bool IsEnabled);

    public sealed record UpdateWorkflowLevelDefinitionRequest(
        int WorkflowLevelDefinitionID,
        string? AfterCreateSelectionMode,
        bool AllowBatchCreate,
        int DefaultBatchCreateCount,
        bool AllowManualNumberOverride,
        bool AutoRenumberOnInsert,
        bool IsEnabled);

    private async Task<WorkflowLevelBehavior> GetWorkflowLevelBehaviorAsync(string nodeType)
    {
        var tBehavior = await (from def in mDbContext.SiteAuditWorkflowDefinition.AsNoTracking()
                               join lvl in mDbContext.SiteAuditWorkflowLevelDefinition.AsNoTracking()
                                   on def.WorkflowDefinitionID equals lvl.WorkflowDefinitionID
                               where def.SystemName == "SiteAudit.Default"
                                     && def.IsActive
                                     && lvl.IsEnabled
                                     && lvl.NodeType == nodeType
                               orderby def.VersionNo descending
                               select new WorkflowLevelBehavior(
                                   lvl.AfterCreateSelectionMode,
                                   lvl.AllowManualNumberOverride,
                                   lvl.AllowBatchCreate,
                                   lvl.DefaultBatchCreateCount))
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);

        return tBehavior ?? new WorkflowLevelBehavior("SelectCreatedNode", true, false, 1);
    }

    private async Task<WorkflowLevelNumberingBehavior?> GetWorkflowLevelNumberingBehaviorAsync(string nodeType)
    {
        return await (from def in mDbContext.SiteAuditWorkflowDefinition.AsNoTracking()
                      join rule in mDbContext.SiteAuditWorkflowLevelNumberingRule.AsNoTracking()
                          on def.WorkflowDefinitionID equals rule.WorkflowDefinitionID
                      where def.SystemName == "SiteAudit.Default"
                            && def.IsActive
                            && rule.NodeType == nodeType
                            && rule.IsEnabled
                      orderby def.VersionNo descending
                      select new WorkflowLevelNumberingBehavior(
                          rule.NumberPattern,
                          rule.Separator,
                          rule.PadWidth,
                          rule.AllowOverride,
                          rule.IsEnabled))
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);
    }

    private async Task<(string Number, string RuleApplied)> ResolveNodeNumberAsync(
        string nodeType,
        string? requestedNumber,
        string? parentNumber,
        int ordinal,
        bool allowManualOverride)
    {
        if (!string.IsNullOrWhiteSpace(requestedNumber) && allowManualOverride)
            return (requestedNumber.Trim(), "ManualOverride");

        var tRule = await GetWorkflowLevelNumberingBehaviorAsync(nodeType).ConfigureAwait(false);
        if (tRule is null || !tRule.IsEnabled)
            return (BuildHierarchicalNumber(parentNumber, ordinal), "DefaultHierarchical");

        var tSegment = tRule.PadWidth.HasValue && tRule.PadWidth.Value > 0
            ? Math.Max(ordinal, 1).ToString("D" + tRule.PadWidth.Value, CultureInfo.InvariantCulture)
            : Math.Max(ordinal, 1).ToString(CultureInfo.InvariantCulture);

        var tParent = string.IsNullOrWhiteSpace(parentNumber) ? string.Empty : parentNumber.Trim();
        var tSeparator = string.IsNullOrWhiteSpace(tRule.Separator) ? "." : tRule.Separator;
        var tPattern = string.IsNullOrWhiteSpace(tRule.NumberPattern)
            ? (string.IsNullOrWhiteSpace(tParent) ? "{n}" : "{parent}{sep}{n}")
            : tRule.NumberPattern;

        var tNumber = tPattern
            .Replace("{parent}", tParent, StringComparison.OrdinalIgnoreCase)
            .Replace("{sep}", tSeparator, StringComparison.OrdinalIgnoreCase)
            .Replace("{n}", tSegment, StringComparison.OrdinalIgnoreCase)
            .Trim();

        if (string.IsNullOrWhiteSpace(tParent))
        {
            while (tNumber.StartsWith(tSeparator, StringComparison.Ordinal))
                tNumber = tNumber[tSeparator.Length..].TrimStart();
        }

        if (string.IsNullOrWhiteSpace(tNumber))
            tNumber = BuildHierarchicalNumber(parentNumber, ordinal);

        return (tNumber, "Rule:" + nodeType);
    }

    private static string NormalizeSelectionDirective(string? mode)
    {
        var tMode = string.IsNullOrWhiteSpace(mode) ? "SelectCreatedNode" : mode.Trim();
        return tMode.Equals("StayOnParent", StringComparison.OrdinalIgnoreCase)
            ? "StayOnParent"
            : "SelectCreatedNode";
    }

    private static string ResolveWorkflowNodeTypeName(string normalizedNodeType)
    {
        return normalizedNodeType switch
        {
            "section" => "Section",
            "subsection" => "SubSection",
            "paragraph" => "Paragraph",
            "clause" => "Clause",
            "question" => "Question",
            _ => normalizedNodeType
        };
    }

    private async Task<int> ResolveBatchCreateCountAsync(string nodeType, int? requestedBatchCreateCount)
    {
        var tBehavior = await GetWorkflowLevelBehaviorAsync(nodeType).ConfigureAwait(false);
        if (!tBehavior.AllowBatchCreate)
            return 1;

        var tCount = requestedBatchCreateCount.GetValueOrDefault() > 0
            ? requestedBatchCreateCount.Value
            : tBehavior.DefaultBatchCreateCount;

        return Math.Clamp(tCount, 1, 100);
    }

    private static UpsertSiteAuditHierarchyNodeRequest CloneForBatchCreate(
        UpsertSiteAuditHierarchyNodeRequest request,
        int? displayOrder,
        int batchCreateCount)
    {
        return new UpsertSiteAuditHierarchyNodeRequest
        {
            NodeType = request.NodeType,
            Id = 0,
            ParentId = request.ParentId,
            SiteAuditId = request.SiteAuditId,
            AuditId = request.AuditId,
            Number = request.Number,
            Title = request.Title,
            Score = request.Score,
            DisplayOrder = displayOrder,
            BatchCreateCount = batchCreateCount,
            Section = request.Section,
            SubSection = request.SubSection,
            Paragraph = request.Paragraph,
            Clause = request.Clause,
            Question = request.Question
        };
    }

    [HttpGet("GetHierarchyChildrenAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetHierarchyChildrenAsync([FromQuery] string nodeType, [FromQuery] int parentId)
    {
        IList<SiteAuditHierarchyNodeResponse> tNodes;

        var tNodeType = (nodeType ?? string.Empty).Trim().ToLowerInvariant();

        switch (tNodeType)
        {
            case "section":
                tNodes = await mSubSectionDataService.GetBySectionIdAsync(parentId).ConfigureAwait(false);
                break;
            case "subsection":
                tNodes = await mParagraphDataService.GetBySubSectionIdAsync(parentId).ConfigureAwait(false);
                break;
            case "paragraph":
                tNodes = await mClauseDataService.GetByParagraphIdAsync(parentId).ConfigureAwait(false);
                break;
            case "clause":
                tNodes = await mQuestionDataService.GetByClauseIdAsync(parentId).ConfigureAwait(false);
                break;
            default:
                tNodes = new List<SiteAuditHierarchyNodeResponse>();
                break;
        }

        return this.ToActionResult(this.SuccessResult(tNodes));
    }

    [HttpGet("GetSiteAuditByIdAsync/{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSiteAuditByIdAsync(int id)
    {
        var tEntity = await mSiteAuditService.GetByIdAsync(id).ConfigureAwait(false);
        if (tEntity is null)
            return this.ToActionResult(this.FailureResult<SiteAudit>(
                "Site audit not found.",
                ErrorCodes.NotFound,
                $"No SiteAudit record found with ID {id}."));

        return this.ToActionResult(this.SuccessResult(tEntity));
    }

    [HttpPut("UpdateSiteAuditAsync/{id:int}")]
    [HttpPost("UpdateSiteAuditAsync/{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateSiteAuditAsync(int id, [FromBody] UpdateSiteAuditRequest request)
    {
        if (request is null)
        {
            var tNullResult = Result<int>.Failure(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Update request payload was null.",
                httpStatus: StatusCodes.Status400BadRequest,
                traceId: HttpContext.TraceIdentifier);

            return BadRequest(tNullResult);
        }

        if (request.SiteAuditID > 0 && id != request.SiteAuditID)
        {
            var tMismatchResult = Result<int>.Failure(
                "ID in URL does not match ID in request body.",
                ErrorCodes.IDMismatch,
                $"URL id '{id}' does not match payload id '{request.SiteAuditID}'.",
                httpStatus: StatusCodes.Status400BadRequest,
                traceId: HttpContext.TraceIdentifier);

            return BadRequest(tMismatchResult);
        }

        if (request.SiteAuditID <= 0)
            request.SiteAuditID = id;

        var tValidationResult = await mUpdateSiteAuditRequestValidator.ValidateAsync(request).ConfigureAwait(false);

        if (!tValidationResult.IsValid)
        {
            var tValidationErrors = tValidationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            var tErrorMessage = string.Join("; ", tValidationResult.Errors.Select(e => e.ErrorMessage));

            var tValidationFailure = Result<int>.Failure(
                "Validation failed.",
                ErrorCodes.ValidationError,
                tErrorMessage,
                tValidationErrors,
                StatusCodes.Status400BadRequest,
                HttpContext.TraceIdentifier);

            return BadRequest(tValidationFailure);
        }

        var tEntity = new SiteAudit
        {
            SiteAuditID = id,
            AccountID = request.AccountID,
            SiteID = request.SiteID,
            AuditID = request.AuditID,
            AuditScore = request.AuditScore,
            AuditPercentage = request.AuditPercentage,
            AuditPassmark = request.AuditPassmark,
            AuditRefNo = request.AuditRefNo,
            AssignedUserID = request.AssignedUserID,
            GeoLocationID = request.GeoLocationID,
            OriginalDateDue = request.OriginalDateDue,
            DateDue = request.DateDue,
            AuditStartDate = request.AuditStartDate,
            AuditEndDate = request.AuditEndDate,
            IsComplete = request.IsComplete,
            DateComplete = request.DateComplete,
            IsScheduled = request.IsScheduled,
            AuditApproved = request.AuditApproved,
            ApprovedBy = request.ApprovedBy,
            ApprovedDate = request.ApprovedDate,
            IsAuditReportSent = request.IsAuditReportSent,
            Published = request.Published,
            PublishBy = request.PublishBy,
            PublishDate = request.PublishDate,
            PublishURL = request.PublishURL,
            SpecialInstructions = request.SpecialInstructions,
            AuditComments = request.AuditComments,
            ActionsNotRequired = request.ActionsNotRequired,
            CommentsNotRequired = request.CommentsNotRequired,
            LaboratoryID = request.LaboratoryID,
            IncidentsLogged = request.IncidentsLogged,
            LastUpdated = request.LastUpdated == default ? DateTime.UtcNow : request.LastUpdated,
            UpdatedBy = GetCurrentUsername(),
            IsExpired = request.IsExpired,
            Active = request.Active
        };

        var tResult = await mSiteAuditService.UpdateAsync(id, tEntity).ConfigureAwait(false);
        return this.ToActionResult(tResult);
    }

    [HttpDelete("DeleteSiteAuditAsync/{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSiteAuditAsync(int id)
    {
        var tEntity = await mSiteAuditService.GetByIdAsync(id).ConfigureAwait(false);
        if (tEntity is null)
            return this.ToActionResult(this.FailureResult<int>(
                "Site audit not found.",
                ErrorCodes.NotFound,
                $"No SiteAudit record found with ID {id}."));

        var tResult = await mSiteAuditService.DeleteAsync(tEntity).ConfigureAwait(false);
        return this.ToActionResult(tResult);
    }

    [HttpPost("UpsertHierarchyNodeAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpsertHierarchyNodeAsync([FromBody] UpsertSiteAuditHierarchyNodeRequest request)
    {
        request ??= new UpsertSiteAuditHierarchyNodeRequest();

        var tValidationResult = await mUpsertSiteAuditHierarchyNodeRequestValidator
            .ValidateAsync(request)
            .ConfigureAwait(false);

        if (!tValidationResult.IsValid)
            return this.ToActionResult(this.ValidationFailureResult<SiteAuditHierarchyNodeResponse>(tValidationResult));

        var tNodeType = string.IsNullOrWhiteSpace(request.NodeType)
            ? "section"
            : request.NodeType.Trim().ToLowerInvariant();

        try
        {
            async Task<SiteAuditHierarchyNodeResponse> UpsertByNodeTypeAsync(UpsertSiteAuditHierarchyNodeRequest upsertRequest)
            {
                return tNodeType switch
                {
                    "section" => await UpsertSectionAsync(upsertRequest).ConfigureAwait(false),
                    "subsection" => await UpsertSubSectionAsync(upsertRequest).ConfigureAwait(false),
                    "paragraph" => await UpsertParagraphAsync(upsertRequest).ConfigureAwait(false),
                    "clause" => await UpsertClauseAsync(upsertRequest).ConfigureAwait(false),
                    "question" => await UpsertQuestionAsync(upsertRequest).ConfigureAwait(false),
                    _ => throw new InvalidOperationException($"Unsupported node type '{request.NodeType}'.")
                };
            }

            var tIsCreate = request.Id <= 0;
            var tBatchCreateCount = tIsCreate
                ? await ResolveBatchCreateCountAsync(ResolveWorkflowNodeTypeName(tNodeType), request.BatchCreateCount).ConfigureAwait(false)
                : 1;

            SiteAuditHierarchyNodeResponse tResponse;

            if (tBatchCreateCount <= 1)
            {
                tResponse = await UpsertByNodeTypeAsync(request).ConfigureAwait(false);
                tResponse = tResponse with { BatchCreatedCount = 1 };
            }
            else
            {
                await using var tTransaction = await mDbContext.Database.BeginTransactionAsync().ConfigureAwait(false);

                SiteAuditHierarchyNodeResponse? tLastCreated = null;
                for (var i = 0; i < tBatchCreateCount; i++)
                {
                    int? tDisplayOrder = request.DisplayOrder.HasValue
                        ? request.DisplayOrder.Value + i
                        : null;

                    var tCreateRequest = CloneForBatchCreate(request, tDisplayOrder, 1);
                    tLastCreated = await UpsertByNodeTypeAsync(tCreateRequest).ConfigureAwait(false);
                }

                await tTransaction.CommitAsync().ConfigureAwait(false);
                tResponse = (tLastCreated ?? throw new InvalidOperationException("Batch create did not return any created node."))
                    with { BatchCreatedCount = tBatchCreateCount };
            }

            await mDbContext.SaveChangesAsync().ConfigureAwait(false);
            return this.ToActionResult(this.SuccessResult(tResponse, "Hierarchy node saved."));
        }
        catch (InvalidOperationException ex) when (ex.Message.StartsWith("Unsupported node type", StringComparison.OrdinalIgnoreCase))
        {
            return this.ToActionResult(this.FailureResult<SiteAuditHierarchyNodeResponse>(
                "Invalid node type.",
                ErrorCodes.ValidationError,
                ex.Message));
        }
        catch (ValidationException ex)
        {
            mLogger.LogWarning(ex, "UpsertHierarchyNodeAsync validation failed for NodeType={NodeType}, Id={Id}", request.NodeType, request.Id);
            return this.ToActionResult(this.FailureResult<SiteAuditHierarchyNodeResponse>(
                "Hierarchy node validation failed.",
                ErrorCodes.ValidationError,
                ex.Message));
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "UpsertHierarchyNodeAsync failed for NodeType={NodeType}, Id={Id}", request.NodeType, request.Id);
            return this.ToActionResult(this.FailureResult<SiteAuditHierarchyNodeResponse>(
                "An unexpected error occurred while saving hierarchy node.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [HttpDelete("DeleteHierarchyNodeAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteHierarchyNodeAsync([FromQuery] string nodeType, [FromQuery] int id)
    {
        var tNodeType = (nodeType ?? string.Empty).Trim().ToLowerInvariant();

        try
        {
            switch (tNodeType)
            {
                case "section":
                    {
                        var tEntity = await mDbContext.Section.FirstOrDefaultAsync(x => x.SectionID == id).ConfigureAwait(false);
                        if (tEntity is null)
                            return this.ToActionResult(this.FailureResult<int>("Node not found.", ErrorCodes.NotFound, $"Section {id} not found."));
                        mDbContext.Section.Remove(tEntity);
                        break;
                    }
                case "subsection":
                    {
                        var tEntity = await mDbContext.SubSection.FirstOrDefaultAsync(x => x.SubSectionID == id).ConfigureAwait(false);
                        if (tEntity is null)
                            return this.ToActionResult(this.FailureResult<int>("Node not found.", ErrorCodes.NotFound, $"SubSection {id} not found."));
                        mDbContext.SubSection.Remove(tEntity);
                        break;
                    }
                case "paragraph":
                    {
                        var tEntity = await mDbContext.Paragraph.FirstOrDefaultAsync(x => x.ParagraphID == id).ConfigureAwait(false);
                        if (tEntity is null)
                            return this.ToActionResult(this.FailureResult<int>("Node not found.", ErrorCodes.NotFound, $"Paragraph {id} not found."));
                        mDbContext.Paragraph.Remove(tEntity);
                        break;
                    }
                case "clause":
                    {
                        var tEntity = await mDbContext.Clause.FirstOrDefaultAsync(x => x.ClauseID == id).ConfigureAwait(false);
                        if (tEntity is null)
                            return this.ToActionResult(this.FailureResult<int>("Node not found.", ErrorCodes.NotFound, $"Clause {id} not found."));
                        mDbContext.Clause.Remove(tEntity);
                        break;
                    }
                case "question":
                    {
                        var tEntity = await mDbContext.Question.FirstOrDefaultAsync(x => x.QuestionID == id).ConfigureAwait(false);
                        if (tEntity is null)
                            return this.ToActionResult(this.FailureResult<int>("Node not found.", ErrorCodes.NotFound, $"Question {id} not found."));
                        mDbContext.Question.Remove(tEntity);
                        break;
                    }
                default:
                    return this.ToActionResult(this.SuccessResult(id, "Hierarchy node deleted."));
            }

            await mDbContext.SaveChangesAsync().ConfigureAwait(false);
            return this.ToActionResult(this.SuccessResult(id, "Hierarchy node deleted."));
        }
        catch (DbUpdateException ex)
        {
            mLogger.LogWarning(ex, "DeleteHierarchyNodeAsync blocked by related data for NodeType={NodeType}, Id={Id}", nodeType, id);
            return this.ToActionResult(this.FailureResult<int>(
                "Unable to delete hierarchy node.",
                ErrorCodes.ValidationError,
                "Delete failed due to related child records. Delete children first."));
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "DeleteHierarchyNodeAsync failed for NodeType={NodeType}, Id={Id}", nodeType, id);
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while deleting hierarchy node.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    private async Task<SiteAuditHierarchyNodeResponse> UpsertSectionAsync(UpsertSiteAuditHierarchyNodeRequest request)
    {
        var tSectionFields = request.Section;
        var tSiteAuditId = request.SiteAuditId.GetValueOrDefault();

        if (request.Id > 0)
        {
            var tEntity = await mDbContext.Section.FirstOrDefaultAsync(x => x.SectionID == request.Id).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"Section {request.Id} not found.");

            tEntity.SectionNumber = string.IsNullOrWhiteSpace(request.Number) ? tEntity.SectionNumber : request.Number.Trim();
            tEntity.SectionTitle = string.IsNullOrWhiteSpace(request.Title) ? tEntity.SectionTitle : request.Title.Trim();
            if (request.Score.HasValue)
                tEntity.TotalSectionScore = request.Score.Value;
            if (request.DisplayOrder.HasValue)
                tEntity.OrderWithinAudit = request.DisplayOrder.Value;
            if (tSiteAuditId > 0)
                tEntity.SiteAuditID = tSiteAuditId;

            if (tSectionFields is not null)
            {
                if (!string.IsNullOrWhiteSpace(tSectionFields.Font))
                    tEntity.Font = tSectionFields.Font.Trim();
                if (tSectionFields.FontSize.HasValue)
                    tEntity.FontSize = tSectionFields.FontSize.Value;
                if (tSectionFields.FontBold.HasValue)
                    tEntity.FontBold = tSectionFields.FontBold.Value;
                if (tSectionFields.FontItalic.HasValue)
                    tEntity.FontItalic = tSectionFields.FontItalic.Value;
                if (tSectionFields.FontUnderline.HasValue)
                    tEntity.FontUnderline = tSectionFields.FontUnderline.Value;
                if (tSectionFields.FontColour.HasValue)
                    tEntity.FontColour = tSectionFields.FontColour.Value;
                if (!string.IsNullOrWhiteSpace(tSectionFields.TextAlignment))
                    tEntity.TextAlignment = tSectionFields.TextAlignment.Trim();
                if (tSectionFields.TotalNoQuestions.HasValue)
                    tEntity.TotalNoQuestions = tSectionFields.TotalNoQuestions.Value;
                if (tSectionFields.ExpectedDuration.HasValue)
                    tEntity.ExpectedDuration = tSectionFields.ExpectedDuration.Value;
                if (tSectionFields.Passmark.HasValue)
                    tEntity.Passmark = tSectionFields.Passmark.Value;
                if (tSectionFields.IsPassMarkPercent.HasValue)
                    tEntity.IsPassMarkPercent = tSectionFields.IsPassMarkPercent.Value;
                if (tSectionFields.IsPassCritical.HasValue)
                    tEntity.IsPassCritical = tSectionFields.IsPassCritical.Value;
                if (tSectionFields.IsOptional.HasValue)
                    tEntity.IsOptional = tSectionFields.IsOptional.Value;
                if (tSectionFields.IsExcludeFromScoring.HasValue)
                    tEntity.IsExcludeFromScoring = tSectionFields.IsExcludeFromScoring.Value;
                if (tSectionFields.OptionalCommentsMandatory.HasValue)
                    tEntity.OptionalCommentsMandatory = tSectionFields.OptionalCommentsMandatory.Value;
                if (tSectionFields.SectionWeight.HasValue)
                    tEntity.SectionWeight = tSectionFields.SectionWeight.Value;
                if (!string.IsNullOrWhiteSpace(tSectionFields.Author))
                    tEntity.Author = tSectionFields.Author.Trim();
                if (tSectionFields.Approved.HasValue)
                    tEntity.Approved = tSectionFields.Approved.Value;
                if (tSectionFields.ApprovedID.HasValue)
                    tEntity.ApprovedID = tSectionFields.ApprovedID.Value;
                if (tSectionFields.AuditImageID.HasValue)
                    tEntity.AuditImageID = tSectionFields.AuditImageID.Value;
                if (!string.IsNullOrWhiteSpace(tSectionFields.Plotting))
                    tEntity.Plotting = tSectionFields.Plotting.Trim();
                if (tSectionFields.DateApproved.HasValue)
                    tEntity.DateApproved = tSectionFields.DateApproved.Value;
                if (tSectionFields.Active.HasValue)
                    tEntity.Active = tSectionFields.Active.Value;
            }

            tEntity.LastUpdated = DateTime.UtcNow;
            tEntity.UpdatedBy = GetCurrentUsername();

            return BuildSectionNodeResponse(tEntity);
        }

        var tAuditId = request.AuditId ?? request.ParentId ?? 0;
        if (tAuditId <= 0 && tSiteAuditId > 0)
        {
            tAuditId = await mDbContext.SiteAudit
                .Where(sa => sa.SiteAuditID == tSiteAuditId)
                .Select(sa => (int?)sa.AuditID)
                .FirstOrDefaultAsync().ConfigureAwait(false) ?? 0;
        }

        if (tAuditId <= 0)
            throw new ValidationException("AuditID is required to create a Section.");

        var tAuditExists = await mDbContext.Audit.AnyAsync(x => x.AuditID == tAuditId).ConfigureAwait(false);
        if (!tAuditExists)
            throw new ValidationException($"Audit {tAuditId} was not found.");

        var tNextOrderQuery = mDbContext.Section.AsQueryable();
        if (tSiteAuditId > 0)
            tNextOrderQuery = tNextOrderQuery.Where(x => x.SiteAuditID == tSiteAuditId);
        else if (tAuditId > 0)
            tNextOrderQuery = tNextOrderQuery.Where(x => x.AuditID == tAuditId);
        else
            tNextOrderQuery = tNextOrderQuery.Where(x => false);

        var tNextOrder = await tNextOrderQuery
            .Select(x => (int?)x.OrderWithinAudit)
            .MaxAsync().ConfigureAwait(false) ?? 0;

        var tResolvedOrder = request.DisplayOrder ?? (tNextOrder + 1);
        var tLevelBehavior = await GetWorkflowLevelBehaviorAsync("Section").ConfigureAwait(false);
        var (tResolvedNumber, tRuleApplied) = await ResolveNodeNumberAsync(
            "Section",
            request.Number,
            null,
            tResolvedOrder,
            tLevelBehavior.AllowManualNumberOverride).ConfigureAwait(false);

        var tEntityNew = new Section
        {
            SiteAuditID = tSiteAuditId > 0 ? tSiteAuditId : null,
            AuditID = tAuditId,
            SectionNumber = tResolvedNumber,
            SectionTitle = string.IsNullOrWhiteSpace(request.Title) ? "New Section" : request.Title.Trim(),
            Font = string.IsNullOrWhiteSpace(tSectionFields?.Font) ? "Arial" : tSectionFields.Font.Trim(),
            FontSize = tSectionFields?.FontSize ?? 10,
            FontBold = tSectionFields?.FontBold ?? false,
            FontItalic = tSectionFields?.FontItalic ?? false,
            FontUnderline = tSectionFields?.FontUnderline ?? false,
            FontColour = tSectionFields?.FontColour ?? 0,
            TextAlignment = string.IsNullOrWhiteSpace(tSectionFields?.TextAlignment) ? "Left" : tSectionFields.TextAlignment.Trim(),
            TotalSectionScore = request.Score ?? 0,
            TotalNoQuestions = tSectionFields?.TotalNoQuestions ?? 0,
            ExpectedDuration = tSectionFields?.ExpectedDuration ?? 0,
            OrderWithinAudit = tResolvedOrder,
            Passmark = tSectionFields?.Passmark ?? 0,
            IsPassMarkPercent = tSectionFields?.IsPassMarkPercent ?? false,
            IsPassCritical = tSectionFields?.IsPassCritical ?? false,
            IsOptional = tSectionFields?.IsOptional ?? false,
            IsExcludeFromScoring = tSectionFields?.IsExcludeFromScoring ?? false,
            OptionalCommentsMandatory = tSectionFields?.OptionalCommentsMandatory ?? false,
            SectionWeight = tSectionFields?.SectionWeight ?? 0,
            Author = string.IsNullOrWhiteSpace(tSectionFields?.Author) ? BuildUpdatedBy() : tSectionFields.Author.Trim(),
            Approved = tSectionFields?.Approved ?? false,
            ApprovedID = tSectionFields?.ApprovedID,
            AuditImageID = tSectionFields?.AuditImageID,
            Plotting = tSectionFields?.Plotting,
            DateApproved = tSectionFields?.DateApproved,
            LastUpdated = DateTime.UtcNow,
            UpdatedBy = BuildUpdatedBy(),
            Active = tSectionFields?.Active ?? true,
            ReplID = Guid.NewGuid()
        };

        mDbContext.Section.Add(tEntityNew);
        await mDbContext.SaveChangesAsync().ConfigureAwait(false);

        var tSelectionDirective = NormalizeSelectionDirective(tLevelBehavior.AfterCreateSelectionMode);

        return BuildSectionNodeResponse(tEntityNew) with
        {
            SelectionDirective = tSelectionDirective,
            SelectionTargetNodeType = tSelectionDirective == "StayOnParent" ? "SiteAudit" : "Section",
            SelectionTargetNodeId = null,
            NumberingRuleApplied = tRuleApplied,
            AllowManualNumberOverride = tLevelBehavior.AllowManualNumberOverride
        };
    }

    private static SiteAuditHierarchyNodeResponse BuildSectionNodeResponse(Section tEntity)
    {
        return new SiteAuditHierarchyNodeResponse
        {
            NodeType = "Section",
            Id = tEntity.SectionID,
            ParentId = null,
            Number = tEntity.SectionNumber,
            Title = tEntity.SectionTitle,
            Score = tEntity.TotalSectionScore,
            DisplayOrder = tEntity.OrderWithinAudit,
            HasChildren = true,
            SectionID = tEntity.SectionID,
            SectionFont = tEntity.Font,
            SectionFontSize = tEntity.FontSize,
            SectionFontBold = tEntity.FontBold,
            SectionFontItalic = tEntity.FontItalic,
            SectionFontUnderline = tEntity.FontUnderline,
            SectionFontColour = tEntity.FontColour,
            SectionTextAlignment = tEntity.TextAlignment,
            SectionTotalNoQuestions = tEntity.TotalNoQuestions,
            SectionExpectedDuration = tEntity.ExpectedDuration,
            SectionPassmark = tEntity.Passmark,
            SectionIsPassMarkPercent = tEntity.IsPassMarkPercent,
            SectionIsPassCritical = tEntity.IsPassCritical,
            SectionIsOptional = tEntity.IsOptional,
            SectionIsExcludeFromScoring = tEntity.IsExcludeFromScoring,
            SectionOptionalCommentsMandatory = tEntity.OptionalCommentsMandatory,
            SectionWeight = tEntity.SectionWeight,
            SectionAuthor = tEntity.Author,
            SectionApproved = tEntity.Approved,
            SectionApprovedID = tEntity.ApprovedID,
            SectionAuditImageID = tEntity.AuditImageID,
            SectionPlotting = tEntity.Plotting,
            SectionDateApproved = tEntity.DateApproved,
            SectionActive = tEntity.Active
        };
    }

    private async Task<SiteAuditHierarchyNodeResponse> UpsertSubSectionAsync(UpsertSiteAuditHierarchyNodeRequest request)
    {
        var tSubSectionFields = request.SubSection;

        if (request.Id > 0)
        {
            var tEntity = await mDbContext.SubSection.FirstOrDefaultAsync(x => x.SubSectionID == request.Id).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"SubSection {request.Id} not found.");

            tEntity.SubSectionNumber = string.IsNullOrWhiteSpace(request.Number) ? tEntity.SubSectionNumber : request.Number.Trim();
            tEntity.SubSectionTitle = string.IsNullOrWhiteSpace(request.Title) ? tEntity.SubSectionTitle : request.Title.Trim();
            if (request.Score.HasValue)
                tEntity.TotalSubSectionScore = request.Score.Value;
            if (request.DisplayOrder.HasValue)
                tEntity.OrderWithinSection = request.DisplayOrder.Value;

            if (tSubSectionFields is not null)
            {
                if (!string.IsNullOrWhiteSpace(tSubSectionFields.Font))
                    tEntity.Font = tSubSectionFields.Font.Trim();
                if (tSubSectionFields.FontSize.HasValue)
                    tEntity.FontSize = tSubSectionFields.FontSize.Value;
                if (tSubSectionFields.FontBold.HasValue)
                    tEntity.FontBold = tSubSectionFields.FontBold.Value;
                if (tSubSectionFields.FontItalic.HasValue)
                    tEntity.FontItalic = tSubSectionFields.FontItalic.Value;
                if (tSubSectionFields.FontUnderline.HasValue)
                    tEntity.FontUnderline = tSubSectionFields.FontUnderline.Value;
                if (tSubSectionFields.FontColour.HasValue)
                    tEntity.FontColour = tSubSectionFields.FontColour.Value;
                if (!string.IsNullOrWhiteSpace(tSubSectionFields.TextAlignment))
                    tEntity.TextAlignment = tSubSectionFields.TextAlignment.Trim();
                if (tSubSectionFields.TotalNoQuestions.HasValue)
                    tEntity.TotalNoQuestions = tSubSectionFields.TotalNoQuestions.Value;
                if (tSubSectionFields.ExpectedDuration.HasValue)
                    tEntity.ExpectedDuration = tSubSectionFields.ExpectedDuration.Value;
                if (tSubSectionFields.Passmark.HasValue)
                    tEntity.Passmark = tSubSectionFields.Passmark.Value;
                if (tSubSectionFields.IsPassMarkPercent.HasValue)
                    tEntity.IsPassMarkPercent = tSubSectionFields.IsPassMarkPercent.Value;
                if (tSubSectionFields.IsPassCritical.HasValue)
                    tEntity.IsPassCritical = tSubSectionFields.IsPassCritical.Value;
                if (tSubSectionFields.IsOptional.HasValue)
                    tEntity.IsOptional = tSubSectionFields.IsOptional.Value;
                if (tSubSectionFields.IsExcludeFromScoring.HasValue)
                    tEntity.IsExcludeFromScoring = tSubSectionFields.IsExcludeFromScoring.Value;
                if (tSubSectionFields.OptionalCommentsMandatory.HasValue)
                    tEntity.OptionalCommentsMandatory = tSubSectionFields.OptionalCommentsMandatory.Value;
                if (tSubSectionFields.AuditImageID.HasValue)
                    tEntity.AuditImageID = tSubSectionFields.AuditImageID.Value;
                if (!string.IsNullOrWhiteSpace(tSubSectionFields.Plotting))
                    tEntity.Plotting = tSubSectionFields.Plotting.Trim();
                if (!string.IsNullOrWhiteSpace(tSubSectionFields.Author))
                    tEntity.Author = tSubSectionFields.Author.Trim();
                if (tSubSectionFields.Approved.HasValue)
                    tEntity.Approved = tSubSectionFields.Approved.Value;
                if (tSubSectionFields.ApprovedID.HasValue)
                    tEntity.ApprovedID = tSubSectionFields.ApprovedID.Value;
                if (tSubSectionFields.DateApproved.HasValue)
                    tEntity.DateApproved = tSubSectionFields.DateApproved.Value;
                if (tSubSectionFields.Active.HasValue)
                    tEntity.Active = tSubSectionFields.Active.Value;
            }

            tEntity.LastUpdated = DateTime.UtcNow;
            tEntity.UpdatedBy = BuildUpdatedBy();

            return BuildSubSectionNodeResponse(tEntity);
        }

        var tSectionId = request.ParentId ?? 0;

        if (tSectionId <= 0)
            throw new ValidationException("Parent SectionID is required to create a SubSection.");

        var tSectionInfo = await mDbContext.Section
            .AsNoTracking()
            .Where(x => x.SectionID == tSectionId)
            .Select(x => new { x.SectionID, x.SectionNumber })
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);
        if (tSectionInfo is null)
            throw new ValidationException($"Section {tSectionId} was not found.");

        var tNextOrder = tSectionId > 0
            ? (await mDbContext.SubSection
                .Where(x => x.SectionID == tSectionId)
                .Select(x => x.OrderWithinSection)
                .MaxAsync().ConfigureAwait(false) ?? 0)
            : 0;

        var tResolvedOrder = request.DisplayOrder ?? (tNextOrder + 1);
        var tLevelBehavior = await GetWorkflowLevelBehaviorAsync("SubSection").ConfigureAwait(false);
        var (tResolvedNumber, tRuleApplied) = await ResolveNodeNumberAsync(
            "SubSection",
            request.Number,
            tSectionInfo.SectionNumber,
            tResolvedOrder,
            tLevelBehavior.AllowManualNumberOverride).ConfigureAwait(false);

        var tEntityNew = new SubSection
        {
            SectionID = tSectionId,
            SubSectionNumber = tResolvedNumber,
            SubSectionTitle = string.IsNullOrWhiteSpace(request.Title) ? "New SubSection" : request.Title.Trim(),
            Font = string.IsNullOrWhiteSpace(tSubSectionFields?.Font) ? "Arial" : tSubSectionFields.Font.Trim(),
            FontSize = tSubSectionFields?.FontSize ?? 10,
            FontBold = tSubSectionFields?.FontBold ?? false,
            FontItalic = tSubSectionFields?.FontItalic ?? false,
            FontUnderline = tSubSectionFields?.FontUnderline ?? false,
            FontColour = tSubSectionFields?.FontColour ?? false,
            TextAlignment = string.IsNullOrWhiteSpace(tSubSectionFields?.TextAlignment) ? "Left" : tSubSectionFields.TextAlignment.Trim(),
            TotalSubSectionScore = request.Score ?? 0,
            TotalNoQuestions = tSubSectionFields?.TotalNoQuestions ?? 0,
            ExpectedDuration = tSubSectionFields?.ExpectedDuration ?? 0,
            OrderWithinSection = tResolvedOrder,
            Passmark = tSubSectionFields?.Passmark ?? 0,
            IsPassMarkPercent = tSubSectionFields?.IsPassMarkPercent ?? false,
            IsPassCritical = tSubSectionFields?.IsPassCritical ?? false,
            IsOptional = tSubSectionFields?.IsOptional ?? false,
            IsExcludeFromScoring = tSubSectionFields?.IsExcludeFromScoring ?? false,
            OptionalCommentsMandatory = tSubSectionFields?.OptionalCommentsMandatory ?? false,
            AuditImageID = tSubSectionFields?.AuditImageID,
            Plotting = tSubSectionFields?.Plotting,
            Author = string.IsNullOrWhiteSpace(tSubSectionFields?.Author) ? BuildUpdatedBy() : tSubSectionFields.Author.Trim(),
            Approved = tSubSectionFields?.Approved ?? false,
            ApprovedID = tSubSectionFields?.ApprovedID,
            DateApproved = tSubSectionFields?.DateApproved,
            LastUpdated = DateTime.UtcNow,
            UpdatedBy = BuildUpdatedBy(),
            Active = tSubSectionFields?.Active ?? true,
            ReplID = Guid.NewGuid()
        };

        mDbContext.SubSection.Add(tEntityNew);
        await mDbContext.SaveChangesAsync().ConfigureAwait(false);

        var tSelectionDirective = NormalizeSelectionDirective(tLevelBehavior.AfterCreateSelectionMode);

        return BuildSubSectionNodeResponse(tEntityNew) with
        {
            SelectionDirective = tSelectionDirective,
            SelectionTargetNodeType = tSelectionDirective == "StayOnParent" ? "Section" : "SubSection",
            SelectionTargetNodeId = tSelectionDirective == "StayOnParent" ? tSectionId : tEntityNew.SubSectionID,
            NumberingRuleApplied = tRuleApplied,
            AllowManualNumberOverride = tLevelBehavior.AllowManualNumberOverride
        };
    }

    private static SiteAuditHierarchyNodeResponse BuildSubSectionNodeResponse(SubSection tEntity)
    {
        return new SiteAuditHierarchyNodeResponse
        {
            NodeType = "SubSection",
            Id = tEntity.SubSectionID,
            ParentId = tEntity.SectionID,
            Number = tEntity.SubSectionNumber,
            Title = tEntity.SubSectionTitle,
            Score = tEntity.TotalSubSectionScore,
            DisplayOrder = tEntity.OrderWithinSection,
            HasChildren = true,
            SectionID = tEntity.SectionID,
            SubSectionID = tEntity.SubSectionID,
            SubSectionFont = tEntity.Font,
            SubSectionFontSize = tEntity.FontSize,
            SubSectionFontBold = tEntity.FontBold,
            SubSectionFontItalic = tEntity.FontItalic,
            SubSectionFontUnderline = tEntity.FontUnderline,
            SubSectionFontColour = tEntity.FontColour,
            SubSectionTextAlignment = tEntity.TextAlignment,
            SubSectionTotalNoQuestions = tEntity.TotalNoQuestions,
            SubSectionExpectedDuration = tEntity.ExpectedDuration,
            SubSectionPassmark = tEntity.Passmark,
            SubSectionIsPassMarkPercent = tEntity.IsPassMarkPercent,
            SubSectionIsPassCritical = tEntity.IsPassCritical,
            SubSectionIsOptional = tEntity.IsOptional,
            SubSectionIsExcludeFromScoring = tEntity.IsExcludeFromScoring,
            SubSectionOptionalCommentsMandatory = tEntity.OptionalCommentsMandatory,
            SubSectionAuditImageID = tEntity.AuditImageID,
            SubSectionPlotting = tEntity.Plotting,
            SubSectionAuthor = tEntity.Author,
            SubSectionApproved = tEntity.Approved,
            SubSectionApprovedID = tEntity.ApprovedID,
            SubSectionDateApproved = tEntity.DateApproved,
            SubSectionActive = tEntity.Active
        };
    }

    private async Task<SiteAuditHierarchyNodeResponse> UpsertParagraphAsync(UpsertSiteAuditHierarchyNodeRequest request)
    {
        var tParagraphFields = request.Paragraph;

        if (request.Id > 0)
        {
            var tEntity = await mDbContext.Paragraph.FirstOrDefaultAsync(x => x.ParagraphID == request.Id).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"Paragraph {request.Id} not found.");

            tEntity.ParagraphNumber = string.IsNullOrWhiteSpace(request.Number) ? tEntity.ParagraphNumber : request.Number.Trim();
            tEntity.ParagraphTitle = string.IsNullOrWhiteSpace(request.Title) ? tEntity.ParagraphTitle : request.Title.Trim();
            if (request.Score.HasValue)
                tEntity.TotalParagraphScore = request.Score.Value;
            if (request.DisplayOrder.HasValue)
                tEntity.OrderWithinSubSection = request.DisplayOrder.Value;

            if (tParagraphFields is not null)
            {
                if (!string.IsNullOrWhiteSpace(tParagraphFields.ParagraphName))
                    tEntity.ParagraphName = tParagraphFields.ParagraphName.Trim();
                if (!string.IsNullOrWhiteSpace(tParagraphFields.TitleFont))
                    tEntity.TitleFont = tParagraphFields.TitleFont.Trim();
                if (tParagraphFields.TitleFontSize.HasValue)
                    tEntity.TitleFontSize = tParagraphFields.TitleFontSize.Value;
                if (tParagraphFields.TitleFontBold.HasValue)
                    tEntity.TitleFontBold = tParagraphFields.TitleFontBold.Value;
                if (tParagraphFields.TitleFontItalic.HasValue)
                    tEntity.TitleFontItalic = tParagraphFields.TitleFontItalic.Value;
                if (tParagraphFields.TitleFontUnderlined.HasValue)
                    tEntity.TitleFontUnderlined = tParagraphFields.TitleFontUnderlined.Value;
                if (!string.IsNullOrWhiteSpace(tParagraphFields.Author))
                    tEntity.Author = tParagraphFields.Author.Trim();
                if (tParagraphFields.Approved.HasValue)
                    tEntity.Approved = tParagraphFields.Approved.Value;
                if (tParagraphFields.ApprovedID.HasValue)
                    tEntity.ApprovedID = tParagraphFields.ApprovedID.Value;
                if (tParagraphFields.DateApproved.HasValue)
                    tEntity.DateApproved = tParagraphFields.DateApproved.Value;
                if (tParagraphFields.Active.HasValue)
                    tEntity.Active = tParagraphFields.Active.Value;
            }

            tEntity.LastUpdated = DateTime.UtcNow;
            tEntity.UpdatedBy = BuildUpdatedBy();

            return BuildParagraphNodeResponse(tEntity);
        }

        var tSubSectionId = request.ParentId ?? 0;

        if (tSubSectionId <= 0)
            throw new ValidationException("Parent SubSectionID is required to create a Paragraph.");

        var tSubSectionInfo = await mDbContext.SubSection
            .AsNoTracking()
            .Where(x => x.SubSectionID == tSubSectionId)
            .Select(x => new { x.SubSectionID, x.SubSectionNumber })
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);
        if (tSubSectionInfo is null)
            throw new ValidationException($"SubSection {tSubSectionId} was not found.");

        var tNextOrder = tSubSectionId > 0
            ? (await mDbContext.Paragraph
                .Where(x => x.SubSectionID == tSubSectionId)
                .Select(x => (int?)x.OrderWithinSubSection)
                .MaxAsync().ConfigureAwait(false) ?? 0)
            : 0;

        var tResolvedOrder = request.DisplayOrder ?? (tNextOrder + 1);
        var tLevelBehavior = await GetWorkflowLevelBehaviorAsync("Paragraph").ConfigureAwait(false);
        var (tResolvedNumber, tRuleApplied) = await ResolveNodeNumberAsync(
            "Paragraph",
            request.Number,
            tSubSectionInfo.SubSectionNumber,
            tResolvedOrder,
            tLevelBehavior.AllowManualNumberOverride).ConfigureAwait(false);

        var tEntityNew = new Paragraph
        {
            SubSectionID = tSubSectionId,
            ParagraphNumber = tResolvedNumber,
            ParagraphTitle = string.IsNullOrWhiteSpace(request.Title) ? "New Paragraph" : request.Title.Trim(),
            ParagraphName = string.IsNullOrWhiteSpace(tParagraphFields?.ParagraphName) ? request.Title : tParagraphFields.ParagraphName.Trim(),
            TitleFont = string.IsNullOrWhiteSpace(tParagraphFields?.TitleFont) ? "Arial" : tParagraphFields.TitleFont.Trim(),
            TitleFontSize = tParagraphFields?.TitleFontSize ?? 10,
            TitleFontBold = tParagraphFields?.TitleFontBold ?? false,
            TitleFontItalic = tParagraphFields?.TitleFontItalic ?? false,
            TitleFontUnderlined = tParagraphFields?.TitleFontUnderlined ?? false,
            TotalParagraphScore = request.Score ?? 0,
            OrderWithinSubSection = tResolvedOrder,
            Author = string.IsNullOrWhiteSpace(tParagraphFields?.Author) ? BuildUpdatedBy() : tParagraphFields.Author.Trim(),
            Approved = tParagraphFields?.Approved ?? false,
            ApprovedID = tParagraphFields?.ApprovedID,
            DateApproved = tParagraphFields?.DateApproved,
            LastUpdated = DateTime.UtcNow,
            UpdatedBy = BuildUpdatedBy(),
            Active = tParagraphFields?.Active ?? true
        };

        mDbContext.Paragraph.Add(tEntityNew);
        await mDbContext.SaveChangesAsync().ConfigureAwait(false);

        var tSelectionDirective = NormalizeSelectionDirective(tLevelBehavior.AfterCreateSelectionMode);

        return BuildParagraphNodeResponse(tEntityNew) with
        {
            SelectionDirective = tSelectionDirective,
            SelectionTargetNodeType = tSelectionDirective == "StayOnParent" ? "SubSection" : "Paragraph",
            SelectionTargetNodeId = tSelectionDirective == "StayOnParent" ? tSubSectionId : tEntityNew.ParagraphID,
            NumberingRuleApplied = tRuleApplied,
            AllowManualNumberOverride = tLevelBehavior.AllowManualNumberOverride
        };
    }

    private static SiteAuditHierarchyNodeResponse BuildParagraphNodeResponse(Paragraph tEntity)
    {
        return new SiteAuditHierarchyNodeResponse
        {
            NodeType = "Paragraph",
            Id = tEntity.ParagraphID,
            ParentId = tEntity.SubSectionID,
            Number = tEntity.ParagraphNumber,
            Title = tEntity.ParagraphTitle,
            Score = tEntity.TotalParagraphScore,
            DisplayOrder = tEntity.OrderWithinSubSection,
            HasChildren = true,
            SubSectionID = tEntity.SubSectionID,
            ParagraphName = tEntity.ParagraphName,
            ParagraphTitleFont = tEntity.TitleFont,
            ParagraphTitleFontSize = tEntity.TitleFontSize,
            ParagraphTitleFontBold = tEntity.TitleFontBold,
            ParagraphTitleFontItalic = tEntity.TitleFontItalic,
            ParagraphTitleFontUnderlined = tEntity.TitleFontUnderlined,
            ParagraphAuthor = tEntity.Author,
            ParagraphApproved = tEntity.Approved,
            ParagraphApprovedID = tEntity.ApprovedID,
            ParagraphDateApproved = tEntity.DateApproved,
            ParagraphActive = tEntity.Active
        };
    }

    private async Task<SiteAuditHierarchyNodeResponse> UpsertClauseAsync(UpsertSiteAuditHierarchyNodeRequest request)
    {
        var tClauseFields = request.Clause;

        if (request.Id > 0)
        {
            var tEntity = await mDbContext.Clause.FirstOrDefaultAsync(x => x.ClauseID == request.Id).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"Clause {request.Id} not found.");

            tEntity.ClauseNumber = string.IsNullOrWhiteSpace(request.Number) ? tEntity.ClauseNumber : request.Number.Trim();
            tEntity.ClauseTitle = string.IsNullOrWhiteSpace(request.Title) ? tEntity.ClauseTitle : request.Title.Trim();
            tEntity.ClauseName = string.IsNullOrWhiteSpace(request.Title) ? tEntity.ClauseName : request.Title.Trim();
            if (request.Score.HasValue)
                tEntity.TotalClauseScore = request.Score.Value;
            if (request.DisplayOrder.HasValue)
                tEntity.OrderWithinParagraph = request.DisplayOrder.Value;

            if (tClauseFields is not null)
            {
                if (!string.IsNullOrWhiteSpace(tClauseFields.ClauseName))
                    tEntity.ClauseName = tClauseFields.ClauseName.Trim();
                if (!string.IsNullOrWhiteSpace(tClauseFields.ClauseReferenceNo))
                    tEntity.ClauseReferenceNo = tClauseFields.ClauseReferenceNo.Trim();
                if (tClauseFields.ResponsiblePersonID.HasValue)
                    tEntity.ResponsiblePersonID = tClauseFields.ResponsiblePersonID.Value;
                if (!string.IsNullOrWhiteSpace(tClauseFields.Author))
                    tEntity.Author = tClauseFields.Author.Trim();
                if (tClauseFields.Approved.HasValue)
                    tEntity.Approved = tClauseFields.Approved.Value;
                if (tClauseFields.ApprovedID.HasValue)
                    tEntity.ApprovedID = tClauseFields.ApprovedID.Value;
                if (tClauseFields.DateApproved.HasValue)
                    tEntity.DateApproved = tClauseFields.DateApproved.Value;
                if (tClauseFields.Active.HasValue)
                    tEntity.Active = tClauseFields.Active.Value;
                if (tClauseFields.UseMultipleResponsiblePerson.HasValue)
                    tEntity.UseMultipleResponsiblePerson = tClauseFields.UseMultipleResponsiblePerson.Value;
            }

            tEntity.LastUpdated = DateTime.UtcNow;
            tEntity.UpdatedBy = BuildUpdatedBy();

            return BuildClauseNodeResponse(tEntity);
        }

        var tParagraphId = request.ParentId ?? 0;

        if (tParagraphId <= 0)
            throw new ValidationException("Parent ParagraphID is required to create a Clause.");

        var tParagraphInfo = await mDbContext.Paragraph
            .AsNoTracking()
            .Where(x => x.ParagraphID == tParagraphId)
            .Select(x => new { x.ParagraphID, x.ParagraphNumber })
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);
        if (tParagraphInfo is null)
            throw new ValidationException($"Paragraph {tParagraphId} was not found.");

        var tResponsiblePersonId = await mDbContext.ResponsiblePerson
            .OrderBy(x => x.ResponsiblePersonID)
            .Select(x => (int?)x.ResponsiblePersonID)
            .FirstOrDefaultAsync().ConfigureAwait(false) ?? 0;

        if (tResponsiblePersonId <= 0 && !(tClauseFields?.ResponsiblePersonID.HasValue ?? false))
            throw new ValidationException("Unable to create Clause because no ResponsiblePerson exists. Set ResponsiblePersonID first.");

        var tNextOrder = tParagraphId > 0
            ? (await mDbContext.Clause
                .Where(x => x.ParagraphID == tParagraphId)
                .Select(x => (int?)x.OrderWithinParagraph)
                .MaxAsync().ConfigureAwait(false) ?? 0)
            : 0;

        var tResolvedOrder = request.DisplayOrder ?? (tNextOrder + 1);
        var tLevelBehavior = await GetWorkflowLevelBehaviorAsync("Clause").ConfigureAwait(false);
        var (tResolvedNumber, tRuleApplied) = await ResolveNodeNumberAsync(
            "Clause",
            request.Number,
            tParagraphInfo.ParagraphNumber,
            tResolvedOrder,
            tLevelBehavior.AllowManualNumberOverride).ConfigureAwait(false);

        var tEntityNew = new Clause
        {
            ParagraphID = tParagraphId,
            ClauseNumber = tResolvedNumber,
            ClauseTitle = string.IsNullOrWhiteSpace(request.Title) ? "New Clause" : request.Title.Trim(),
            ClauseName = string.IsNullOrWhiteSpace(tClauseFields?.ClauseName)
                ? (string.IsNullOrWhiteSpace(request.Title) ? "New Clause" : request.Title.Trim())
                : tClauseFields.ClauseName.Trim(),
            ClauseReferenceNo = tClauseFields?.ClauseReferenceNo,
            ResponsiblePersonID = tClauseFields?.ResponsiblePersonID ?? tResponsiblePersonId,
            OrderWithinParagraph = tResolvedOrder,
            TotalClauseScore = request.Score ?? 0,
            Author = string.IsNullOrWhiteSpace(tClauseFields?.Author) ? BuildUpdatedBy() : tClauseFields.Author.Trim(),
            Approved = tClauseFields?.Approved ?? false,
            ApprovedID = tClauseFields?.ApprovedID,
            DateApproved = tClauseFields?.DateApproved,
            LastUpdated = DateTime.UtcNow,
            UpdatedBy = BuildUpdatedBy(),
            Active = tClauseFields?.Active ?? true,
            UseMultipleResponsiblePerson = tClauseFields?.UseMultipleResponsiblePerson ?? false
        };

        mDbContext.Clause.Add(tEntityNew);
        await mDbContext.SaveChangesAsync().ConfigureAwait(false);

        var tSelectionDirective = NormalizeSelectionDirective(tLevelBehavior.AfterCreateSelectionMode);

        return BuildClauseNodeResponse(tEntityNew) with
        {
            SelectionDirective = tSelectionDirective,
            SelectionTargetNodeType = tSelectionDirective == "StayOnParent" ? "Paragraph" : "Clause",
            SelectionTargetNodeId = tSelectionDirective == "StayOnParent" ? tParagraphId : tEntityNew.ClauseID,
            NumberingRuleApplied = tRuleApplied,
            AllowManualNumberOverride = tLevelBehavior.AllowManualNumberOverride
        };
    }

    private static SiteAuditHierarchyNodeResponse BuildClauseNodeResponse(Clause tEntity)
    {
        return new SiteAuditHierarchyNodeResponse
        {
            NodeType = "Clause",
            Id = tEntity.ClauseID,
            ParentId = tEntity.ParagraphID,
            Number = tEntity.ClauseNumber,
            Title = tEntity.ClauseTitle ?? tEntity.ClauseName,
            Score = tEntity.TotalClauseScore,
            DisplayOrder = tEntity.OrderWithinParagraph,
            HasChildren = true,
            ClauseID = tEntity.ClauseID,
            ClauseName = tEntity.ClauseName,
            ClauseReferenceNo = tEntity.ClauseReferenceNo,
            ClauseResponsiblePersonID = tEntity.ResponsiblePersonID,
            ClauseAuthor = tEntity.Author,
            ClauseApproved = tEntity.Approved,
            ClauseApprovedID = tEntity.ApprovedID,
            ClauseDateApproved = tEntity.DateApproved,
            ClauseActive = tEntity.Active,
            ClauseUseMultipleResponsiblePerson = tEntity.UseMultipleResponsiblePerson
        };
    }

    private async Task<SiteAuditHierarchyNodeResponse> UpsertQuestionAsync(UpsertSiteAuditHierarchyNodeRequest request)
    {
        var tQuestionFields = request.Question;

        if (request.Id > 0)
        {
            var tEntity = await mDbContext.Question.FirstOrDefaultAsync(x => x.QuestionID == request.Id).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"Question {request.Id} not found.");

            tEntity.QuestionNumber = string.IsNullOrWhiteSpace(request.Number) ? tEntity.QuestionNumber : request.Number.Trim();
            tEntity.QuestionName = string.IsNullOrWhiteSpace(request.Title) ? tEntity.QuestionName : request.Title.Trim();
            if (request.Score.HasValue)
                tEntity.QuestionTotalScore = request.Score.Value;
            if (request.DisplayOrder.HasValue)
                tEntity.QuestionOrder = request.DisplayOrder.Value;

            if (tQuestionFields is not null)
            {
                if (tQuestionFields.ParentQuestionID.HasValue)
                    tEntity.ParentQuestionID = tQuestionFields.ParentQuestionID.Value;
                if (tQuestionFields.LinkedQuestionID.HasValue)
                    tEntity.LinkedQuestionID = tQuestionFields.LinkedQuestionID.Value;
                if (tQuestionFields.ParentQuestionOptionID.HasValue)
                    tEntity.ParentQuestionOptionID = tQuestionFields.ParentQuestionOptionID.Value;
                if (tQuestionFields.SubClauseID.HasValue)
                    tEntity.SubClauseID = tQuestionFields.SubClauseID.Value;
                if (!string.IsNullOrWhiteSpace(tQuestionFields.QuestionStandard))
                    tEntity.QuestionStandard = tQuestionFields.QuestionStandard.Trim();
                if (tQuestionFields.OriginalQuestionID.HasValue)
                    tEntity.OriginalQuestionID = tQuestionFields.OriginalQuestionID.Value;
                if (tQuestionFields.QuestionTypeID.HasValue)
                    tEntity.QuestionTypeID = tQuestionFields.QuestionTypeID.Value;
                if (tQuestionFields.QuestionCategoryID.HasValue)
                    tEntity.QuestionCategoryID = tQuestionFields.QuestionCategoryID.Value;
                if (tQuestionFields.UnitTypeID.HasValue)
                    tEntity.UnitTypeID = tQuestionFields.UnitTypeID.Value;
                if (tQuestionFields.ShowSelectedReccommendations.HasValue)
                    tEntity.ShowSelectedReccommendations = tQuestionFields.ShowSelectedReccommendations.Value;
                if (tQuestionFields.IsMultiResult.HasValue)
                    tEntity.IsMultiResult = tQuestionFields.IsMultiResult.Value;
                if (tQuestionFields.IsMultiComment.HasValue)
                    tEntity.IsMultiComment = tQuestionFields.IsMultiComment.Value;
                if (tQuestionFields.AlowComments.HasValue)
                    tEntity.AlowComments = tQuestionFields.AlowComments.Value;
                if (tQuestionFields.IsOptional.HasValue)
                    tEntity.IsOptional = tQuestionFields.IsOptional.Value;
                if (tQuestionFields.OptionalCommentsMandatory.HasValue)
                    tEntity.OptionalCommentsMandatory = tQuestionFields.OptionalCommentsMandatory.Value;
                if (tQuestionFields.TakePhotoGraph.HasValue)
                    tEntity.TakePhotoGraph = tQuestionFields.TakePhotoGraph.Value;
                if (tQuestionFields.RecordNotes.HasValue)
                    tEntity.RecordNotes = tQuestionFields.RecordNotes.Value;
                if (tQuestionFields.AllowActions.HasValue)
                    tEntity.AllowActions = tQuestionFields.AllowActions.Value;
                if (tQuestionFields.IsAutomated.HasValue)
                    tEntity.IsAutomated = tQuestionFields.IsAutomated.Value;
                if (tQuestionFields.IsConsequential.HasValue)
                    tEntity.IsConsequential = tQuestionFields.IsConsequential.Value;
                if (!string.IsNullOrWhiteSpace(tQuestionFields.AuditNotes))
                    tEntity.AuditNotes = tQuestionFields.AuditNotes.Trim();
                if (tQuestionFields.Approved.HasValue)
                    tEntity.Approved = tQuestionFields.Approved.Value;
                if (tQuestionFields.ApprovedID.HasValue)
                    tEntity.ApprovedID = tQuestionFields.ApprovedID.Value;
                if (tQuestionFields.DateApproved.HasValue)
                    tEntity.DateApproved = tQuestionFields.DateApproved.Value;
                if (tQuestionFields.RiskPriorityTypeID.HasValue)
                    tEntity.RiskPriorityTypeID = tQuestionFields.RiskPriorityTypeID.Value;
                if (tQuestionFields.RiskID.HasValue)
                    tEntity.RiskID = tQuestionFields.RiskID.Value;
                if (tQuestionFields.Priority.HasValue)
                    tEntity.Priority = tQuestionFields.Priority.Value;
                if (tQuestionFields.ImpactLevel.HasValue)
                    tEntity.ImpactLevel = tQuestionFields.ImpactLevel.Value;
                if (tQuestionFields.UserInputGPS.HasValue)
                    tEntity.UserInputGPS = tQuestionFields.UserInputGPS.Value;
                if (tQuestionFields.Active.HasValue)
                    tEntity.Active = tQuestionFields.Active.Value;
                if (tQuestionFields.AlwaysPromptLocations.HasValue)
                    tEntity.AlwaysPromptLocations = tQuestionFields.AlwaysPromptLocations.Value;
                if (tQuestionFields.SetGps.HasValue)
                    tEntity.SetGps = tQuestionFields.SetGps.Value;
            }

            tEntity.LastUpdated = DateTime.UtcNow;
            tEntity.UpdatedBy = BuildUpdatedBy();

            return BuildQuestionNodeResponse(tEntity);
        }

        var tClauseId = request.ParentId ?? 0;

        if (tClauseId <= 0)
            throw new ValidationException("Parent ClauseID is required to create a Question.");

        var tQuestionTypeId = await mDbContext.QuestionType
            .OrderBy(x => x.QuestionTypeID)
            .Select(x => (int?)x.QuestionTypeID)
            .FirstOrDefaultAsync().ConfigureAwait(false) ?? 0;

        var tQuestionCategoryId = await mDbContext.QuestionCategory
            .OrderBy(x => x.QuestionCategoryID)
            .Select(x => (int?)x.QuestionCategoryID)
            .FirstOrDefaultAsync().ConfigureAwait(false) ?? 0;

        if (tQuestionTypeId <= 0 && !(tQuestionFields?.QuestionTypeID.HasValue ?? false))
            throw new ValidationException("Unable to create Question because no QuestionType exists. Set QuestionTypeID first.");

        if (tQuestionCategoryId <= 0 && !(tQuestionFields?.QuestionCategoryID.HasValue ?? false))
            throw new ValidationException("Unable to create Question because no QuestionCategory exists. Set QuestionCategoryID first.");

        var tClauseInfo = await (from c in mDbContext.Clause
                                 join p in mDbContext.Paragraph on c.ParagraphID equals p.ParagraphID
                                 join ss in mDbContext.SubSection on p.SubSectionID equals ss.SubSectionID
                                 where c.ClauseID == tClauseId
                                 select new { ClauseID = c.ClauseID, ClauseNumber = c.ClauseNumber, SubSectionID = ss.SubSectionID, SectionID = ss.SectionID })
            .FirstOrDefaultAsync().ConfigureAwait(false);

        if (tClauseInfo is null)
            throw new ValidationException($"Clause {tClauseId} was not found.");

        var tResolvedClauseId = tClauseInfo?.ClauseID ?? tClauseId;
        var tResolvedClauseNumber = tClauseInfo?.ClauseNumber;
        var tResolvedSubSectionId = tClauseInfo?.SubSectionID;
        var tResolvedSectionId = tClauseInfo?.SectionID;

        var tNextOrder = tResolvedClauseId > 0
            ? (await mDbContext.Question
                .Where(x => x.ClauseID == tResolvedClauseId)
                .Select(x => (int?)x.QuestionOrder)
                .MaxAsync().ConfigureAwait(false) ?? 0)
            : 0;

        var tResolvedOrder = request.DisplayOrder ?? (tNextOrder + 1);
        var tLevelBehavior = await GetWorkflowLevelBehaviorAsync("Question").ConfigureAwait(false);
        var (tResolvedNumber, tRuleApplied) = await ResolveNodeNumberAsync(
            "Question",
            request.Number,
            tResolvedClauseNumber,
            tResolvedOrder,
            tLevelBehavior.AllowManualNumberOverride).ConfigureAwait(false);

        var tEntityNew = new Question
        {
            ClauseID = tResolvedClauseId,
            SubSectionID = tResolvedSubSectionId,
            SectionID = tResolvedSectionId,
            QuestionName = string.IsNullOrWhiteSpace(request.Title) ? "New Question" : request.Title.Trim(),
            QuestionNumber = tResolvedNumber,
            ParentQuestionID = tQuestionFields?.ParentQuestionID,
            LinkedQuestionID = tQuestionFields?.LinkedQuestionID,
            ParentQuestionOptionID = tQuestionFields?.ParentQuestionOptionID,
            SubClauseID = tQuestionFields?.SubClauseID,
            QuestionStandard = tQuestionFields?.QuestionStandard,
            OriginalQuestionID = tQuestionFields?.OriginalQuestionID ?? 0,
            QuestionOrder = tResolvedOrder,
            QuestionTotalScore = request.Score ?? 0,
            QuestionTypeID = tQuestionFields?.QuestionTypeID ?? tQuestionTypeId,
            QuestionCategoryID = tQuestionFields?.QuestionCategoryID ?? tQuestionCategoryId,
            UnitTypeID = tQuestionFields?.UnitTypeID,
            ShowSelectedReccommendations = tQuestionFields?.ShowSelectedReccommendations ?? false,
            IsMultiResult = tQuestionFields?.IsMultiResult,
            IsMultiComment = tQuestionFields?.IsMultiComment,
            AlowComments = tQuestionFields?.AlowComments ?? true,
            IsOptional = tQuestionFields?.IsOptional ?? false,
            OptionalCommentsMandatory = tQuestionFields?.OptionalCommentsMandatory ?? false,
            TakePhotoGraph = tQuestionFields?.TakePhotoGraph ?? false,
            RecordNotes = tQuestionFields?.RecordNotes ?? false,
            AllowActions = tQuestionFields?.AllowActions ?? false,
            IsAutomated = tQuestionFields?.IsAutomated,
            IsConsequential = tQuestionFields?.IsConsequential,
            AuditNotes = tQuestionFields?.AuditNotes,
            Approved = tQuestionFields?.Approved ?? false,
            ApprovedID = tQuestionFields?.ApprovedID,
            DateApproved = tQuestionFields?.DateApproved,
            RiskPriorityTypeID = tQuestionFields?.RiskPriorityTypeID,
            RiskID = tQuestionFields?.RiskID,
            Priority = tQuestionFields?.Priority,
            ImpactLevel = tQuestionFields?.ImpactLevel,
            UserInputGPS = tQuestionFields?.UserInputGPS,
            LastUpdated = DateTime.UtcNow,
            UpdatedBy = BuildUpdatedBy(),
            Active = tQuestionFields?.Active ?? true,
            ReplID = Guid.NewGuid(),
            AlwaysPromptLocations = tQuestionFields?.AlwaysPromptLocations ?? false,
            SetGps = tQuestionFields?.SetGps
        };

        mDbContext.Question.Add(tEntityNew);
        await mDbContext.SaveChangesAsync().ConfigureAwait(false);

        var tSelectionDirective = NormalizeSelectionDirective(tLevelBehavior.AfterCreateSelectionMode);

        return BuildQuestionNodeResponse(tEntityNew) with
        {
            SelectionDirective = tSelectionDirective,
            SelectionTargetNodeType = tSelectionDirective == "StayOnParent" ? "Clause" : "Question",
            SelectionTargetNodeId = tSelectionDirective == "StayOnParent" ? tResolvedClauseId : tEntityNew.QuestionID,
            NumberingRuleApplied = tRuleApplied,
            AllowManualNumberOverride = tLevelBehavior.AllowManualNumberOverride
        };
    }

    private static SiteAuditHierarchyNodeResponse BuildQuestionNodeResponse(Question tEntity)
    {
        return new SiteAuditHierarchyNodeResponse
        {
            NodeType = "Question",
            Id = tEntity.QuestionID,
            ParentId = tEntity.ClauseID,
            Number = tEntity.QuestionNumber,
            Title = tEntity.QuestionName,
            Score = tEntity.QuestionTotalScore,
            DisplayOrder = tEntity.QuestionOrder,
            HasChildren = false,
            SectionID = tEntity.SectionID,
            SubSectionID = tEntity.SubSectionID,
            ClauseID = tEntity.ClauseID,
            QuestionParentQuestionID = tEntity.ParentQuestionID,
            QuestionLinkedQuestionID = tEntity.LinkedQuestionID,
            QuestionParentQuestionOptionID = tEntity.ParentQuestionOptionID,
            QuestionSubClauseID = tEntity.SubClauseID,
            QuestionStandard = tEntity.QuestionStandard,
            QuestionOriginalQuestionID = tEntity.OriginalQuestionID,
            QuestionTypeID = tEntity.QuestionTypeID,
            QuestionCategoryID = tEntity.QuestionCategoryID,
            QuestionUnitTypeID = tEntity.UnitTypeID,
            QuestionShowSelectedReccommendations = tEntity.ShowSelectedReccommendations,
            QuestionIsMultiResult = tEntity.IsMultiResult,
            QuestionIsMultiComment = tEntity.IsMultiComment,
            QuestionAlowComments = tEntity.AlowComments,
            QuestionIsOptional = tEntity.IsOptional,
            QuestionOptionalCommentsMandatory = tEntity.OptionalCommentsMandatory,
            QuestionTakePhotoGraph = tEntity.TakePhotoGraph,
            QuestionRecordNotes = tEntity.RecordNotes,
            QuestionAllowActions = tEntity.AllowActions,
            QuestionIsAutomated = tEntity.IsAutomated,
            QuestionIsConsequential = tEntity.IsConsequential,
            QuestionAuditNotes = tEntity.AuditNotes,
            QuestionApproved = tEntity.Approved,
            QuestionApprovedID = tEntity.ApprovedID,
            QuestionDateApproved = tEntity.DateApproved,
            QuestionRiskPriorityTypeID = tEntity.RiskPriorityTypeID,
            QuestionRiskID = tEntity.RiskID,
            QuestionPriority = tEntity.Priority,
            QuestionImpactLevel = tEntity.ImpactLevel,
            QuestionUserInputGPS = tEntity.UserInputGPS,
            QuestionActive = tEntity.Active,
            QuestionAlwaysPromptLocations = tEntity.AlwaysPromptLocations,
            QuestionSetGps = tEntity.SetGps
        };
    }

    private string BuildUpdatedBy()
    {
        var tName = (User?.Identity?.Name ?? "Phase1").Trim();
        if (string.IsNullOrWhiteSpace(tName))
            tName = "Phase1";
        return tName.Length > 25 ? tName.Substring(0, 25) : tName;
    }

    [HttpGet("GetAuditSiteAudits")]
    public async Task<IActionResult> GetAuditSiteAudits(
        [FromQuery] bool? isComplete = null,
        [FromQuery] DateTime? auditStartDate = null,
        [FromQuery] DateTime? auditEndDate = null,
        [FromQuery] int? maxRecords = null,
        [FromQuery] bool? auditActiveStatus = null,
        [FromQuery] int? accountId = null,
        [FromQuery] int? siteId = null,
        [FromQuery] int? auditGroupId = null,
        [FromQuery] int? auditId = null,
        [FromQuery] int? assignedUserId = null)
    {
        mLogger.LogInformation("GetAuditSiteAudits called:  IsComplete={IsComplete}, AuditActiveStatus={AuditActiveStatus}",
            isComplete, auditActiveStatus);

        int tMaxRecords = maxRecords ?? mDashboardFilterDefaults.MaxRecords;
        if (auditStartDate is null)
        {
            auditStartDate = DateTime.Now.AddDays(-mDashboardFilterDefaults.NumberOfAuditDays);
            auditStartDate = new DateTime(auditStartDate.Value.Year, auditStartDate.Value.Month, 1);
        }
        if (auditEndDate is null)
        {
            int tToday = DateTime.Now.Day;
            int tCurrentMonth = DateTime.Now.Month;
            int tCurrentYear = DateTime.Now.Year;
            int tDaysInMonth = DateTime.DaysInMonth(tCurrentYear, tCurrentMonth);
            // Set end date to end of the current month if not provided
            auditEndDate = new DateTime(tCurrentYear, tCurrentMonth, tDaysInMonth);
        }

        try
        {
            var filter = new SiteAuditFilterCriteria
            {
                IsComplete = isComplete,
                AuditStartDate = auditStartDate,
                AuditEndDate = auditEndDate,
                AuditActiveStatus = auditActiveStatus,
                AccountID = accountId,
                SiteID = siteId,
                AuditGroupID = auditGroupId,
                AuditID = auditId,
                AssignedUserID = assignedUserId,
                MaxRecords = tMaxRecords
            };

            var tResult = await mSiteAuditService.GetAuditSiteAudits_Dashboard_ADONET(filter);
            return Ok(tResult);
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error retrieving site audits. Error={ErrorMessage}", ex.Message);

            return StatusCode(500, new
            {
                message = "Internal server error while retrieving audits",
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
    }

    [HttpGet("GetSiteAuditsPaged/{tSkip:int}/{tTake:int}")]
    [HttpGet("GetSiteAuditsPagedAsync/{tSkip:int}/{tTake:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetSiteAuditsPaged(
        int tSkip,
        int tTake,
        [FromQuery] bool? isComplete = null,
        [FromQuery] DateTime? auditStartDate = null,
        [FromQuery] DateTime? auditEndDate = null,
        [FromQuery] int? daysBack = null,
        [FromQuery] int? accountId = null,
        [FromQuery] int? siteId = null,
        [FromQuery] int? auditGroupId = null,
        [FromQuery] int? auditId = null,
        [FromQuery] int? assignedUserId = null)
    {
        if (tSkip < 0)
            return BadRequest("skip must be greater than or equal to zero.");

        if (tTake <= 0)
            tTake = 10;

        const int tMaxPageSize = 500;
        if (tTake > tMaxPageSize)
            tTake = tMaxPageSize;

        int tPageIndex = tSkip / tTake;
        int tPageNumber = tPageIndex + 1;

        var filter = new SiteAuditFilterCriteria
        {
            IsComplete = isComplete,
            AuditStartDate = auditStartDate,
            AuditEndDate = auditEndDate,
            NumberOfAuditDays = daysBack,
            AccountID = accountId,
            SiteID = siteId,
            AuditGroupID = auditGroupId,
            AuditID = auditId,
            AssignedUserID = assignedUserId
        };

        try
        {
            var tPagedResult = await mSiteAuditService
                .GetSiteAuditsPaged_ADONET(filter, tSkip, tTake)
                .ConfigureAwait(false);

            if (!tPagedResult.IsSuccess)
            {
                return StatusCode(500, new
                {
                    message = tPagedResult.Message ?? "Failed to retrieve paged site audits.",
                    error = tPagedResult.ErrorMessage,
                    timestamp = DateTime.Now
                });
            }

            var tRows = tPagedResult.Value.Rows;
            var tTotalCount = tPagedResult.Value.TotalCount;

            return Ok(new
            {
                result = tRows,
                count = tTotalCount
            });
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error retrieving paged site audits. Skip={Skip}, Take={Take}", tSkip, tTake);
            return StatusCode(500, new
            {
                message = "Internal server error while retrieving paged site audits",
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
    }

    [HttpGet("GetSiteAuditList")]
    [HttpGet("GetSiteAuditListAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetSiteAuditList(
        [FromQuery] bool? isComplete = null,
        [FromQuery] DateTime? auditStartDate = null,
        [FromQuery] DateTime? auditEndDate = null,
        [FromQuery] int? maxRecords = null,
        [FromQuery] bool? auditActiveStatus = null,
        [FromQuery] int? accountId = null,
        [FromQuery] int? siteId = null,
        [FromQuery] int? auditGroupId = null,
        [FromQuery] int? auditId = null,
        [FromQuery] int? assignedUserId = null)
    {
        int tMaxRecords = maxRecords ?? mDashboardFilterDefaults.MaxRecords;

        if (auditStartDate is null)
        {
            auditStartDate = DateTime.Now.AddDays(-mDashboardFilterDefaults.NumberOfAuditDays);
            auditStartDate = new DateTime(auditStartDate.Value.Year, auditStartDate.Value.Month, 1);
        }

        if (auditEndDate is null)
        {
            var now = DateTime.Now;
            auditEndDate = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));
        }

        var filter = new SiteAuditFilterCriteria
        {
            IsComplete = isComplete,
            AuditStartDate = auditStartDate,
            AuditEndDate = auditEndDate,
            AuditActiveStatus = auditActiveStatus,
            AccountID = accountId,
            SiteID = siteId,
            AuditGroupID = auditGroupId,
            AuditID = auditId,
            AssignedUserID = assignedUserId,
            MaxRecords = tMaxRecords
        };

        try
        {
            var tResult = await mSiteAuditService.GetSiteAuditList_ADONET(filter).ConfigureAwait(false);
            return Ok(tResult);
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error retrieving site audit list.");
            return StatusCode(500, new
            {
                message = "Internal server error while retrieving site audit list",
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
    }

    [HttpGet("GetSiteAuditsFilteredPaged/{tSkip:int}/{tTake:int}")]
    [HttpGet("GetSiteAuditsFilteredPagedAsync/{tSkip:int}/{tTake:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetSiteAuditsFilteredPaged(
        int tSkip,
        int tTake,
        [FromQuery] bool? isComplete = null,
        [FromQuery] DateTime? auditStartDate = null,
        [FromQuery] DateTime? auditEndDate = null,
        [FromQuery] int? daysBack = null,
        [FromQuery] int? accountId = null,
        [FromQuery] int? siteId = null,
        [FromQuery] int? auditGroupId = null,
        [FromQuery] int? auditId = null,
        [FromQuery] int? assignedUserId = null)
    {
        if (tSkip < 0)
            return BadRequest("skip must be greater than or equal to zero.");

        if (tTake <= 0)
            tTake = 10;

        const int tMaxPageSize = 500;
        if (tTake > tMaxPageSize)
            tTake = tMaxPageSize;

        var filter = new SiteAuditFilterCriteria
        {
            IsComplete = isComplete,
            AuditStartDate = auditStartDate,
            AuditEndDate = auditEndDate,
            NumberOfAuditDays = daysBack,
            AccountID = accountId,
            SiteID = siteId,
            AuditGroupID = auditGroupId,
            AuditID = auditId,
            AssignedUserID = assignedUserId
        };

        try
        {
            var tPagedResult = await mSiteAuditService
                .GetSiteAuditsFilteredPaged_ADONET(filter, tSkip, tTake)
                .ConfigureAwait(false);

            if (!tPagedResult.IsSuccess)
            {
                return StatusCode(500, new
                {
                    message = tPagedResult.Message ?? "Failed to retrieve paged site audit list.",
                    error = tPagedResult.ErrorMessage,
                    timestamp = DateTime.Now
                });
            }

            return Ok(new
            {
                result = tPagedResult.Value.Rows,
                count = tPagedResult.Value.TotalCount
            });
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error retrieving paged site audit list. Skip={Skip}, Take={Take}", tSkip, tTake);
            return StatusCode(500, new
            {
                message = "Internal server error while retrieving paged site audit list",
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
    }

    #region Helper Methods

    /// <summary>
    /// Gets the current authenticated username from the JWT token or identity.
    /// </summary>
    /// <returns>The username or "System" if not authenticated</returns>
    private string GetCurrentUsername()
    {
        return User?.Identity?.Name ?? "System";
    }

    private static SiteAuditResponse BuildSiteAuditResponse(SiteAudit entity, int siteAuditId)
    {
        return new SiteAuditResponse
        {
            SiteAuditID = siteAuditId,
            AccountID = entity.AccountID,
            SiteID = entity.SiteID,
            AuditID = entity.AuditID,
            AuditScore = entity.AuditScore,
            AuditPercentage = entity.AuditPercentage,
            AuditPassmark = entity.AuditPassmark,
            AuditRefNo = entity.AuditRefNo,
            AssignedUserID = entity.AssignedUserID,
            GeoLocationID = entity.GeoLocationID,
            OriginalDateDue = entity.OriginalDateDue,
            DateDue = entity.DateDue,
            AuditStartDate = entity.AuditStartDate,
            AuditEndDate = entity.AuditEndDate,
            IsComplete = entity.IsComplete,
            DateComplete = entity.DateComplete,
            IsScheduled = entity.IsScheduled,
            AuditApproved = entity.AuditApproved,
            ApprovedBy = entity.ApprovedBy,
            ApprovedDate = entity.ApprovedDate,
            IsAuditReportSent = entity.IsAuditReportSent,
            Published = entity.Published,
            PublishBy = entity.PublishBy,
            PublishDate = entity.PublishDate,
            PublishURL = entity.PublishURL,
            SpecialInstructions = entity.SpecialInstructions,
            AuditComments = entity.AuditComments,
            ActionsNotRequired = entity.ActionsNotRequired,
            CommentsNotRequired = entity.CommentsNotRequired,
            LaboratoryID = entity.LaboratoryID,
            IncidentsLogged = entity.IncidentsLogged,
            LastUpdated = entity.LastUpdated,
            UpdatedBy = entity.UpdatedBy,
            IsExpired = entity.IsExpired,
            Active = entity.Active
        };
    }
    #endregion
}