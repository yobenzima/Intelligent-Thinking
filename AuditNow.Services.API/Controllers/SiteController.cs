using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Sites;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/site")]
[ApiController]
public class SiteController : ControllerBase
{
    private readonly IEntityService<Site> mSiteService;
    private readonly ILogger<SiteController> mLogger;
    private readonly IValidator<CreateSiteRequest> mCreateSiteValidator;
    private readonly IValidator<UpdateSiteRequest> mUpdateSiteValidator;

    public SiteController(
        IEntityService<Site> siteService,
        ILogger<SiteController> logger,
        IValidator<CreateSiteRequest> createSiteValidator,
        IValidator<UpdateSiteRequest> updateSiteValidator)
    {
        mSiteService = siteService;
        mLogger = logger;
        mCreateSiteValidator = createSiteValidator;
        mUpdateSiteValidator = updateSiteValidator;
    }

    [HttpGet("GetAllSites")]
    public IActionResult GetAllSites()
    {
        var tSites = mSiteService.GetAll();
        return Ok(tSites);
    }

    [HttpGet("GetAllSitesAsync")]
    public async Task<IActionResult> GetAllSitesAsync()
    {
        var tSites = await mSiteService.GetAllAsync();
        return Ok(tSites);
    }

    // GET api/auditapi/GetSitesPaged?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetSitesPaged/{skip:int?}/{take:int?}")]
    public IActionResult GetSitesPaged(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<Site> tPaged;

        if(!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = mSiteService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        else if(active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = mSiteService.GetPaged(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = mSiteService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<Site>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    // GET api/auditapi/GetSitesPagedAsync?skip=0&take=5
    [Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetSitesPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetSitesPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<Site> tPaged;

        if(!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = await mSiteService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        else if(active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = await mSiteService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = await mSiteService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<Site>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [HttpGet("GetSiteById")]
    public IActionResult GetSiteById(int id)
    {
        var tSite = mSiteService.GetById(id);
        return Ok(tSite);
    }

    [HttpGet("GetSiteByIdAsync")]
    public async Task<IActionResult> GetSiteByIdAsync(int id)
    {
        var tSite = await mSiteService.GetByIdAsync(id);
        return Ok(tSite);
    }

    [HttpGet("GetSitesByAccountIdAsync")]
    public async Task<IActionResult> GetSitesByAccountIdAsync(int accountId)
    {
        // This keeps the API contract simple: return every site for the account and let the caller decide how to use it.
        var tSites = await mSiteService.GetAllAsync().ConfigureAwait(false);
        var tAccountSites = tSites.Where(s => s.AccountID == accountId).ToList();

        return Ok(tAccountSites);
    }

    [Authorize]
    [HttpPost("InsertSiteAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> InsertSiteAsync([FromBody] CreateSiteRequest request)
    {
        mLogger.LogInformation("Creating new Site: {Name}", request?.SiteName);

        if(request is null)
        {
            mLogger.LogWarning("InsertSiteAsync received null request!");
            return BadRequest(new
            {
                success = false,
                message = "Invalid data received"
            });
        }

        try
        {
            // Validate CreateSiteRequest directly
            var tValidationResult = await mCreateSiteValidator.ValidateAsync(request);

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

                mLogger.LogWarning("InsertSiteAsync validation failed: {Errors}",
                    System.Text.Json.JsonSerializer.Serialize(validationErrors));

                return BadRequest(new
                {
                    success = false,
                    message = $"Validation failed: {tErrorMessage}",
                    errors = validationErrors
                });
            }

            var tSite = new Site
            {
                SiteName = request.SiteName,      
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
                Active = true,
            };

            var tResult = await mSiteService.InsertAsync(tSite);
            return Ok(tResult);
        }
        catch(Exception ex)
        {
            mLogger.LogError(ex, "Error creating site: {Name}", request.SiteName);
            return StatusCode(StatusCodes.Status500InternalServerError, BadRequest(ex.Message));
        }
    }

    [Authorize]
    [HttpPatch("PatchSite/{id}")]
    [HttpPut("UpdateSite/{id}")] // Alternative route for PUT semantics
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PatchSite(int id, [FromBody] UpdateSiteRequest request)
    {
        mLogger.LogInformation("Updating Site ID: {Id} by user: {User}", id, GetCurrentUsername());

        if(request is null)
        {
            mLogger.LogWarning("PatchSite received null request");
            return BadRequest(new
            {
                success = false,
                message = "Invalid data received"
            });
        }

        // Verify URL ID matches request ID
        if(id != request.SiteId)
        {
            mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.SiteId);
            return BadRequest(new
            {
                success = false,
                message = "ID in URL does not match ID in request body"
            });
        }

        try
        {
            // Check if the handheld exists
            var tExistingSite = await mSiteService.GetByIdAsync(id);

            if(tExistingSite is null)
            {
                mLogger.LogWarning("Site with ID {Id} not found", id);
                return NotFound(new
                {
                    success = false,
                    message = $"Site with ID {id} not found."
                });
            }

            // Validate UpdateSiteRequest directly
            var tValidationResult = await mUpdateSiteValidator.ValidateAsync(request);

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

                mLogger.LogWarning("PatchSite validation failed for ID {Id}: {Errors}",
                    id, System.Text.Json.JsonSerializer.Serialize(validationErrors));

                return BadRequest(new
                {
                    success = false,
                    message = $"Validation failed: {tErrorMessage}",
                    errors = validationErrors
                });
            }

            var tSite = new Site
            {
                SiteID = id, // Ensure ID is set from URL, not request body
                SiteName = request.SiteName,        
                Active = request.Active,
                UpdatedBy = GetCurrentUsername(), // Use authenticated user
                LastUpdated = DateTime.Now,
            };

            var tResult = await mSiteService.UpdateAsync(id, tSite);
            if(tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully updated Site with ID: {Id}", id);
                return Ok(new
                {
                    success = true,
                    distributionListId = tResult.Value,
                    message = "Site updated successfully"
                });
            }
            else
            {
                mLogger.LogWarning($"Failed to update Site with ID: {id}, Name: {request.SiteName}");
                return BadRequest(new
                {
                    success = false,
                    message = $"Failed to update Site: {request.SiteName}",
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
    [HttpDelete("DeleteSiteAsync/{id}")]
    public async Task<IActionResult> DeleteSiteAsync(int id)
    {
        try
        {
            // Check if the handheld exists
            var tSite = await mSiteService.GetByIdAsync(id);

            if(tSite == null)
            {
                mLogger.LogWarning("Site with ID {Id} not found", id);
                return NotFound(new { message = $"Site with ID {id} not found." });
            }

            // Perform the delete operation
            var tResult = await mSiteService.DeleteAsync(tSite);

            if(tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully deleted handheld with ID {Id}", id);
                return Ok(new { message = "Site deleted successfully.", deletedId = id });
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
    private async Task ExecuteUpdateCommandAsync(int id, Site command)
    {
        // Command handler logic - delegates to the service layer
        await mSiteService.UpdateAsync(id, command);
    }
    #endregion
}
