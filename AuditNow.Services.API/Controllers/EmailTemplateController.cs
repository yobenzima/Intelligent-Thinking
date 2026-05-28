using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.EmailTemplates;
using AuditNow.Services.API.Helpers;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/emailtemplate")]
[ApiController]
public class EmailTemplateController : ControllerBase
{
    private readonly IEntityService<EmailTemplate> mEmailTemplateService;
    private readonly ILogger<EmailTemplateController> mLogger;
    private readonly IValidator<CreateEmailTemplateRequest> mCreateEmailTemplateValidator;
    private readonly IValidator<UpdateEmailTemplateRequest> mUpdateEmailTemplateValidator;

    public EmailTemplateController(
        IEntityService<EmailTemplate> handheldService,
        ILogger<EmailTemplateController> logger,
        IValidator<CreateEmailTemplateRequest> createEmailTemplateValidator,
        IValidator<UpdateEmailTemplateRequest> updateEmailTemplateValidator)
    {
        mEmailTemplateService = handheldService;
        mLogger = logger;
        mCreateEmailTemplateValidator = createEmailTemplateValidator;
        mUpdateEmailTemplateValidator = updateEmailTemplateValidator;
    }

    [HttpGet("GetAllEmailTemplates")]
    public IActionResult GetAllEmailTemplates()
    {
        var tEmailTemplates = mEmailTemplateService.GetAll();
        return Ok(tEmailTemplates);
    }

    // GET api/auditapi/GetEmailTemplatesPaged?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetEmailTemplatesPaged/{skip:int?}/{take:int?}")]
    public IActionResult GetEmailTemplatesPaged(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<EmailTemplate> tPaged;

        if (!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = mEmailTemplateService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = mEmailTemplateService.GetPaged(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = mEmailTemplateService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<EmailTemplate>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    // GET api/auditapi/GetEmailTemplatesPagedAsync?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetEmailTemplatesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetEmailTemplatesPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<EmailTemplate> tPaged;

        if (!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = await mEmailTemplateService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = await mEmailTemplateService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = await mEmailTemplateService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<EmailTemplate>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [HttpGet("GetAllEmailTemplatesAsync")]
    public async Task<IActionResult> GetAllEmailTemplatesAsyc()
    {
        var tEmailTemplates = await mEmailTemplateService.GetAllAsync();
        return Ok(tEmailTemplates);
    }

    [HttpGet("GetEmailTemplateById")]
    public IActionResult GetEmailTemplateById(int id)
    {
        var tAudit = mEmailTemplateService.GetById(id);
        return Ok(tAudit);
    }

    [HttpGet("GetEmailTemplateByIdAsync")]
    public async Task<IActionResult> GetEmailTemplateByIdAsync(int id)
    {
        var tAudit = await mEmailTemplateService.GetByIdAsync(id);
        return Ok(tAudit);
    }

    [Authorize]
    [HttpPost("InsertEmailTemplateAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> InsertEmailTemplateAsync([FromBody] CreateEmailTemplateRequest request)
    {
        mLogger.LogInformation("Creating new EmailTemplate: {Name}", request?.EmailTemplateName);

        if (request is null)
        {
            mLogger.LogWarning("InsertEmailTemplateAsync received null request!");
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Create request payload was null."));
        }

        try
        {
            // Validate CreateEmailTemplateRequest directly
            var tValidationResult = await mCreateEmailTemplateValidator.ValidateAsync(request);

            if (!tValidationResult.IsValid)
            {
                mLogger.LogWarning("InsertEmailTemplateAsync validation failed for {Name}", request.EmailTemplateName);
                return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
            }

            var tEmailTemplate = new EmailTemplate
            {
                EmailTemplateName = request.EmailTemplateName,
                EmailTemplateSubject = request.EmailTemplateSubject,
                EmailTemplateText = request.EmailTemplateText,
                IsScheduledAuditor = request.IsScheduledAuditor,
                IsScheduledSite = request.IsScheduledSite,
                IsReScheduledSite = request.IsReScheduledSite,
                IsNotification = request.IsNotification,
                IsAuditReport = request.IsAuditReport,
                IsScheduledSamples = request.IsScheduledSamples,
                IsForgotPassword = request.IsForgotPassword,
                IsNewIncident = request.IsNewIncident,
                IsUpdateIncident = request.IsUpdateIncident,
                IsDeleteIncident = request.IsDeleteIncident,
                IsReassignedIncident = request.IsReassignedIncident,
                IsReactivatedIncident = request.IsReactivatedIncident,
                IsNewAction = request.IsNewAction,
                IsUpdateAction = request.IsUpdateAction,
                IsDeleteAction = request.IsDeleteAction,
                IsIncidentStatusNotification = request.IsIncidentStatusNotification,
                IsEscalation = request.IsEscalation,
                IsIncompleteAuditNotification = request.IsIncompleteAuditNotification,
                IsScheduledSurvey = request.IsScheduledSurvey,
                IsCompletedSurvey = request.IsCompletedSurvey,
                IsReminderSurvey = request.IsReminderSurvey,
                Active = true,
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
            };

            var tResult = await mEmailTemplateService.InsertAsync(tEmailTemplate);
            if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                tResult = this.SuccessResult(tResult.Value, "EmailTemplate created successfully.");

            return this.ToActionResult(tResult);
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error creating template type: {Name}", request.EmailTemplateName);
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while creating email template.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize]
    [HttpPatch("PatchEmailTemplate/{id}")]
    [HttpPut("UpdateEmailTemplate/{id}")] // Alternative route for PUT semantics
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PatchEmailTemplate(int id, [FromBody] UpdateEmailTemplateRequest request)
    {
        mLogger.LogInformation("Updating EmailTemplate ID: {Id} by user: {User}", id, GetCurrentUsername());

        if (request is null)
        {
            mLogger.LogWarning("PatchEmailTemplate received null request");
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Update request payload was null."));
        }

        // Verify URL ID matches request ID
        if (id != request.EmailTemplateID)
        {
            mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.EmailTemplateID);
            return this.ToActionResult(this.FailureResult<int>(
                "ID in URL does not match ID in request body.",
                ErrorCodes.IDMismatch,
                $"URL id '{id}' does not match payload id '{request.EmailTemplateID}'."));
        }

        try
        {
            // Check if the template type exists
            var tExistingEmailTemplate = await mEmailTemplateService.GetByIdAsync(id);

            if (tExistingEmailTemplate is null)
            {
                mLogger.LogWarning("EmailTemplate with ID {Id} not found", id);
                return this.ToActionResult(this.FailureResult<int>(
                    $"EmailTemplate with ID {id} not found.",
                    ErrorCodes.NotFound));
            }

            // Validate UpdateEmailTemplateRequest directly
            var tValidationResult = await mUpdateEmailTemplateValidator.ValidateAsync(request);

            if (!tValidationResult.IsValid)
            {
                mLogger.LogWarning("PatchEmailTemplate validation failed for ID {Id}", id);
                return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
            }

            var tEmailTemplate = new EmailTemplate
            {
                EmailTemplateID = id, // Ensure ID is set from URL, not request body
                EmailTemplateName = request.EmailTemplateName,
                EmailTemplateSubject = request.EmailTemplateSubject,
                EmailTemplateText = request.EmailTemplateText,
                IsScheduledAuditor = request.IsScheduledAuditor,
                IsScheduledSite = request.IsScheduledSite,
                IsReScheduledSite = request.IsReScheduledSite,
                IsNotification = request.IsNotification,
                IsAuditReport = request.IsAuditReport,
                IsScheduledSamples = request.IsScheduledSamples,
                IsForgotPassword = request.IsForgotPassword,
                IsNewIncident = request.IsNewIncident,
                IsUpdateIncident = request.IsUpdateIncident,
                IsDeleteIncident = request.IsDeleteIncident,
                IsReassignedIncident = request.IsReassignedIncident,
                IsReactivatedIncident = request.IsReactivatedIncident,
                IsNewAction = request.IsNewAction,
                IsUpdateAction = request.IsUpdateAction,
                IsDeleteAction = request.IsDeleteAction,
                IsIncidentStatusNotification = request.IsIncidentStatusNotification,
                IsEscalation = request.IsEscalation,
                IsIncompleteAuditNotification = request.IsIncompleteAuditNotification,
                IsScheduledSurvey = request.IsScheduledSurvey,
                IsCompletedSurvey = request.IsCompletedSurvey,
                IsReminderSurvey = request.IsReminderSurvey,
                Active = request.Active,
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
            };

            var tResult = await mEmailTemplateService.UpdateAsync(id, tEmailTemplate);
            if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                tResult = this.SuccessResult(tResult.Value, "EmailTemplate updated successfully.");

            if (!tResult.IsSuccess)
                mLogger.LogWarning("Failed to update EmailTemplate with ID: {Id}, Name: {Name}", id, request.EmailTemplateName);

            return this.ToActionResult(tResult);

        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error updating template type with ID: {Id}", id);
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while updating email template.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteEmailTemplateAsync/{id}")]
    public async Task<IActionResult> DeleteEmailTemplateAsync(int id)
    {
        try
        {
            // Check if the template type exists
            var tEmailTemplate = await mEmailTemplateService.GetByIdAsync(id);

            if (tEmailTemplate == null)
            {
                mLogger.LogWarning("EmailTemplate with ID {Id} not found", id);
                return NotFound(new { message = $"EmailTemplate with ID {id} not found." });
            }

            // Perform the delete operation
            var tResult = await mEmailTemplateService.DeleteAsync(tEmailTemplate);

            if (tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully deleted template type with ID {Id}", id);
                return Ok(new { message = "EmailTemplate deleted successfully.", deletedId = id });
            }
            else
            {
                mLogger.LogWarning("Failed to delete template type with ID {Id}. No rows affected.", id);
                return BadRequest(new { message = "Failed to delete template type. No rows affected." });
            }
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error deleting template type with ID {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the template type.", error = ex.Message });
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


    /// <summary>
    /// CQRS-lite: Executes the update command.
    /// In a full CQRS implementation, this would delegate to a command handler or mediator.
    /// </summary>
    private async Task ExecuteUpdateCommandAsync(int id, EmailTemplate command)
    {
        // Command handler logic - delegates to the service layer
        await mEmailTemplateService.UpdateAsync(id, command);
    }
    #endregion
}