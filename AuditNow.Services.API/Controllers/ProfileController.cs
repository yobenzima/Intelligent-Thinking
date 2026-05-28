using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Profiles;
using AuditNow.Core.Validators.Profiles;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/languageprofile")]
[ApiController]
public class ProfileController : ControllerBase
{
    private readonly IEntityService<Profile> mProfileService;
    private readonly ILogger<ProfileController> mLogger;
    private readonly IValidator<CreateProfileRequest> mCreateProfileValidator;
    private readonly IValidator<UpdateProfileRequest> mUpdateProfileValidator;

    public ProfileController(
        IEntityService<Profile> handheldService,
        ILogger<ProfileController> logger,
        IValidator<CreateProfileRequest> createProfileValidator,
        IValidator<UpdateProfileRequest> updateProfileValidator)
    {
        mProfileService = handheldService;
        mLogger = logger;
        mCreateProfileValidator = createProfileValidator;
        mUpdateProfileValidator = updateProfileValidator;
    }

    [HttpGet("GetAllProfiles")]
    public IActionResult GetAllProfiles()
    {
        var tProfiles = mProfileService.GetAll();
        return Ok(tProfiles);
    }

    // GET api/auditapi/GetProfilesPaged?skip=0&take=5
    //[Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetProfilesPaged/{skip:int?}/{take:int?}")]
    public IActionResult GetProfilesPaged(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<Profile> tPaged = mProfileService.GetPaged(tPageIndex, tPageSize, showHidden: true); 

        //if(!active.HasValue)
        //    // All records requested - pass showHidden = true to get everything
        //    tPaged = mProfileService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        //else if(active.Value)
        //    // Active only - pass showHidden = false to exclude inactive
        //    tPaged = mProfileService.GetPaged(tPageIndex, tPageSize, showHidden: false);
        //else
        //{
        //    // Inactive only - need to filter differently
        //    // This likely requires a different service method or filtering after retrieval
        //    var tAllRecords = mProfileService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        //    var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

        //    // Note: This approach loses server-side paging benefits
        //    tPaged = new PagedList<Profile>(tInactiveRecords, tPageIndex, tPageSize);
        //}
        //tPaged = mProfileService.GetPaged(tPageIndex, tPageSize, showHidden: true);

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    // GET api/auditapi/GetProfilesPagedAsync?skip=0&take=5
    //[Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetProfilesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetProfilesPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<Profile> tPaged = await mProfileService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true); ;

        //if(!active.HasValue)
        //    // All records requested - pass showHidden = true to get everything
        //    tPaged = await mProfileService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        //else if(active.Value)
        //    // Active only - pass showHidden = false to exclude inactive
        //    tPaged = await mProfileService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        //else
        //{
        //    // Inactive only - need to filter differently
        //    // This likely requires a different service method or filtering after retrieval
        //    var tAllRecords = await mProfileService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        //    var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

        //    // Note: This approach loses server-side paging benefits
        //    tPaged = new PagedList<Profile>(tInactiveRecords, tPageIndex, tPageSize);
        //}

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [HttpGet("GetAllProfilesAsync")]
    public async Task<IActionResult> GetAllProfilesAsyc()
    {
        var tProfiles = await mProfileService.GetAllAsync();
        return Ok(tProfiles);
    }

    [HttpGet("GetProfileById")]
    public IActionResult GetProfileById(int id)
    {
        var tAudit = mProfileService.GetById(id);
        return Ok(tAudit);
    }

    [HttpGet("GetProfileByIdAsync")]
    public async Task<IActionResult> GetProfileByIdAsync(int id)
    {
        var tAudit = await mProfileService.GetByIdAsync(id);
        return Ok(tAudit);
    }

    [Authorize]
    [HttpPost("InsertProfileAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> InsertProfileAsync([FromBody] CreateProfileRequest request)
    {
        mLogger.LogInformation("Creating new Profile: {Name}", request?.ProfileName);

        if(request is null)
        {
            mLogger.LogWarning("InsertProfileAsync received null request!");
            return BadRequest(new
            {
                success = false,
                message = "Invalid data received"
            });
        }

        try
        {
            // Validate CreateProfileRequest directly
            var tValidationResult = await mCreateProfileValidator.ValidateAsync(request);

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

                mLogger.LogWarning("InsertProfileAsync validation failed: {Errors}",
                    System.Text.Json.JsonSerializer.Serialize(validationErrors));

                return BadRequest(new
                {
                    success = false,
                    message = $"Validation failed: {tErrorMessage}",
                    errors = validationErrors
                });
            }

            var tProfile = new Profile
            {
                ProfileName = request.ProfileName,
                ProfileComments = request.ProfileComments,
                ProfileDate = request.ProfileDate,
                UpdatedBy = GetCurrentUsername()
            };

            var tResult = await mProfileService.InsertAsync(tProfile);
            return Ok(tResult);
        }
        catch(Exception ex)
        {
            mLogger.LogError(ex, "Error creating handheld: {Name}", request.ProfileName);
            return StatusCode(StatusCodes.Status500InternalServerError, BadRequest(ex.Message));
        }
    }

    [Authorize]
    [HttpPatch("PatchProfile/{id}")]
    [HttpPut("UpdateProfile/{id}")] // Alternative route for PUT semantics
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PatchProfile(int id, [FromBody] UpdateProfileRequest request)
    {
        mLogger.LogInformation("Updating Profile ID: {Id} by user: {User}", id, GetCurrentUsername());

        if(request is null)
        {
            mLogger.LogWarning("PatchProfile received null request");
            return BadRequest(new
            {
                success = false,
                message = "Invalid data received"
            });
        }

        // Verify URL ID matches request ID
        if(id != request.ProfileID)
        {
            mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.ProfileID);
            return BadRequest(new
            {
                success = false,
                message = "ID in URL does not match ID in request body"
            });
        }

        try
        {
            // Check if the handheld exists
            var tExistingProfile = await mProfileService.GetByIdAsync(id);

            if(tExistingProfile is null)
            {
                mLogger.LogWarning("Profile with ID {Id} not found", id);
                return NotFound(new
                {
                    success = false,
                    message = $"Profile with ID {id} not found."
                });
            }

            // Validate UpdateProfileRequest directly
            var tValidationResult = await mUpdateProfileValidator.ValidateAsync(request);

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

                mLogger.LogWarning("PatchProfile validation failed for ID {Id}: {Errors}",
                    id, System.Text.Json.JsonSerializer.Serialize(validationErrors));

                return BadRequest(new
                {
                    success = false,
                    message = $"Validation failed: {tErrorMessage}",
                    errors = validationErrors
                });
            }

            var tProfile = new Profile
            {
                ProfileID = id, // Ensure ID is set from URL, not request body
                ProfileName = request.ProfileName,
                ProfileComments = request.ProfileComments,
                ProfileDate = request.ProfileDate,
                UpdatedBy = GetCurrentUsername(),
            };

            var tResult = await mProfileService.UpdateAsync(id, tProfile);
            if(tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully updated Profile with ID: {Id}", id);
                return Ok(new
                {
                    success = true,
                    distributionListId = tResult.Value,
                    message = "Profile updated successfully"
                });
            }
            else
            {
                mLogger.LogWarning($"Failed to update Profile with ID: {id}, Name: {request.ProfileName}");
                return BadRequest(new
                {
                    success = false,
                    message = $"Failed to update Profile: {request.ProfileName}",
                    errors = $"Error: {tResult.ErrorMessage ?? "Unknown error"}"
                });
            }

        }
        catch(Exception ex)
        {
            mLogger.LogError(ex, "Error updating handheld with ID: {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                success = false,
                message = $"An error occurred while updating the handheld: {ex.Message}",
                error = ex.Message
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteProfileAsync/{id}")]
    public async Task<IActionResult> DeleteProfileAsync(int id)
    {
        try
        {
            // Check if the handheld exists
            var tProfile = await mProfileService.GetByIdAsync(id);

            if(tProfile == null)
            {
                mLogger.LogWarning("Profile with ID {Id} not found", id);
                return NotFound(new { message = $"Profile with ID {id} not found." });
            }

            // Perform the delete operation
            var tResult = await mProfileService.DeleteAsync(tProfile);

            if(tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully deleted handheld with ID {Id}", id);
                return Ok(new { message = "Profile deleted successfully.", deletedId = id });
            }
            else
            {
                mLogger.LogWarning("Failed to delete handheld with ID {Id}. No rows affected.", id);
                return BadRequest(new { message = "Failed to delete handheld. No rows affected." });
            }
        }
        catch(Exception ex)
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
    private async Task ExecuteUpdateCommandAsync(int id, Profile command)
    {
        // Command handler logic - delegates to the service layer
        await mProfileService.UpdateAsync(id, command);
    }
    #endregion
}

