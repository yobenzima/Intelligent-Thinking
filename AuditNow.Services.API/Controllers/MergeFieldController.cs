using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.MergeFields;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/mergefield")]
[ApiController]
public class MergeFieldController : ControllerBase
{
    private readonly IEntityService<MergeField> mMergeFieldService;
    private readonly ILogger<MergeFieldController> mLogger;
    private readonly IValidator<CreateMergeFieldRequest> mCreateMergeFieldRequestValidator;
    private readonly IValidator<UpdateMergeFieldRequest> mUpdateMergeFieldRequestValidator;

    public MergeFieldController(
        IEntityService<MergeField> mergeFieldService,
        ILogger<MergeFieldController> logger,
        IValidator<CreateMergeFieldRequest> createMergeFieldRequestValidator,
        IValidator<UpdateMergeFieldRequest> updateMergeFieldRequestValidator)
    {
        mMergeFieldService = mergeFieldService;
        mLogger = logger;
        mCreateMergeFieldRequestValidator = createMergeFieldRequestValidator;
        mUpdateMergeFieldRequestValidator = updateMergeFieldRequestValidator;
    }

    [HttpGet("GetAllMergeFields")]
    public IActionResult GetAllMergeFields()
    {
        var tMergeFields = mMergeFieldService.GetAll();
        return Ok(tMergeFields);
    }

    // GET api/auditapi/GetMergeFieldsPaged?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetMergeFieldsPaged/{skip:int?}/{take:int?}")]
    public IActionResult GetMergeFieldsPaged(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<MergeField> tPaged;

        if(!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = mMergeFieldService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        else if(active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = mMergeFieldService.GetPaged(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = mMergeFieldService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<MergeField>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    // GET api/auditapi/GetMergeFieldsPagedAsync?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetMergeFieldsPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetMergeFieldsPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<MergeField> tPaged;

        if(!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = await mMergeFieldService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        else if(active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = await mMergeFieldService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = await mMergeFieldService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<MergeField>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [HttpGet("GetAllMergeFieldsAsync")]
    public async Task<IActionResult> GetAllMergeFieldsAsyc()
    {
        var tMergeFields = await mMergeFieldService.GetAllAsync();
        return Ok(tMergeFields);
    }

    [HttpGet("GetMergeFieldById")]
    public IActionResult GetMergeFieldById(int id)
    {
        var tAudit = mMergeFieldService.GetById(id);
        return Ok(tAudit);
    }

    [HttpGet("GetMergeFieldByIdAsync")]
    public async Task<IActionResult> GetMergeFieldByIdAsync(int id)
    {
        var tAudit = await mMergeFieldService.GetByIdAsync(id);
        return Ok(tAudit);
    }

    [Authorize]
    [HttpPost("InsertMergeFieldAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> InsertMergeFieldAsync([FromBody] CreateMergeFieldRequest request)
    {
        mLogger.LogInformation("Creating new MergeField: {Name}", request?.MergeFieldName);

        if(request is null)
        {
            mLogger.LogWarning("InsertMergeFieldAsync received null request!");
            return BadRequest(new
            {
                success = false,
                message = "Invalid data received"
            });
        }

        try
        {
            // Validate CreateMergeFieldRequest directly
            var tValidationResult = await mCreateMergeFieldRequestValidator.ValidateAsync(request);

            if(!tValidationResult.IsValid)
            {
                // Extract validation errors grouped by property
                var validationErrors = tValidationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                var tErrorMessage = string.Join("; ", tValidationResult.Errors.Select(e => e.ErrorMessage));

                mLogger.LogWarning("InsertMergeFieldAsync validation failed: {Errors}",
                    System.Text.Json.JsonSerializer.Serialize(validationErrors));

                return BadRequest(new
                {
                    success = false,
                    message = $"Validation failed: {tErrorMessage}",
                    errors = validationErrors
                });
            }

            var tMergeField = new MergeField
            {
                MergeFieldName = request.MergeFieldName,
                Table = request.Table,
                Field = request.Field,
                Query = request.Query,
                LastUpdated = DateTime.Now,
                Active = true,
            };

            var tResult = await mMergeFieldService.InsertAsync(tMergeField);
            return Ok(tResult);
        }
        catch(Exception ex)
        {
            mLogger.LogError(ex, "Error creating merge field: {Name}", request.MergeFieldName);
            return StatusCode(StatusCodes.Status500InternalServerError, BadRequest(ex.Message));
        }
    }

    [Authorize]
    [HttpPatch("PatchMergeField/{id}")]
    [HttpPut("UpdateMergeField/{id}")] // Alternative route for PUT semantics
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PatchMergeField(int id, [FromBody] UpdateMergeFieldRequest request)
    {
        mLogger.LogInformation("Updating MergeField ID: {Id} by user: {User}", id, GetCurrentUsername());

        if(request is null)
        {
            mLogger.LogWarning("PatchMergeField received null request");
            return BadRequest(new
            {
                success = false,
                message = "Invalid data received"
            });
        }

        // Verify URL ID matches request ID
        if(id != request.MergeFieldID)
        {
            mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.MergeFieldID);
            return BadRequest(new
            {
                success = false,
                message = "ID in URL does not match ID in request body"
            });
        }

        try
        {
            // Check if the merge field exists
            var tExistingMergeField = await mMergeFieldService.GetByIdAsync(id);

            if(tExistingMergeField is null)
            {
                mLogger.LogWarning("MergeField with ID {Id} not found", id);
                return NotFound(new
                {
                    success = false,
                    message = $"MergeField with ID {id} not found."
                });
            }

            // Validate UpdateMergeFieldRequest directly
            var tValidationResult = await mUpdateMergeFieldRequestValidator.ValidateAsync(request);

            if(!tValidationResult.IsValid)
            {
                // Extract validation errors grouped by property
                var validationErrors = tValidationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                var tErrorMessage = string.Join("; ", tValidationResult.Errors.Select(e => e.ErrorMessage));

                mLogger.LogWarning("PatchMergeField validation failed for ID {Id}: {Errors}",
                    id, System.Text.Json.JsonSerializer.Serialize(validationErrors));

                return BadRequest(new
                {
                    success = false,
                    message = $"Validation failed: {tErrorMessage}",
                    errors = validationErrors
                });
            }

            var tMergeField = new MergeField
            {
                MergeFieldID = id, // Ensure ID is set from URL, not request body
                MergeFieldName = request.MergeFieldName,
                Table = request.Table,
                Field = request.Field,
                Query = request.Query,
                LastUpdated = DateTime.Now,
                Active = request.Active,
            };

            var tResult = await mMergeFieldService.UpdateAsync(id, tMergeField);
            if(tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully updated MergeField with ID: {Id}", id);
                return Ok(new
                {
                    success = true,
                    mergeFieldId = tResult.Value,
                    message = "MergeField updated successfully"
                });
            }
            else
            {
                mLogger.LogWarning($"Failed to update MergeField with ID: {id}, Name: {request.MergeFieldName}");
                return BadRequest(new
                {
                    success = false,
                    message = $"Failed to update MergeField: {request.MergeFieldName}",
                    errors = $"Error: {tResult.ErrorMessage ?? "Unknown error"}"
                });
            }

        }
        catch(Exception ex)
        {
            mLogger.LogError(ex, "Error updating merge field with ID: {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                success = false,
                message = $"An error occurred while updating the merge field: {ex.Message}",
                error = ex.Message
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteMergeFieldAsync/{id}")]
    public async Task<IActionResult> DeleteMergeFieldAsync(int id)
    {
        try
        {
            // Check if the merge field exists
            var tMergeField = await mMergeFieldService.GetByIdAsync(id);

            if(tMergeField == null)
            {
                mLogger.LogWarning("MergeField with ID {Id} not found", id);
                return NotFound(new { message = $"MergeField with ID {id} not found." });
            }

            // Perform the delete operation
            var tResult = await mMergeFieldService.DeleteAsync(tMergeField);

            if(tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully deleted merge field with ID {Id}", id);
                return Ok(new { message = "MergeField deleted successfully.", deletedId = id });
            }
            else
            {
                mLogger.LogWarning("Failed to delete merge field with ID {Id}. No rows affected.", id);
                return BadRequest(new { message = "Failed to delete merge field. No rows affected." });
            }
        }
        catch(Exception ex)
        {
            mLogger.LogError(ex, "Error deleting merge field with ID {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the merge field.", error = ex.Message });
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
    private async Task ExecuteUpdateCommandAsync(int id, MergeField command)
    {
        // Command handler logic - delegates to the service layer
        await mMergeFieldService.UpdateAsync(id, command);
    }
    #endregion
}