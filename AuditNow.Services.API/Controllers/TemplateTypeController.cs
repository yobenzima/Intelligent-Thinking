using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.TemplateTypes;
using AuditNow.Services.Dropdowns;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/templatetype")]
    [ApiController]
    public class TemplateTypeController : ControllerBase
    {
        private readonly IEntityService<TemplateType> mTemplateTypeService;
        private readonly ILogger<TemplateTypeController> mLogger;
        private readonly IValidator<CreateTemplateTypeRequest> mCreateTemplateTypeValidator;
        private readonly IValidator<UpdateTemplateTypeRequest> mUpdateTemplateTypeValidator;

        public TemplateTypeController(
            IEntityService<TemplateType> handheldService,
            ILogger<TemplateTypeController> logger,
            IValidator<CreateTemplateTypeRequest> createTemplateTypeValidator,
            IValidator<UpdateTemplateTypeRequest> updateTemplateTypeValidator)
        {
            mTemplateTypeService = handheldService;
            mLogger = logger;
            mCreateTemplateTypeValidator = createTemplateTypeValidator;
            mUpdateTemplateTypeValidator = updateTemplateTypeValidator;
        }

        [HttpGet("GetAllTemplateTypes")]
        public IActionResult GetAllTemplateTypes()
        {
            var tTemplateTypes = mTemplateTypeService.GetAll();
            return Ok(tTemplateTypes);
        }

        // GET api/auditapi/GetTemplateTypesPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetTemplateTypesPaged/{skip:int?}/{take:int?}")]
        public IActionResult GetTemplateTypesPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<TemplateType> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mTemplateTypeService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mTemplateTypeService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mTemplateTypeService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<TemplateType>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/auditapi/GetTemplateTypesPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetTemplateTypesPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetTemplateTypesPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<TemplateType> tPaged;

            if(!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mTemplateTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if(active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mTemplateTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mTemplateTypeService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<TemplateType>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        [HttpGet("GetAllTemplateTypesAsync")]
        public async Task<IActionResult> GetAllTemplateTypesAsyc()
        {
            var tTemplateTypes = await mTemplateTypeService.GetAllAsync();
            return Ok(tTemplateTypes);
        }

        [HttpGet("GetTemplateTypeById")]
        public IActionResult GetTemplateTypeById(int id)
        {
            var tAudit = mTemplateTypeService.GetById(id);
            return Ok(tAudit);
        }

        [HttpGet("GetTemplateTypeByIdAsync")]
        public async Task<IActionResult> GetTemplateTypeByIdAsync(int id)
        {
            var tAudit = await mTemplateTypeService.GetByIdAsync(id);
            return Ok(tAudit);
        }

        [Authorize]
        [HttpPost("InsertTemplateTypeAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> InsertTemplateTypeAsync([FromBody] CreateTemplateTypeRequest request)
        {
            mLogger.LogInformation("Creating new TemplateType: {Name}", request?.TemplateTypeName);

            if(request is null)
            {
                mLogger.LogWarning("InsertTemplateTypeAsync received null request!");
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid data received"
                });
            }

            try
            {
                // Validate CreateTemplateTypeRequest directly
                var tValidationResult = await mCreateTemplateTypeValidator.ValidateAsync(request);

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

                    mLogger.LogWarning("InsertTemplateTypeAsync validation failed: {Errors}",
                        System.Text.Json.JsonSerializer.Serialize(validationErrors));

                    return BadRequest(new
                    {
                        success = false,
                        message = $"Validation failed: {tErrorMessage}",
                        errors = validationErrors
                    });
                }

                var tTemplateType = new TemplateType
                {
                    TemplateTypeName = request.TemplateTypeName,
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

                var tResult = await mTemplateTypeService.InsertAsync(tTemplateType);

                return Ok(tResult);
            }
            catch(Exception ex)
            {
                mLogger.LogError(ex, "Error creating template type: {Name}", request.TemplateTypeName);
                return StatusCode(StatusCodes.Status500InternalServerError, BadRequest(ex.Message));
            }
        }

        [Authorize]
        [HttpPatch("PatchTemplateType/{id}")]
        [HttpPut("UpdateTemplateType/{id}")] // Alternative route for PUT semantics
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PatchTemplateType(int id, [FromBody] UpdateTemplateTypeRequest request)
        {
            mLogger.LogInformation("Updating TemplateType ID: {Id} by user: {User}", id, GetCurrentUsername());

            if(request is null)
            {
                mLogger.LogWarning("PatchTemplateType received null request");
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid data received"
                });
            }

            // Verify URL ID matches request ID
            if(id != request.TemplateTypeID)
            {
                mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.TemplateTypeID);
                return BadRequest(new
                {
                    success = false,
                    message = "ID in URL does not match ID in request body"
                });
            }

            try
            {
                // Check if the template type exists
                var tExistingTemplateType = await mTemplateTypeService.GetByIdAsync(id);

                if(tExistingTemplateType is null)
                {
                    mLogger.LogWarning("TemplateType with ID {Id} not found", id);
                    return NotFound(new
                    {
                        success = false,
                        message = $"TemplateType with ID {id} not found."
                    });
                }

                // Validate UpdateTemplateTypeRequest directly
                var tValidationResult = await mUpdateTemplateTypeValidator.ValidateAsync(request);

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

                    mLogger.LogWarning("PatchTemplateType validation failed for ID {Id}: {Errors}",
                        id, System.Text.Json.JsonSerializer.Serialize(validationErrors));

                    return BadRequest(new
                    {
                        success = false,
                        message = $"Validation failed: {tErrorMessage}",
                        errors = validationErrors
                    });
                }

                var tTemplateType = new TemplateType
                {
                    TemplateTypeID = id, // Ensure ID is set from URL, not request body
                    TemplateTypeName = request.TemplateTypeName,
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

                var tResult = await mTemplateTypeService.UpdateAsync(id, tTemplateType);
                if(tResult.IsSuccess)
                {
                    mLogger.LogInformation("Successfully updated TemplateType with ID: {Id}", id);
                    return Ok(new
                    {
                        success = true,
                        distributionListId = tResult.Value,
                        message = "TemplateType updated successfully"
                    });
                }
                else
                {
                    mLogger.LogWarning($"Failed to update TemplateType with ID: {id}, Name: {request.TemplateTypeName}");
                    return BadRequest(new
                    {
                        success = false,
                        message = $"Failed to update TemplateType: {request.TemplateTypeName}",
                        errors = $"Error: {tResult.ErrorMessage ?? "Unknown error"}"
                    });
                }

            }
            catch(Exception ex)
            {
                mLogger.LogError(ex, "Error updating template type with ID: {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = $"An error occurred while updating the template type: {ex.Message}",
                    error = ex.Message
                });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteTemplateTypeAsync/{id}")]
        public async Task<IActionResult> DeleteTemplateTypeAsync(int id)
        {
            try
            {
                // Check if the template type exists
                var tTemplateType = await mTemplateTypeService.GetByIdAsync(id);

                if(tTemplateType == null)
                {
                    mLogger.LogWarning("TemplateType with ID {Id} not found", id);
                    return NotFound(new { message = $"TemplateType with ID {id} not found." });
                }

                // Perform the delete operation
                var tResult = await mTemplateTypeService.DeleteAsync(tTemplateType);

                if(tResult.IsSuccess)
                {
                    mLogger.LogInformation("Successfully deleted template type with ID {Id}", id);
                    return Ok(new { message = "TemplateType deleted successfully.", deletedId = id });
                }
                else
                {
                    mLogger.LogWarning("Failed to delete template type with ID {Id}. No rows affected.", id);
                    return BadRequest(new { message = "Failed to delete template type. No rows affected." });
                }
            }
            catch(Exception ex)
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
        private async Task ExecuteUpdateCommandAsync(int id, TemplateType command)
        {
            // Command handler logic - delegates to the service layer
            await mTemplateTypeService.UpdateAsync(id, command);
        }
        #endregion
    }
}