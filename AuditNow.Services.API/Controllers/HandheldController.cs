using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Handhelds;
using AuditNow.Services.API.Helpers;
using AuditNow.Services.Dropdowns;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/handheld")]
[ApiController]
public class HandheldController : ControllerBase
{
    private readonly IEntityService<Handheld> mHandheldService;
    private readonly ILogger<HandheldController> mLogger;
    private readonly IValidator<CreateHandheldRequest> mCreateHandheldValidator;
    private readonly IValidator<UpdateHandheldRequest> mUpdateHandheldValidator;
    private readonly DropdownHelperService mDropdownHelperService;

    public HandheldController(
        IEntityService<Handheld> handheldService,
        ILogger<HandheldController> logger,
        IValidator<CreateHandheldRequest> createHandheldValidator,
        IValidator<UpdateHandheldRequest> updateHandheldValidator,
        DropdownHelperService dropdownHelperService)
    {
        mHandheldService = handheldService;
        mLogger = logger;
        mCreateHandheldValidator = createHandheldValidator;
        mUpdateHandheldValidator = updateHandheldValidator;
        mDropdownHelperService = dropdownHelperService;
    }

    [HttpGet("GetAllHandhelds")]
    public IActionResult GetAllHandhelds()
    {
        var tHandhelds = mHandheldService.GetAll();
        return Ok(tHandhelds);
    }

    // GET api/auditapi/GetHandheldsPaged?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetHandheldsPaged/{skip:int?}/{take:int?}")]
    public IActionResult GetHandheldsPaged(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<Handheld> tPaged;

        if (!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = mHandheldService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = mHandheldService.GetPaged(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = mHandheldService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<Handheld>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    // GET api/auditapi/GetHandheldsPagedAsync?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetHandheldsPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetHandheldsPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<Handheld> tPaged;

        if (!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = await mHandheldService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = await mHandheldService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = await mHandheldService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<Handheld>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [HttpGet("GetAllHandheldsAsync")]
    public async Task<IActionResult> GetAllHandheldsAsyc()
    {
        var tHandhelds = await mHandheldService.GetAllAsync();
        return Ok(tHandhelds);
    }

    [HttpGet("GetHandheldById")]
    public IActionResult GetHandheldById(int id)
    {
        var tAudit = mHandheldService.GetById(id);
        return Ok(tAudit);
    }

    [HttpGet("GetHandheldByIdAsync")]
    public async Task<IActionResult> GetHandheldByIdAsync(int id)
    {
        var tAudit = await mHandheldService.GetByIdAsync(id);
        return Ok(tAudit);
    }

    [HttpGet("GetHandheldsForComboAsync")]
    public async Task<IActionResult> GetHandheldsForComboAsync()
    {
        var tHandhelds = await mDropdownHelperService.GetHandheldsForComboAsync();
        return Ok(tHandhelds);
    }

    [Authorize]
    [HttpPost("InsertHandheldAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> InsertHandheldAsync([FromBody] CreateHandheldRequest request)
    {
        mLogger.LogInformation("Creating new Handheld: {Name}", request?.HandheldName);

        if (request is null)
        {
            mLogger.LogWarning("InsertHandheldAsync received null request!");
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Create request payload was null."));
        }

        try
        {
            // Validate CreateHandheldRequest directly
            var tValidationResult = await mCreateHandheldValidator.ValidateAsync(request);

            if (!tValidationResult.IsValid)
            {
                mLogger.LogWarning("InsertHandheldAsync validation failed for {Name}", request.HandheldName);
                return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
            }

            var tHandheld = new Handheld
            {
                HandheldName = request.HandheldName,
                SQLUser = request.SQLUser,
                SQLPassword = request.SQLPassword,
                ConfigFile = request.ConfigFile,
                ConfigTimestamp = request.ConfigTimestamp,
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
                Active = true,
            };

            var tResult = await mHandheldService.InsertAsync(tHandheld);
            if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                tResult = this.SuccessResult(tResult.Value, "Handheld created successfully.");

            return this.ToActionResult(tResult);
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error creating handheld: {Name}", request.HandheldName);
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while creating handheld.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize]
    [HttpPatch("PatchHandheld/{id}")]
    [HttpPut("UpdateHandheld/{id}")] // Alternative route for PUT semantics
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PatchHandheld(int id, [FromBody] UpdateHandheldRequest request)
    {
        mLogger.LogInformation("Updating Handheld ID: {Id} by user: {User}", id, GetCurrentUsername());

        if (request is null)
        {
            mLogger.LogWarning("PatchHandheld received null request");
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Update request payload was null."));
        }

        // Verify URL ID matches request ID
        if (id != request.HandheldID)
        {
            mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.HandheldID);
            return this.ToActionResult(this.FailureResult<int>(
                "ID in URL does not match ID in request body.",
                ErrorCodes.IDMismatch,
                $"URL id '{id}' does not match payload id '{request.HandheldID}'."));
        }

        try
        {
            // Check if the handheld exists
            var tExistingHandheld = await mHandheldService.GetByIdAsync(id);

            if (tExistingHandheld is null)
            {
                mLogger.LogWarning("Handheld with ID {Id} not found", id);
                return this.ToActionResult(this.FailureResult<int>(
                    $"Handheld with ID {id} not found.",
                    ErrorCodes.NotFound));
            }

            // Validate UpdateHandheldRequest directly
            var tValidationResult = await mUpdateHandheldValidator.ValidateAsync(request);

            if (!tValidationResult.IsValid)
            {
                mLogger.LogWarning("PatchHandheld validation failed for ID {Id}", id);
                return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
            }

            var tHandheld = new Handheld
            {
                HandheldID = id, // Ensure ID is set from URL, not request body
                HandheldName = request.HandheldName,
                SQLUser = request.SQLUser,
                SQLPassword = request.SQLPassword,
                ConfigFile = request.ConfigFile,
                ConfigTimestamp = request.ConfigTimestamp,
                Active = request.Active,
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
            };

            var tResult = await mHandheldService.UpdateAsync(id, tHandheld);
            if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                tResult = this.SuccessResult(tResult.Value, "Handheld updated successfully.");

            return this.ToActionResult(tResult);
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error updating handheld with ID: {Id}", id);
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while updating handheld.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteHandheldAsync/{id}")]
    public async Task<IActionResult> DeleteHandheldAsync(int id)
    {
        try
        {
            // Check if the handheld exists
            var tHandheld = await mHandheldService.GetByIdAsync(id);

            if (tHandheld == null)
            {
                mLogger.LogWarning("Handheld with ID {Id} not found", id);
                return NotFound(new { message = $"Handheld with ID {id} not found." });
            }

            // Perform the delete operation
            var tResult = await mHandheldService.DeleteAsync(tHandheld);

            if (tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully deleted handheld with ID {Id}", id);
                return Ok(new { message = "Handheld deleted successfully.", deletedId = id });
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
    private async Task ExecuteUpdateCommandAsync(int id, Handheld command)
    {
        // Command handler logic - delegates to the service layer
        await mHandheldService.UpdateAsync(id, command);
    }
    #endregion
}
