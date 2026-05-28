using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Core.Models.InputDtos;
using AuditNow.Core.Models.ViewModels.Actions;
using AuditNow.Services.API.Helpers;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/actions")]
    [ApiController]
    public class ActionsController : ControllerBase
    {
        private readonly IEntityService<Actions> mActionsService;
        private readonly ILogger<ActionsController> mLogger;
        private readonly IValidator<CreateActionsRequest> mCreateActionsRequestValidator;
        private readonly IValidator<UpdateActionsRequest> mUpdateActionsRequestValidator;

        public ActionsController(IEntityService<Actions> actionsService,
                                 ILogger<ActionsController> logger,
                                 IValidator<CreateActionsRequest> createActionsRequestValidator,
                                 IValidator<UpdateActionsRequest> updateActionsRequestValidator)
        {
            mActionsService = actionsService;
            mLogger = logger;
            mCreateActionsRequestValidator = createActionsRequestValidator;
            mUpdateActionsRequestValidator = updateActionsRequestValidator;
        }
        #region Methods
        [HttpGet("GetAllActions")]
        public IActionResult GetAllActions()
        {
            var tActions = mActionsService.GetAll();
            return Ok(tActions);
        }

        [HttpGet("GetAllActionsAsync")]
        public async Task<IActionResult> GetAllActionsAsync()
        {
            var tActions = await mActionsService.GetAllAsync();
            return Ok(tActions);
        }

        [HttpGet("GetActionsById")]
        public IActionResult GetActionsById(int id)
        {
            var tActions = mActionsService.GetById(id);
            return Ok(tActions);
        }

        [HttpGet("GetActionsByIdAsync")]
        public async Task<IActionResult> GetActionsByIdAsync(int id)
        {
            var tActions = await mActionsService.GetByIdAsync(id);
            return Ok(tActions);
        }

        // GET api/actions/GetActionsPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetActionsPaged/{skip:int?}/{take:int?}")]
        public IActionResult GetActionsPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Actions> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mActionsService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mActionsService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mActionsService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<Actions>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/actions/GetActionsPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetActionsPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetActionsPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Actions> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mActionsService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mActionsService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mActionsService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<Actions>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        [HttpPost("InsertActions")]
        public IActionResult InsertActions([FromBody] Actions actions)
        {
            var tActionsId = mActionsService.Insert(actions);
            return Ok(tActionsId);
        }

        [Authorize]
        [HttpPost("InsertActionsAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> InsertActionsAsync([FromBody] CreateActionsRequest request)
        {
            mLogger.LogInformation($"Creating new actions: {request?.ActionsName}");

            if (request is null)
            {
                mLogger.LogWarning("CreateActionsRequest received null request!");
                return this.ToActionResult(this.FailureResult<int>(
                    "Invalid data received.",
                    ErrorCodes.InvalidRequest,
                    "Create request payload was null."));
            }

            try
            {
                // Validate CreateActionsRequest directly
                var tValidationResult = await mCreateActionsRequestValidator.ValidateAsync(request);

                if (!tValidationResult.IsValid)
                {
                    mLogger.LogWarning("InsertActionsAsync validation failed for {Name}", request.ActionsName);
                    return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
                }

                var tActions = new Actions
                {
                    ActionsName = request.ActionsName,
                    Description = request.Description,
                    IsActionTaken = request.IsActionTaken,
                    IsGlobal = request.IsGlobal,
                    IsActionReassignment = request.IsActionReassignment,
                    IsActionReactivation = request.IsActionReactivation,
                    IsActionEscalation = request.IsActionEscalation,
                    IsActionDelayEscalation = request.IsActionDelayEscalation,
                    IsFeedbackAction = request.IsFeedbackAction,
                    IsRootCause = request.IsRootCause,
                    IsStatusAction = request.IsStatusAction,
                    UpdatedBy = GetCurrentUsername(),
                    LastUpdated = DateTime.Now,
                    Active = true,
                };

                var tResult = await mActionsService.InsertAsync(tActions);
                return this.ToActionResult(tResult);
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, $"Creating new actions: {request?.ActionsName}");
                return this.ToActionResult(this.FailureResult<int>(
                    "An unexpected error occurred while creating actions.",
                    ErrorCodes.InternalError,
                    ex.Message));
            }
        }

        [Authorize]
        [HttpPatch("PatchActions/{id}")]
        [HttpPut("UpdateActions" +
            "/{id}")] // Alternative route for PUT semantics
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PatchActions(int id, [FromBody] UpdateActionsRequest request)
        {
            mLogger.LogInformation("Updating Actions ID: {Id} by user: {User}", id, GetCurrentUsername());

            if (request is null)
            {
                mLogger.LogWarning("Patch Actions received null request");
                return this.ToActionResult(this.FailureResult<int>(
                    "Invalid data received.",
                    ErrorCodes.InvalidRequest,
                    "Update request payload was null."));
            }

            // Verify URL ID matches request ID
            if (id != request.ActionsID)
            {
                mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.ActionsID);
                return this.ToActionResult(this.FailureResult<int>(
                    "ID in URL does not match ID in request body.",
                    ErrorCodes.IDMismatch,
                    $"URL id '{id}' does not match payload id '{request.ActionsID}'."));
            }

            try
            {
                // Check if the item exists
                var tExistingAuditGroup = await mActionsService.GetByIdAsync(id);

                if (tExistingAuditGroup is null)
                {
                    mLogger.LogWarning("Actions with ID {Id} not found", id);
                    return this.ToActionResult(this.FailureResult<int>(
                        $"Actions with ID {id} not found.",
                        ErrorCodes.NotFound));
                }

                // Validate UpdateActionsRequest directly
                var tValidationResult = await mUpdateActionsRequestValidator.ValidateAsync(request);

                if (!tValidationResult.IsValid)
                {
                    mLogger.LogWarning("PatchActions validation failed for ID {Id}", id);
                    return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
                }

                // Map to ViewModel with metadata for entity update
                var tUpdate = new Actions
                {
                    ActionsName = request.ActionsName,
                    Description = request.Description,
                    IsActionTaken = request.IsActionTaken,
                    IsGlobal = request.IsGlobal,
                    IsActionReassignment = request.IsActionReassignment,
                    IsActionReactivation = request.IsActionReactivation,
                    IsActionEscalation = request.IsActionEscalation,
                    IsActionDelayEscalation = request.IsActionDelayEscalation,
                    IsFeedbackAction = request.IsFeedbackAction,
                    IsRootCause = request.IsRootCause,
                    IsStatusAction = request.IsStatusAction,
                    UpdatedBy = GetCurrentUsername(),
                    LastUpdated = DateTime.Now,
                    Active = request.Active,
                };

                var tResult = await mActionsService.UpdateAsync(id, tUpdate);
                if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                    tResult = this.SuccessResult(tResult.Value, "Actions updated successfully.");

                if (!tResult.IsSuccess)
                    mLogger.LogWarning("Failed to update Actions with ID: {Id}, Name: {Name}", id, request.ActionsName);

                return this.ToActionResult(tResult);
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error updating actions with ID: {Id}", id);
                return this.ToActionResult(this.FailureResult<int>(
                    "An unexpected error occurred while updating actions.",
                    ErrorCodes.InternalError,
                    ex.Message));
            }
        }

        [HttpPut("UpdateActionsAsync/{id}")]
        public async Task<IActionResult> UpdateActionsAsync(int id, [FromBody] Actions actions)
        {
            var tResult = await mActionsService.UpdateAsync(id, actions);
            return Ok(tResult);
        }

        [HttpDelete("DeleteActions")]
        public IActionResult DeleteActions([FromBody] Actions actions)
        {
            mActionsService.Delete(actions);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteActionsAsync/{id:int}")]
        public async Task<IActionResult> DeleteActionsAsync(int id)
        {
            try
            {
                // Check if the item exists
                var tActions = await mActionsService.GetByIdAsync(id);

                if (tActions == null)
                {
                    mLogger.LogWarning("Actions with ID {Id} not found", id);
                    return NotFound(new { message = $"Actions with ID {id} not found." });
                }

                // Perform the delete operation
                var tResult = await mActionsService.DeleteAsync(tActions);
                if (tResult.IsSuccess)
                {
                    mLogger.LogInformation("Successfully deleted actions with ID {Id}", id);
                    return Ok(new { message = "Actions deleted successfully.", deletedId = id });
                }
                else
                {
                    mLogger.LogWarning("Failed to delete actions with ID {Id}. No rows affected.", id);
                    return BadRequest(new { message = "Failed to delete actions. No rows affected." });
                }
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error deleting actions with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the actions.", error = ex.Message });
            }
        }
        #endregion

        #region Helper Methods

        /// <summary>
        /// Gets the current authenticated username from the JWT token or identity.
        /// </summary>
        /// <returns>The username or "System" if not authenticated</returns>
        private string GetCurrentUsername()
        {
            return User?.Identity?.Name ?? "System";
        }
        #endregion
    }
}