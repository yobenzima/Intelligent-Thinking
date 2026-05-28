using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.CoverLetters;
using AuditNow.Services.API.Helpers;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/coverletter")]
[ApiController]
public class CoverLetterController : ControllerBase
{
    private readonly IEntityService<CoverLetter> mCoverLetterService;
    private readonly ILogger<CoverLetterController> mLogger;
    private readonly IValidator<CreateCoverLetterRequest> mCreateCoverLetterValidator;
    private readonly IValidator<UpdateCoverLetterRequest> mUpdateCoverLetterValidator;

    public CoverLetterController(
        IEntityService<CoverLetter> coverLetterService,
        ILogger<CoverLetterController> logger,
        IValidator<CreateCoverLetterRequest> createCoverLetterValidator,
        IValidator<UpdateCoverLetterRequest> updateCoverLetterValidator)
    {
        mCoverLetterService = coverLetterService;
        mLogger = logger;
        mCreateCoverLetterValidator = createCoverLetterValidator;
        mUpdateCoverLetterValidator = updateCoverLetterValidator;
    }

    [HttpGet("GetAllCoverLetters")]
    public IActionResult GetAllCoverLetters()
    {
        var tCoverLetters = mCoverLetterService.GetAll();
        return Ok(tCoverLetters);
    }

    // GET api/coverletter/GetCoverLettersPaged?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetCoverLettersPaged/{skip:int?}/{take:int?}")]
    public IActionResult GetCoverLettersPaged(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<CoverLetter> tPaged;

        if (!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = mCoverLetterService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = mCoverLetterService.GetPaged(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = mCoverLetterService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<CoverLetter>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    // GET api/coverletter/GetCoverLettersPagedAsync?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetCoverLettersPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetCoverLettersPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<CoverLetter> tPaged;

        if (!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = await mCoverLetterService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        else if (active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = await mCoverLetterService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = await mCoverLetterService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<CoverLetter>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [HttpGet("GetAllCoverLettersAsync")]
    public async Task<IActionResult> GetAllCoverLettersAsyc()
    {
        var tCoverLetters = await mCoverLetterService.GetAllAsync();
        return Ok(tCoverLetters);
    }

    [HttpGet("GetCoverLetterById")]
    public IActionResult GetCoverLetterById(int id)
    {
        var tAudit = mCoverLetterService.GetById(id);
        return Ok(tAudit);
    }

    [HttpGet("GetCoverLetterByIdAsync")]
    public async Task<IActionResult> GetCoverLetterByIdAsync(int id)
    {
        var tAudit = await mCoverLetterService.GetByIdAsync(id);
        return Ok(tAudit);
    }

    [Authorize]
    [HttpPost("InsertCoverLetterAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> InsertCoverLetterAsync([FromBody] CreateCoverLetterRequest request)
    {
        mLogger.LogInformation("Creating new CoverLetter: {Name}", request?.CoverLetterName);

        return await this.ExecuteWritePipelineAsync<CreateCoverLetterRequest, int>(
            request,
            mCreateCoverLetterValidator,
            async validatedRequest =>
            {
                var tCoverLetter = new CoverLetter
                {
                    CoverLetterName = validatedRequest.CoverLetterName,
                    CoverLetterText = validatedRequest.CoverLetterText,
                    UpdatedBy = GetCurrentUsername(),
                    LastUpdated = DateTime.Now,
                    Active = true,
                };

                return await mCoverLetterService.InsertAsync(tCoverLetter);
            },
            mLogger,
            "InsertCoverLetterAsync",
            "An unexpected error occurred while creating cover letter.");
    }

    [Authorize]
    [HttpPatch("PatchCoverLetter/{id}")]
    [HttpPut("UpdateCoverLetter/{id}")] // Alternative route for PUT semantics
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PatchCoverLetter(int id, [FromBody] UpdateCoverLetterRequest request)
    {
        mLogger.LogInformation("Updating CoverLetter ID: {Id} by user: {User}", id, GetCurrentUsername());

        if (request is null)
        {
            mLogger.LogWarning("PatchCoverLetter received null request");
            return this.ToActionResult(this.FailureResult<int>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                "Update request payload was null."));
        }

        // Verify URL ID matches request ID
        if (id != request.CoverLetterID)
        {
            mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.CoverLetterID);
            return this.ToActionResult(this.FailureResult<int>(
                "ID in URL does not match ID in request body.",
                ErrorCodes.IDMismatch,
                $"URL id '{id}' does not match payload id '{request.CoverLetterID}'."));
        }

        try
        {
            // Check if the cover letter exists
            var tExistingCoverLetter = await mCoverLetterService.GetByIdAsync(id);

            if (tExistingCoverLetter is null)
            {
                mLogger.LogWarning("CoverLetter with ID {Id} not found", id);
                return this.ToActionResult(this.FailureResult<int>(
                    $"CoverLetter with ID {id} not found.",
                    ErrorCodes.NotFound));
            }

            // Validate UpdateCoverLetterRequest directly
            var tValidationResult = await mUpdateCoverLetterValidator.ValidateAsync(request);

            if (!tValidationResult.IsValid)
            {
                mLogger.LogWarning("PatchCoverLetter validation failed for ID {Id}", id);
                return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
            }

            var tCoverLetter = new CoverLetter
            {
                CoverLetterID = id, // Ensure ID is set from URL, not request body
                CoverLetterName = request.CoverLetterName,
                CoverLetterText = request.CoverLetterText,
                Active = request.Active,
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
            };

            var tResult = await mCoverLetterService.UpdateAsync(id, tCoverLetter);
            if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                tResult = this.SuccessResult(tResult.Value, "CoverLetter updated successfully.");

            if (!tResult.IsSuccess)
                mLogger.LogWarning("Failed to update CoverLetter with ID: {Id}, Name: {Name}", id, request.CoverLetterName);

            return this.ToActionResult(tResult);

        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error updating cover letter with ID: {Id}", id);
            return this.ToActionResult(this.FailureResult<int>(
                "An unexpected error occurred while updating cover letter.",
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteCoverLetterAsync/{id}")]
    public async Task<IActionResult> DeleteCoverLetterAsync(int id)
    {
        try
        {
            // Check if the cover letter exists
            var tCoverLetter = await mCoverLetterService.GetByIdAsync(id);

            if (tCoverLetter == null)
            {
                mLogger.LogWarning("CoverLetter with ID {Id} not found", id);
                return NotFound(new { message = $"CoverLetter with ID {id} not found." });
            }

            // Perform the delete operation
            var tResult = await mCoverLetterService.DeleteAsync(tCoverLetter);

            if (tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully deleted cover letter with ID {Id}", id);
                return Ok(new { message = "CoverLetter deleted successfully.", deletedId = id });
            }
            else
            {
                mLogger.LogWarning("Failed to delete cover letter with ID {Id}. No rows affected.", id);
                return BadRequest(new { message = "Failed to delete cover letter. No rows affected." });
            }
        }
        catch (Exception ex)
        {
            mLogger.LogError(ex, "Error deleting cover letter with ID {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the cover letter.", error = ex.Message });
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
    private async Task ExecuteUpdateCommandAsync(int id, CoverLetter command)
    {
        // Command handler logic - delegates to the service layer
        await mCoverLetterService.UpdateAsync(id, command);
    }
    #endregion
}
