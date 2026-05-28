using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.DistributionLists;
using AuditNow.Services.API.Helpers;
using AuditNow.Services.AuditGroups;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/distributionlist")]
    [ApiController]
    public class DistributionListController : ApiController
    {
        private readonly IEntityService<DistributionList> mDistributionListService;
        private readonly ILogger<DistributionListController> mLogger;
        private readonly IValidator<CreateDistributionListRequest> mCreateDistributionListValidator;
        private readonly IValidator<UpdateDistributionListRequest> mUpdateDistributionListValidator;

        #region Ctr
        public DistributionListController(
            IEntityService<DistributionList> distributionListService,
            ILogger<DistributionListController> logger,
            IValidator<CreateDistributionListRequest> createDistributionListValidator,
            IValidator<UpdateDistributionListRequest> updateDistributionListValidator)
        {
            mDistributionListService = distributionListService;
            mLogger = logger;
            mCreateDistributionListValidator = createDistributionListValidator;
            mUpdateDistributionListValidator = updateDistributionListValidator;
        }
        #endregion

        #region Methods

        [HttpGet("GetAllDistributionLists")]
        public IActionResult GetAllDistributionLists()
        {
            var tDistributionLists = mDistributionListService.GetAll();
            return Ok(tDistributionLists);
        }

        [HttpGet("GetAllDistributionListsAsync")]
        public async Task<IActionResult> GetAllDistributionListsAsync()
        {
            var tDistributionLists = await mDistributionListService.GetAllAsync();
            return Ok(tDistributionLists);
        }

        [HttpGet("GetDistributionListById")]
        public IActionResult GetDistributionListById(int id)
        {
            var tDistributionList = mDistributionListService.GetById(id);
            return Ok(tDistributionList);
        }

        [HttpGet("GetDistributionListByIdAsync")]
        public async Task<IActionResult> GetDistributionListByIdAsync(int id)
        {
            var tDistributionList = await mDistributionListService.GetByIdAsync(id);
            return Ok(tDistributionList);
        }

        [HttpPost("InsertDistributionList")]
        public IActionResult InsertDistributionList([FromBody] CreateDistributionListRequest request)
        {
            mLogger.LogInformation("Creating new Distribution List: {Name}", request?.DistributionListName);

            if (request is null)
            {
                mLogger.LogWarning("InsertDistributionList received null request!");
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid data received"
                });
            }

            try
            {
                var tValidationResult = mCreateDistributionListValidator.Validate(request);

                if (!tValidationResult.IsValid)
                {
                    var validationErrors = tValidationResult.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray()
                        );

                    var tErrorMessage = string.Join("; ", tValidationResult.Errors.Select(e => e.ErrorMessage));

                    mLogger.LogWarning("InsertDistributionList validation failed: {Errors}",
                        System.Text.Json.JsonSerializer.Serialize(validationErrors));

                    return BadRequest(new
                    {
                        success = false,
                        message = $"Validation failed: {tErrorMessage}",
                        errors = validationErrors
                    });
                }

                var tDistributionList = new DistributionList
                {
                    DistributionListName = request.DistributionListName,
                    Description = request.Description,
                    UpdatedBy = GetCurrentUsername(),
                    LastUpdated = DateTime.Now,
                    Active = true,
                };

                var tResult = mDistributionListService.Insert(tDistributionList).GetAwaiter().GetResult();

                if (tResult.IsSuccess)
                {
                    return Ok(new
                    {
                        success = true,
                        distributionListId = tResult.Value,
                        message = "Distribution List created successfully"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = $"Failed to create DistributionList: {request.DistributionListName}",
                        errors = $"Error: {tResult.ErrorMessage ?? "Unknown error"}"
                    });
                }
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error creating distribution List: {Name}", request.DistributionListName);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = $"{ex.Message}",
                    error = ex.Message
                });
            }
        }

        [Authorize]
        [HttpPost("InsertDistributionListAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> InsertDistributionListAsync([FromBody] CreateDistributionListRequest request)
        {
            mLogger.LogInformation("Creating new Distribution List: {Name}", request?.DistributionListName);

            if (request is null)
            {
                mLogger.LogWarning("InsertDistributionListAsync received null request!");
                return this.ToActionResult(this.FailureResult<int>(
                    "Invalid data received.",
                    ErrorCodes.InvalidRequest,
                    "Create request payload was null."));
            }

            try
            {
                var tValidationResult = await mCreateDistributionListValidator.ValidateAsync(request);

                if (!tValidationResult.IsValid)
                {
                    mLogger.LogWarning("InsertDistributionListAsync validation failed for {Name}", request.DistributionListName);
                    return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
                }

                var tDistributionList = new DistributionList
                {
                    DistributionListName = request.DistributionListName,
                    Description = request.Description,
                    UpdatedBy = GetCurrentUsername(),
                    LastUpdated = DateTime.Now,
                    Active = true,
                };

                var tResult = await mDistributionListService.InsertAsync(tDistributionList);
                if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                    tResult = this.SuccessResult(tResult.Value, "Distribution List created successfully.");

                return this.ToActionResult(tResult);
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error creating distribution List: {Name}", request.DistributionListName);
                return this.ToActionResult(this.FailureResult<int>(
                    "An unexpected error occurred while creating distribution list.",
                    ErrorCodes.InternalError,
                    ex.Message));
            }
        }

        [Authorize]
        [HttpPatch("PatchDistributionList/{id}")]
        [HttpPut("UpdateDistributionList/{id}")] // Alternative route for PUT semantics
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PatchDistributionList(int id, [FromBody] UpdateDistributionListRequest request)
        {
            mLogger.LogInformation("Updating Distribution List ID: {Id} by user: {User}", id, GetCurrentUsername());

            if (request is null)
            {
                mLogger.LogWarning("PatchDistributionList received null request");
                return this.ToActionResult(this.FailureResult<int>(
                    "Invalid data received.",
                    ErrorCodes.InvalidRequest,
                    "Update request payload was null."));
            }

            if (id != request.DistributionListID)
            {
                mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.DistributionListID);
                return this.ToActionResult(this.FailureResult<int>(
                    "ID in URL does not match ID in request body.",
                    ErrorCodes.IDMismatch,
                    $"URL id '{id}' does not match payload id '{request.DistributionListID}'."));
            }

            try
            {
                var tExisting = await mDistributionListService.GetByIdAsync(id);

                if (tExisting is null)
                {
                    mLogger.LogWarning("Distribution List with ID {Id} not found", id);
                    return this.ToActionResult(this.FailureResult<int>(
                        $"Distribution List with ID {id} not found.",
                        ErrorCodes.NotFound));
                }

                var tValidationResult = await mUpdateDistributionListValidator.ValidateAsync(request);

                if (!tValidationResult.IsValid)
                {
                    mLogger.LogWarning("PatchDistributionList validation failed for ID {Id}", id);
                    return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
                }

                // Map request to entity
                tExisting.DistributionListName = request.DistributionListName;
                tExisting.Description = request.Description;
                tExisting.Active = request.Active;
                tExisting.UpdatedBy = GetCurrentUsername();
                tExisting.LastUpdated = DateTime.Now;

                var tResult = await mDistributionListService.UpdateAsync(id, tExisting);
                if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                    tResult = this.SuccessResult(tResult.Value, "Distribution List updated successfully.");

                if (!tResult.IsSuccess)
                    mLogger.LogWarning("Failed to update Distribution List with ID: {Id}, Name: {Name}", id, request.DistributionListName);

                return this.ToActionResult(tResult);
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error updating Distribution List with ID: {Id}", id);
                return this.ToActionResult(this.FailureResult<int>(
                    "An unexpected error occurred while updating distribution list.",
                    ErrorCodes.InternalError,
                    ex.Message));
            }
        }

        [HttpDelete("DeleteDistributionList")]
        public IActionResult DeleteDistributionList([FromBody] DistributionList distributionList)
        {
            mDistributionListService.Delete(distributionList);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteDistributionListAsync/{id}")]
        public async Task<IActionResult> DeleteDistributionListAsync(int id)
        {
            try
            {
                var tDistributionList = await mDistributionListService.GetByIdAsync(id);

                if (tDistributionList == null)
                {
                    mLogger.LogWarning("Distribution list with ID {Id} not found", id);
                    return NotFound(new { message = $"Distribution list with ID {id} not found." });
                }

                var tResult = await mDistributionListService.DeleteAsync(tDistributionList);

                if (tResult.IsSuccess)
                {
                    mLogger.LogInformation("Successfully deleted distribution list with ID {Id}", id);
                    return Ok(new { message = "Distribution list deleted successfully.", deletedId = id });
                }
                else
                {
                    mLogger.LogWarning("Failed to delete distribution list with ID {Id}. No rows affected.", id);
                    return BadRequest(new { message = "Failed to delete distribution list. No rows affected." });
                }
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error deleting distribution list with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the distribution list.", error = ex.Message });
            }
        }

        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetDistributionListsPaged/{skip:int?}/{take:int?}")]
        public IActionResult GetDistributionListsPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<DistributionList> tPaged;

            if (!active.HasValue)
                tPaged = mDistributionListService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                tPaged = mDistributionListService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = mDistributionListService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<DistributionList>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetDistributionListsPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetDistributionListsPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<DistributionList> tPaged;

            if (!active.HasValue)
                tPaged = await mDistributionListService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                tPaged = await mDistributionListService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                var tAllRecords = await mDistributionListService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();
                tPaged = new PagedList<DistributionList>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        #region Helpers

        private string GetCurrentUsername()
        {
            return User?.Identity?.Name ?? "System";
        }
        #endregion

        #endregion
    }
}