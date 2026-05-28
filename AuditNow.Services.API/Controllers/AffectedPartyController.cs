using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.AffectedParties;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/affectedparty")]
[ApiController]
public class AffectedPartyController : ControllerBase
{
    private readonly IEntityService<AffectedParty> mAffectedPartyService;
    private readonly ILogger<AffectedPartyController> mLogger;
    private readonly IValidator<CreateAffectedPartyRequest> mCreateAffectedPartyValidator;
    private readonly IValidator<UpdateAffectedPartyRequest> mUpdateAffectedPartyValidator;

    public AffectedPartyController(
        IEntityService<AffectedParty> handheldService,
        ILogger<AffectedPartyController> logger,
        IValidator<CreateAffectedPartyRequest> createAffectedPartyValidator,
        IValidator<UpdateAffectedPartyRequest> updateAffectedPartyValidator)
    {
        mAffectedPartyService = handheldService;
        mLogger = logger;
        mCreateAffectedPartyValidator = createAffectedPartyValidator;
        mUpdateAffectedPartyValidator = updateAffectedPartyValidator;
    }

    [HttpGet("GetAllAffectedParties")]
    public IActionResult GetAllAffectedParties()
    {
        var tAffectedParties = mAffectedPartyService.GetAll();
        return Ok(tAffectedParties);
    }

    // GET api/affectedparty/GetAffectedPartiesPaged?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetAffectedPartiesPaged/{skip:int?}/{take:int?}")]
    public IActionResult GetAffectedPartiesPaged(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<AffectedParty> tPaged;

        if (!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = mAffectedPartyService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = mAffectedPartyService.GetPaged(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = mAffectedPartyService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<AffectedParty>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    // GET api/affectedparty/GetAffectedPartiesPagedAsync?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetAffectedPartiesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetAffectedPartiesPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<AffectedParty> tPaged;

        if (!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = await mAffectedPartyService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = await mAffectedPartyService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = await mAffectedPartyService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<AffectedParty>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [HttpGet("GetAllAffectedPartiesAsync")]
    public async Task<IActionResult> GetAllAffectedPartiesAsyc()
    {
        var tAffectedParties = await mAffectedPartyService.GetAllAsync();
        return Ok(tAffectedParties);
    }

    [HttpGet("GetAffectedPartyById")]
    public IActionResult GetAffectedPartyById(int id)
    {
        var tAudit = mAffectedPartyService.GetById(id);
        return Ok(tAudit);
    }

    [HttpGet("GetAffectedPartyByIdAsync")]
    public async Task<IActionResult> GetAffectedPartyByIdAsync(int id)
    {
        var tAudit = await mAffectedPartyService.GetByIdAsync(id);
        return Ok(tAudit);
    }


    [Authorize]
    [HttpPost("InsertAffectedPartyAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> InsertAffectedPartyAsync([FromBody] CreateAffectedPartyRequest request)
    {
        mLogger.LogInformation("Creating new AffectedParty: {Name}", request?.AffectedPartyName);

        if (request is null)
        {
            mLogger.LogWarning("InsertAffectedPartyAsync received null request!");
            var tNullResult = Result<int>.Failure(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Create request payload was null.",
                httpStatus: StatusCodes.Status400BadRequest,
                traceId: HttpContext.TraceIdentifier);

            return BadRequest(tNullResult);
        }

        try
        {
            // Validate CreateAffectedPartyRequest directly
            var tValidationResult = await mCreateAffectedPartyValidator.ValidateAsync(request);

            if (!tValidationResult.IsValid)
            {
                // Extract validation errors grouped by property
                var validationErrors = tValidationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                var tErrorMessage = string.Join("; ", tValidationResult.Errors.Select(e => e.ErrorMessage));

                mLogger.LogWarning("InsertAffectedPartyAsync validation failed: {Errors}",
                    System.Text.Json.JsonSerializer.Serialize(validationErrors));

                var tValidationFailure = Result<int>.Failure(
                    "Validation failed.",
                    ErrorCodes.ValidationError,
                    tErrorMessage,
                    validationErrors,
                    StatusCodes.Status400BadRequest,
                    HttpContext.TraceIdentifier);

                return BadRequest(tValidationFailure);
            }

            var tAffectedParty = new AffectedParty
            {
                AffectedPartyName = request.AffectedPartyName,
                Comments = request.Comments,
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
                Active = true,
            };

            var tResult = await mAffectedPartyService.InsertAsync(tAffectedParty);
            return ToActionResult(tResult);
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error creating handheld: {Name}", request.AffectedPartyName);
            var tFailure = Result<int>.Failure(
                "An unexpected error occurred while creating affected party.",
                ErrorCodes.InternalError,
                ex.Message,
                httpStatus: StatusCodes.Status500InternalServerError,
                traceId: HttpContext.TraceIdentifier);

            return StatusCode(StatusCodes.Status500InternalServerError, tFailure);
        }
    }

    [Authorize]
    [HttpPatch("PatchAffectedParty/{id}")]
    [HttpPut("UpdateAffectedParty/{id}")] // Alternative route for PUT semantics
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PatchAffectedParty(int id, [FromBody] UpdateAffectedPartyRequest request)
    {
        mLogger.LogInformation("Updating AffectedParty ID: {Id} by user: {User}", id, GetCurrentUsername());

        if (request is null)
        {
            mLogger.LogWarning("PatchAffectedParty received null request");
            var tNullResult = Result<int>.Failure(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Update request payload was null.",
                httpStatus: StatusCodes.Status400BadRequest,
                traceId: HttpContext.TraceIdentifier);

            return BadRequest(tNullResult);
        }

        // Verify URL ID matches request ID
        if (id != request.AffectedPartyID)
        {
            mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.AffectedPartyID);
            var tMismatchResult = Result<int>.Failure(
                "ID in URL does not match ID in request body.",
                ErrorCodes.IDMismatch,
                $"URL id '{id}' does not match payload id '{request.AffectedPartyID}'.",
                httpStatus: StatusCodes.Status400BadRequest,
                traceId: HttpContext.TraceIdentifier);

            return BadRequest(tMismatchResult);
        }

        try
        {
            // Check if the handheld exists
            var tExistingAffectedParty = await mAffectedPartyService.GetByIdAsync(id);

            if (tExistingAffectedParty is null)
            {
                mLogger.LogWarning("AffectedParty with ID {Id} not found", id);
                var tNotFoundResult = Result<int>.Failure(
                    $"AffectedParty with ID {id} not found.",
                    ErrorCodes.NotFound,
                    httpStatus: StatusCodes.Status404NotFound,
                    traceId: HttpContext.TraceIdentifier);

                return NotFound(tNotFoundResult);
            }

            // Validate UpdateAffectedPartyRequest directly
            var tValidationResult = await mUpdateAffectedPartyValidator.ValidateAsync(request);

            if (!tValidationResult.IsValid)
            {
                // Extract validation errors grouped by property
                var validationErrors = tValidationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                var tErrorMessage = string.Join("; ", tValidationResult.Errors.Select(e => e.ErrorMessage));

                mLogger.LogWarning("PatchAffectedParty validation failed for ID {Id}: {Errors}",
                    id, System.Text.Json.JsonSerializer.Serialize(validationErrors));

                var tValidationFailure = Result<int>.Failure(
                    "Validation failed.",
                    ErrorCodes.ValidationError,
                    tErrorMessage,
                    validationErrors,
                    StatusCodes.Status400BadRequest,
                    HttpContext.TraceIdentifier);

                return BadRequest(tValidationFailure);
            }

            var tAffectedParty = new AffectedParty
            {
                AffectedPartyID = id, // Ensure ID is set from URL, not request body
                AffectedPartyName = request.AffectedPartyName,
                Comments = request.Comments,
                Active = request.Active,
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
            };

            var tResult = await mAffectedPartyService.UpdateAsync(id, tAffectedParty);
            if (tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully updated AffectedParty with ID: {Id}", id);
                var tSuccessResult = Result<int>.Success(
                    id,
                    tResult.Message ?? "AffectedParty updated successfully.",
                    StatusCodes.Status200OK,
                    HttpContext.TraceIdentifier);

                return Ok(tSuccessResult);
            }

            mLogger.LogWarning("Failed to update AffectedParty with ID: {Id}, Name: {Name}", id, request.AffectedPartyName);
            var tFailureResult = Result<int>.Failure(
                tResult.Message ?? $"Failed to update AffectedParty: {request.AffectedPartyName}",
                tResult.ErrorCode,
                tResult.ErrorMessage,
                tResult.ValidationErrors,
                GetStatusCodeFromError(tResult.ErrorCode),
                HttpContext.TraceIdentifier);

            return StatusCode(tFailureResult.HttpStatus ?? StatusCodes.Status400BadRequest, tFailureResult);

        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error updating handheld with ID: {Id}", id);
            var tFailure = Result<int>.Failure(
                "An unexpected error occurred while updating affected party.",
                ErrorCodes.InternalError,
                ex.Message,
                httpStatus: StatusCodes.Status500InternalServerError,
                traceId: HttpContext.TraceIdentifier);

            return StatusCode(StatusCodes.Status500InternalServerError, tFailure);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteAffectedPartyAsync/{id}")]
    public async Task<IActionResult> DeleteAffectedPartyAsync(int id)
    {
        try
        {
            // Check if the handheld exists
            var tAffectedParty = await mAffectedPartyService.GetByIdAsync(id);

            if (tAffectedParty == null)
            {
                mLogger.LogWarning("AffectedParty with ID {Id} not found", id);
                return NotFound(new { message = $"AffectedParty with ID {id} not found." });
            }

            // Perform the delete operation
            var tResult = await mAffectedPartyService.DeleteAsync(tAffectedParty);

            if (tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully deleted handheld with ID {Id}", id);
                return Ok(new { message = "AffectedParty deleted successfully.", deletedId = id });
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

    private IActionResult ToActionResult(Result<int> result)
    {
        if (result.IsSuccess)
        {
            var tSuccess = Result<int>.Success(
                result.Value,
                result.Message,
                StatusCodes.Status200OK,
                HttpContext.TraceIdentifier);

            return Ok(tSuccess);
        }

        var tStatusCode = GetStatusCodeFromError(result.ErrorCode);
        var tFailure = Result<int>.Failure(
            result.Message ?? "Operation failed.",
            result.ErrorCode,
            result.ErrorMessage,
            result.ValidationErrors,
            tStatusCode,
            HttpContext.TraceIdentifier);

        return StatusCode(tStatusCode, tFailure);
    }

    private static int GetStatusCodeFromError(string? errorCode)
    {
        return errorCode switch
        {
            ErrorCodes.ValidationError => StatusCodes.Status400BadRequest,
            ErrorCodes.InvalidRequest => StatusCodes.Status400BadRequest,
            ErrorCodes.IDMismatch => StatusCodes.Status400BadRequest,
            ErrorCodes.NotFound => StatusCodes.Status404NotFound,
            ErrorCodes.DuplicateName => StatusCodes.Status409Conflict,
            ErrorCodes.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorCodes.Forbidden => StatusCodes.Status403Forbidden,
            ErrorCodes.DatabaseError => StatusCodes.Status500InternalServerError,
            ErrorCodes.DBUpdateError => StatusCodes.Status500InternalServerError,
            ErrorCodes.InsertFailed => StatusCodes.Status500InternalServerError,
            ErrorCodes.UpdateFailed => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest
        };
    }


    /// <summary>
    /// CQRS-lite: Executes the update command.
    /// In a full CQRS implementation, this would delegate to a command handler or mediator.
    /// </summary>
    private async Task ExecuteUpdateCommandAsync(int id, AffectedParty command)
    {
        // Command handler logic - delegates to the service layer
        await mAffectedPartyService.UpdateAsync(id, command);
    }
    #endregion
}
