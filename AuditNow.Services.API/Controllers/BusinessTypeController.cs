using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.BusinessTypes;
using AuditNow.Services.API.Helpers;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/businesstype")]
[ApiController]
public class BusinessTypeController : ControllerBase
{
    private readonly IEntityService<BusinessType> mBusinessTypeService;
    private readonly ILogger<BusinessTypeController> mLogger;
    private readonly IValidator<CreateBusinessTypeRequest> mCreateBusinessTypeValidator;
    private readonly IValidator<UpdateBusinessTypeRequest> mUpdateBusinessTypeValidator;

    public BusinessTypeController(
        IEntityService<BusinessType> businessTypeService,
        ILogger<BusinessTypeController> logger,
        IValidator<CreateBusinessTypeRequest> createBusinessTypeValidator,
        IValidator<UpdateBusinessTypeRequest> updateBusinessTypeValidator)
    {
        mBusinessTypeService = businessTypeService;
        mLogger = logger;
        mCreateBusinessTypeValidator = createBusinessTypeValidator;
        mUpdateBusinessTypeValidator = updateBusinessTypeValidator;
    }

    [HttpGet("GetAllBusinessTypes")]
    public IActionResult GetAllBusinessTypes()
    {
        var tBusinessTypes = mBusinessTypeService.GetAll();
        return Ok(tBusinessTypes);
    }

    // GET api/affectedparty/GetBusinessTypesPaged?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetBusinessTypesPaged/{skip:int?}/{take:int?}")]
    public IActionResult GetBusinessTypesPaged(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<BusinessType> tPaged;

        if (!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = mBusinessTypeService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = mBusinessTypeService.GetPaged(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = mBusinessTypeService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<BusinessType>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    // GET api/affectedparty/GetBusinessTypesPagedAsync?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetBusinessTypesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetBusinessTypesPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<BusinessType> tPaged;

        if (!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = await mBusinessTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = await mBusinessTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = await mBusinessTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<BusinessType>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [HttpGet("GetAllBusinessTypesAsync")]
    public async Task<IActionResult> GetAllBusinessTypesAsyc()
    {
        var tBusinessTypes = await mBusinessTypeService.GetAllAsync();
        return Ok(tBusinessTypes);
    }

    [HttpGet("GetBusinessTypeById")]
    public IActionResult GetBusinessTypeById(int id)
    {
        var tAudit = mBusinessTypeService.GetById(id);
        return Ok(tAudit);
    }

    [HttpGet("GetBusinessTypeByIdAsync")]
    public async Task<IActionResult> GetBusinessTypeByIdAsync(int id)
    {
        var tAudit = await mBusinessTypeService.GetByIdAsync(id);
        return Ok(tAudit);
    }

    [Authorize]
    [HttpPost("InsertBusinessTypeAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> InsertBusinessTypeAsync([FromBody] CreateBusinessTypeRequest request)
    {
        mLogger.LogInformation("Creating new BusinessType: {Name}", request?.BusinessTypeName);

        if (request is null)
        {
            mLogger.LogWarning("InsertBusinessTypeAsync received null request!");
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Create request payload was null."));
        }

        try
        {
            // Validate CreateBusinessTypeRequest directly
            var tValidationResult = await mCreateBusinessTypeValidator.ValidateAsync(request);

            if (!tValidationResult.IsValid)
            {
                mLogger.LogWarning("InsertBusinessTypeAsync validation failed for {Name}", request.BusinessTypeName);
                return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
            }

            var tBusinessType = new BusinessType
            {
                BusinessTypeName = request.BusinessTypeName,
                ParentBusinessTypeID = request.ParentBusinessTypeID,
                LogIncidents = request.LogIncidents,
                LogIncidentsClosed = request.LogIncidentsClosed,
                LogIncidentsByDepartment = request.LogIncidentsByDepartment,
                AutoApprove = request.AutoApprove,
                AutoMailAuditor = request.AutoMailAuditor,
                AutoMailAccountMain = request.AutoMailAccountMain,
                AutoMailSiteList = request.AutoMailSiteList,
                SiteScheduledNotification = request.SiteScheduledNotification,
                AuditIncompleteNotification = request.AuditIncompleteNotification,
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
                Active = true,
            };

            var tResult = await mBusinessTypeService.InsertAsync(tBusinessType);
            return this.ToActionResult(tResult);
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error creating handheld: {Name}", request.BusinessTypeName);
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while creating business type.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize]
    [HttpPatch("PatchBusinessType/{id}")]
    [HttpPut("UpdateBusinessType/{id}")] // Alternative route for PUT semantics
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PatchBusinessType(int id, [FromBody] UpdateBusinessTypeRequest request)
    {
        mLogger.LogInformation("Updating BusinessType ID: {Id} by user: {User}", id, GetCurrentUsername());

        if (request is null)
        {
            mLogger.LogWarning("PatchBusinessType received null request");
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Update request payload was null."));
        }

        // Verify URL ID matches request ID
        if (id != request.BusinessTypeID)
        {
            mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.BusinessTypeID);
            return this.ToActionResult(this.FailureResult<int>(
                "ID in URL does not match ID in request body.",
                ErrorCodes.IDMismatch,
                $"URL id '{id}' does not match payload id '{request.BusinessTypeID}'."));
        }

        try
        {
            // Check if the handheld exists
            var tExistingBusinessType = await mBusinessTypeService.GetByIdAsync(id);

            if (tExistingBusinessType is null)
            {
                mLogger.LogWarning("BusinessType with ID {Id} not found", id);
                return this.ToActionResult(this.FailureResult<int>(
                    $"BusinessType with ID {id} not found.",
                    ErrorCodes.NotFound));
            }

            // Validate UpdateBusinessTypeRequest directly
            var tValidationResult = await mUpdateBusinessTypeValidator.ValidateAsync(request);

            if (!tValidationResult.IsValid)
            {
                mLogger.LogWarning("PatchBusinessType validation failed for ID {Id}", id);
                return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
            }

            var tBusinessType = new BusinessType
            {
                BusinessTypeID = id, // Ensure ID is set from URL, not request body
                BusinessTypeName = request.BusinessTypeName,
                ParentBusinessTypeID = request.ParentBusinessTypeID,
                LogIncidents = request.LogIncidents,
                LogIncidentsClosed = request.LogIncidentsClosed,
                LogIncidentsByDepartment = request.LogIncidentsByDepartment,
                AutoApprove = request.AutoApprove,
                AutoMailAuditor = request.AutoMailAuditor,
                AutoMailAccountMain = request.AutoMailAccountMain,
                AutoMailSiteList = request.AutoMailSiteList,
                SiteScheduledNotification = request.SiteScheduledNotification,
                AuditIncompleteNotification = request.AuditIncompleteNotification,
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
                Active = request.Active,
            };

            var tResult = await mBusinessTypeService.UpdateAsync(id, tBusinessType);
            if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                tResult = this.SuccessResult(tResult.Value, "BusinessType updated successfully.");

            return this.ToActionResult(tResult);
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error updating handheld with ID: {Id}", id);
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while updating business type.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteBusinessTypeAsync/{id}")]
    public async Task<IActionResult> DeleteBusinessTypeAsync(int id)
    {
        try
        {
            // Check if the handheld exists
            var tBusinessType = await mBusinessTypeService.GetByIdAsync(id);

            if (tBusinessType == null)
            {
                mLogger.LogWarning("BusinessType with ID {Id} not found", id);
                return NotFound(new { message = $"BusinessType with ID {id} not found." });
            }

            // Perform the delete operation
            var tResult = await mBusinessTypeService.DeleteAsync(tBusinessType);

            if (tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully deleted handheld with ID {Id}", id);
                return Ok(new { message = "BusinessType deleted successfully.", deletedId = id });
            }
            else
            {
                mLogger.LogWarning("Failed to delete handheld with ID {Id}. No rows affected.", id);
                return BadRequest(new { message = "Failed to delete handheld. No rows affected." });
            }
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error deleting handheld with ID {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the handheld.", error = ex.Message });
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
    [Obsolete("This method is a placeholder for CQRS command handling and is not currently used. In a full CQRS implementation, this would delegate to a command handler or mediator.")]
    private async Task ExecuteUpdateCommandAsync(int id, BusinessType command)
    {
        // Command handler logic - delegates to the service layer
        await mBusinessTypeService.UpdateAsync(id, command);
    }
    #endregion
}