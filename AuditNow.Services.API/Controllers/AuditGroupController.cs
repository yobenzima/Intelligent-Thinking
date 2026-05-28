using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Core.Models.InputDtos;
using AuditNow.Core.Models.ViewModels.AuditGroup;
using AuditNow.Services.API.Helpers;
using AuditNow.Services.Audits;
using AuditNow.Services.Audits.Models;
using AuditNow.Web.Framework.Models.Extensions;

using FluentMigrator.Infrastructure;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens.Experimental;

using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/auditgroup")]
    [ApiController]
    public class AuditGroupController : ControllerBase
    {
        private readonly IEntityService<AuditGroup> mAuditGroupService;
        private readonly ILogger<AuditGroupController> mLogger;
        private readonly IValidator<CreateAuditGroupRequest> mCreateAuditGroupValidator;
        private readonly IValidator<UpdateAuditGroupRequest> mUpdateAuditGroupValidator;
        private readonly IValidator<AuditGroupViewModel> mAuditGroupValidator; // Keep for legacy InsertAuditGroup

        public AuditGroupController(
            IEntityService<AuditGroup> auditGroupService,
            ILogger<AuditGroupController> logger,
            IValidator<CreateAuditGroupRequest> createAuditGroupValidator,
            IValidator<UpdateAuditGroupRequest> updateAuditGroupValidator,
            IValidator<AuditGroupViewModel> auditGroupValidator) // Keep for legacy
        {
            mAuditGroupService = auditGroupService;
            mLogger = logger;
            mCreateAuditGroupValidator = createAuditGroupValidator;
            mUpdateAuditGroupValidator = updateAuditGroupValidator;
            mAuditGroupValidator = auditGroupValidator; // Keep for legacy
        }

        [HttpGet("GetAllAuditGroups")]
        public IActionResult GetAllAuditGroup()
        {
            var tAuditGroups = mAuditGroupService.GetAll();
            return Ok(tAuditGroups);
        }

        // GET api/auditapi/GetAuditGroupsPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetAuditGroupsPaged/{skip:int?}/{take:int?}")]
        public IActionResult GetAuditGroupsPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<AuditGroup> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mAuditGroupService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mAuditGroupService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mAuditGroupService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<AuditGroup>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/auditapi/GetAuditGroupsPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetAuditGroupsPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetAuditGroupsPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<AuditGroup> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mAuditGroupService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mAuditGroupService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mAuditGroupService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<AuditGroup>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        [HttpGet("GetAllAuditGroupsAsync")]
        public async Task<IActionResult> GetAllAuditGroupsAsyc()
        {
            var tAuditGroups = await mAuditGroupService.GetAllAsync();
            return Ok(tAuditGroups);
        }

        [HttpGet("GetAuditGroupById")]
        public IActionResult GetAuditGroupById(int id)
        {
            var tAudit = mAuditGroupService.GetById(id);
            return Ok(tAudit);
        }

        [HttpGet("GetAuditGroupByIdAsync")]
        public async Task<IActionResult> GetAuditGroupByIdAsync(int id)
        {
            var tAuditGroups = await mAuditGroupService.GetByIdAsync(id);
            return Ok(tAuditGroups);
        }

        //[HttpGet("GetAuditGroupsByIdAsync")]
        //public async Task<IActionResult> GetAuditGroupsByIdAsync(int[] ids)
        //{
        //    var tAudit = await mAuditGroupService.GetByIdsAsync( ids );
        //    return Ok(tAudit);
        //}

        [Authorize(Roles = "Admin, Manager")]
        [HttpPost("InsertAuditGroup")]
        public IActionResult InsertAuditGroup([FromBody] AuditGroupViewModel auditInsertDto)
        {
            var tAudit = GenerateInsertAuditGroup(auditInsertDto);

            var tResult = mAuditGroupService.Insert(tAudit);

            return Ok(tResult);
        }

        [Authorize]
        [HttpPost("InsertAuditGroupAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> InsertAuditGroupAsync([FromBody] CreateAuditGroupRequest request)
        {
            mLogger.LogInformation("Creating new Audit Group: {Name}", request?.AuditGroupName);

            if (request is null)
            {
                mLogger.LogWarning("InsertAuditGroupAsync received null request!");
                return this.ToActionResult(this.FailureResult<int>(
                    "Invalid data received.",
                    ErrorCodes.InvalidRequest,
                    "Create request payload was null."));
            }

            try
            {
                // Validate CreateAuditGroupRequest directly
                var tValidationResult = await mCreateAuditGroupValidator.ValidateAsync(request);

                if (!tValidationResult.IsValid)
                {
                    mLogger.LogWarning("InsertAuditGroupAsync validation failed for {Name}", request.AuditGroupName);
                    return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
                }

                var tAuditGroup = new AuditGroup
                {
                    AuditGroupName = request.AuditGroupName,
                    Comments = request.Comments,
                    UpdatedBy = GetCurrentUsername(), // Use authenticated user
                    LastUpdated = DateTime.Now,
                    Active = true,
                };

                // CQRS-lite: Execute command to create audit group
                //var tCommand = CreateInsertCommand(tAuditGroup);
                //var tResult = await ExecuteCreateCommandAsync(tCommand);

                var tResult = await mAuditGroupService.InsertAsync(tAuditGroup);
                return this.ToActionResult(tResult);
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error creating audit group: {Name}", request.AuditGroupName);
                return this.ToActionResult(this.FailureResult<int>(
                    "An unexpected error occurred while creating audit group.",
                    ErrorCodes.InternalError,
                    ex.Message));
            }
        }

        [Authorize]
        [HttpPatch("PatchAuditGroup/{id}")]
        [HttpPut("UpdateAuditGroup/{id}")] // Alternative route for PUT semantics
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PatchAuditGroup(int id, [FromBody] UpdateAuditGroupRequest request)
        {
            mLogger.LogInformation("Updating Audit Group ID: {Id} by user: {User}", id, GetCurrentUsername());

            if (request is null)
            {
                mLogger.LogWarning("PatchAuditGroup received null request");
                return this.ToActionResult(this.FailureResult<int>(
                    "Invalid data received.",
                    ErrorCodes.InvalidRequest,
                    "Update request payload was null."));
            }

            // Verify URL ID matches request ID
            if (id != request.AuditGroupID)
            {
                mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.AuditGroupID);
                return this.ToActionResult(this.FailureResult<int>(
                    "ID in URL does not match ID in request body.",
                    ErrorCodes.IDMismatch,
                    $"URL id '{id}' does not match payload id '{request.AuditGroupID}'."));
            }

            try
            {
                // Check if the audit group exists
                var tExistingAuditGroup = await mAuditGroupService.GetByIdAsync(id);

                if (tExistingAuditGroup is null)
                {
                    mLogger.LogWarning("Audit group with ID {Id} not found", id);
                    return this.ToActionResult(this.FailureResult<int>(
                        $"Audit group with ID {id} not found.",
                        ErrorCodes.NotFound));
                }

                // Validate UpdateAuditGroupRequest directly
                var tValidationResult = await mUpdateAuditGroupValidator.ValidateAsync(request);

                if (!tValidationResult.IsValid)
                {
                    mLogger.LogWarning("PatchAuditGroup validation failed for ID {Id}", id);
                    return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
                }

                var tAuditGroup = new AuditGroup
                {
                    AuditGroupID = id, // Ensure ID is set from URL, not request body
                    AuditGroupName = request.AuditGroupName,
                    Comments = request.Comments,
                    Active = request.Active,
                    UpdatedBy = GetCurrentUsername(), // Use authenticated user
                    LastUpdated = DateTime.Now
                };

                var tResult = await mAuditGroupService.UpdateAsync(id, tAuditGroup);
                if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                    tResult = this.SuccessResult(tResult.Value, "Audit group updated successfully.");

                if (!tResult.IsSuccess)
                    mLogger.LogWarning("Failed to update Audit Group with ID: {Id}, Name: {Name}", id, request.AuditGroupName);

                return this.ToActionResult(tResult);

            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error updating audit group with ID: {Id}", id);
                return this.ToActionResult(this.FailureResult<int>(
                    "An unexpected error occurred while updating audit group.",
                    ErrorCodes.InternalError,
                    ex.Message));
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteAuditGroupAsync/{id}")]
        public async Task<IActionResult> DeleteAuditGroupAsync(int id)
        {
            try
            {
                // Check if the audit group exists
                var tAuditGroup = await mAuditGroupService.GetByIdAsync(id);

                if (tAuditGroup == null)
                {
                    mLogger.LogWarning("Audit group with ID {Id} not found", id);
                    return NotFound(new { message = $"Audit group with ID {id} not found." });
                }

                // Perform the delete operation
                var tResult = await mAuditGroupService.DeleteAsync(tAuditGroup);

                if (tResult.IsSuccess)
                {
                    mLogger.LogInformation("Successfully deleted audit group with ID {Id}", id);
                    return Ok(new { message = "Audit group deleted successfully.", deletedId = id });
                }
                else
                {
                    mLogger.LogWarning("Failed to delete audit group with ID {Id}. No rows affected.", id);
                    return BadRequest(new { message = "Failed to delete audit group. No rows affected." });
                }
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error deleting audit group with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the audit group.", error = ex.Message });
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
        /// CQRS-lite: Creates a command for inserting an audit group.
        /// In a full CQRS implementation, this would be a separate command object.
        /// </summary>
        private AuditGroup CreateInsertCommand(AuditGroupCreateDto auditInsertDto)
        {
            Guard.Against.Null(auditInsertDto, nameof(auditInsertDto), "AuditGroupCreateDto cannot be null when creating insert command.");
            return new AuditGroup
            {
                AuditGroupName = auditInsertDto.AuditGroup,
                Comments = auditInsertDto.Comments,
                LastUpdated = auditInsertDto.LastUpdated,
                UpdatedBy = auditInsertDto.UpdatedBy,
                Active = auditInsertDto.Active,
            };
        }

        /// <summary>
        /// CQRS-lite: Executes the create command.
        /// In a full CQRS implementation, this would delegate to a command handler or mediator.
        /// </summary>
        private async Task<int> ExecuteCreateCommandAsync(AuditGroup command)
        {
            // Command handler logic - delegates to the service layer
            var tResult = await mAuditGroupService.InsertAsync(command);
            // tResult is Result<int>, so extract the value or handle failure
            if (tResult.IsSuccess)
                return tResult.Value;
            else
                throw new InvalidOperationException($"Failed to create AuditGroupName: {tResult.ErrorMessage ?? "Unknown error"}");
        }

        /// <summary>
        /// CQRS-lite: Creates a command for updating an audit group.
        /// In a full CQRS implementation, this would be a separate command object.
        /// </summary>
        private AuditGroup CreateUpdateCommand(AuditGroupViewModel auditUpdateDto)
        {
            Guard.Against.Null(auditUpdateDto, nameof(auditUpdateDto), "AuditGroupViewModel cannot be null when creating update command.");
            return new AuditGroup
            {
                AuditGroupID = auditUpdateDto.AuditGroupID,
                AuditGroupName = auditUpdateDto.AuditGroup,
                Comments = auditUpdateDto.Comments,
                LastUpdated = auditUpdateDto.LastUpdated,
                UpdatedBy = GetCurrentUsername(),// ✅ Use authenticated user
                Active = auditUpdateDto.Active,
            };
        }

        /// <summary>
        /// CQRS-lite: Executes the update command.
        /// In a full CQRS implementation, this would delegate to a command handler or mediator.
        /// </summary>
        private async Task ExecuteUpdateCommandAsync(int id, AuditGroup command)
        {
            // Command handler logic - delegates to the service layer
            await mAuditGroupService.UpdateAsync(id, command);
        }

        [Obsolete("Use CreateInsertCommand for CQRS-lite pattern")]
        private AuditGroup GenerateInsertAuditGroup(AuditGroupViewModel auditInsertDto)
        {
            if (auditInsertDto == null)
                throw new ArgumentNullException(nameof(auditInsertDto));

            var tAuditGroup = new AuditGroup()
            {
                AuditGroupID = auditInsertDto.AuditGroupID,
                AuditGroupName = auditInsertDto.AuditGroup,
                Comments = auditInsertDto.Comments,
                LastUpdated = auditInsertDto.LastUpdated,
                UpdatedBy = auditInsertDto.UpdatedBy,
                Active = auditInsertDto.Active,
            };

            return tAuditGroup;
        }
        #endregion
    }
}
