using AuditNow.Core;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Users;
using AuditNow.Services.Dropdowns;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[Route("api/user")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IEntityService<User> mUserService;
    private readonly ILogger<UserController> mLogger;
    private readonly IValidator<CreateUserRequest> mCreateUserValidator;
    private readonly IValidator<UpdateUserRequest> mUpdateUserValidator;
    private readonly DropdownHelperService mDropdownHelperService;

    public UserController(
        IEntityService<User> userService,
        ILogger<UserController> logger,
        IValidator<CreateUserRequest> createUserValidator,
        IValidator<UpdateUserRequest> updateUserValidator,
        DropdownHelperService dropdownHelperService)
    {
        mUserService = userService;
        mLogger = logger;
        mCreateUserValidator = createUserValidator;
        mUpdateUserValidator = updateUserValidator;
        mDropdownHelperService = dropdownHelperService;
    }

    [HttpGet("GetAllUsers")]
    public IActionResult GetAllUsers()
    {
        var tUsers = mUserService.GetAll();
        return Ok(tUsers);
    }

    // GET api/auditapi/GetUsersPaged?skip=0&take=5
    //[Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetUsersPaged/{skip:int?}/{take:int?}")]
    public IActionResult GetUsersPaged(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<User> tPaged;

        if(!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = mUserService.GetPaged(tPageIndex, tPageSize, showHidden: true);
        else if(active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = mUserService.GetPaged(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = mUserService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<User>(tInactiveRecords, tPageIndex, tPageSize);
        }
        tPaged = mUserService.GetPaged(tPageIndex, tPageSize, showHidden: true);

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    // GET api/auditapi/GetUsersPagedAsync?skip=0&take=5
    //[Authorize(Roles = "Admin, Manager")]
    [HttpGet("GetUsersPagedAsync/{skip:int?}/{take:int?}")]
    public async Task<IActionResult> GetUsersPagedAsync(int skip = 0, int take = 10, bool? active = null)
    {
        var tPageSize = take > 0 ? take : int.MaxValue;
        var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

        IPagedList<User> tPaged;

        if(!active.HasValue)
            // All records requested - pass showHidden = true to get everything
            tPaged = await mUserService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
        else if(active.Value)
            // Active only - pass showHidden = false to exclude inactive
            tPaged = await mUserService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
        else
        {
            // Inactive only - need to filter differently
            // This likely requires a different service method or filtering after retrieval
            var tAllRecords = await mUserService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

            // Note: This approach loses server-side paging benefits
            tPaged = new PagedList<User>(tInactiveRecords, tPageIndex, tPageSize);
        }

        return Ok(new
        {
            result = tPaged.ToList(),
            count = tPaged.TotalCount
        });
    }

    [HttpGet("GetAllUsersAsync")]
    public async Task<IActionResult> GetAllUsersAsyc()
    {
        var tUsers = await mUserService.GetAllAsync();
        return Ok(tUsers);
    }

    [HttpGet("GetUserById")]
    public IActionResult GetUserById(int id)
    {
        var tUser = mUserService.GetById(id);
        return Ok(tUser);
    }

    [HttpGet("GetUserByIdAsync")]
    public async Task<IActionResult> GetUserByIdAsync(int id)
    {
        var tUser = await mUserService.GetByIdAsync(id);
        return Ok(tUser);
    }

    /// <summary>
    /// Gets the user's manager information by user ID. 
    /// This endpoint retrieves the manager details for a specific user, 
    /// which can be used for various purposes such as displaying the manager's name in the UI or for approval workflows. 
    /// The method calls the DropdownHelperService to execute the necessary stored procedure and returns the manager information in the response.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("GetUserManagerByIdAsync")]
    public async Task<IActionResult> GetUserManagerByIdAsync(int id)
    {
        var tUserManagers = await mDropdownHelperService.GetUserManagersAsync(id);
        return Ok(tUserManagers);
    }

    /// <summary>
    /// Gets a list of responsible persons for users.
    /// This endpoint retrieves the responsible persons for users, which can be used for various purposes such as assigning tasks or approvals.
    /// The method calls the DropdownHelperService to execute the necessary stored procedure and returns the responsible persons information in the response.
    /// </summary>
    /// <returns></returns>
    [HttpGet("GetResponsiblePersonsAsync")]
    public async Task<IActionResult> GetResponsiblePersonsAsync()
    {
        var tResponsiblePersons = await mDropdownHelperService.GetResponsiblePersonsAsync();
        return Ok(tResponsiblePersons);
    }

    [Authorize]
    [HttpPost("InsertUserAsync")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> InsertUserAsync([FromBody] CreateUserRequest request)
    {
        mLogger.LogInformation("Creating new User: {Name}", request?.UserName);

        if(request is null)
        {
            mLogger.LogWarning("InsertUserAsync received null request!");
            return BadRequest(new
            {
                success = false,
                message = "Invalid data received"
            });
        }

        try
        {
            // Validate CreateUserRequest directly
            var tValidationResult = await mCreateUserValidator.ValidateAsync(request);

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

                mLogger.LogWarning("InsertUserAsync validation failed: {Errors}",
                    System.Text.Json.JsonSerializer.Serialize(validationErrors));

                return BadRequest(new
                {
                    success = false,
                    message = $"Validation failed: {tErrorMessage}",
                    errors = validationErrors
                });
            }

            var tUser = new User
            {
                UserName = request.UserName,
                Password = request.Password,
                Hint = request.Hint,
                Salutation = request.Salutation,
                FirstName = request.FirstName,
                LastName = request.LastName,
                JobTitle = request.JobTitle,
                ResponsiblePersonID = request.ResponsiblePersonID,
                Email = request.Email,
                Address1 = request.Address1,
                Address2 = request.Address2,
                Address3 = request.Address3,
                Address4 = request.Address4,
                PostCode = request.PostCode,
                Telephone = request.Telephone,
                Fax = request.Fax,
                Mobile = request.Mobile,
                IsAdmin = request.IsAdmin,
                RunEmailEngine = request.RunEmailEngine,
                IsAuditor = request.IsAuditor,
                IsAuthor = request.IsAuthor,
                IsApprover = request.IsApprover,
                IsUser = request.IsUser,
                IsLoggedOn = request.IsLoggedOn,
                IsManager = request.IsManager,
                IsCreateIncident = request.IsCreateIncident,
                IsTakeActions = request.IsTakeActions,
                UserProfileID = request.UserProfileID,
                HandheldProfileID = request.HandheldProfileID,
                ManagerNameID = request.ManagerNameID,
                IsEqual = request.IsEqual,
                SendEmail = request.SendEmail,
                SendSMS = request.SendSMS,
                LastSyncronisation = request.LastSyncronisation,
                CostValue = request.CostValue,
                AuditDaysBack = request.AuditDaysBack,
                AuditDaysForward = request.AuditDaysForward,
                Active = true,
                ReportPermissionID = request.ReportPermissionID,
                IsPasswordChanged = request.IsPasswordChanged,
                LastUpdated = DateTime.Now,
                UpdatedBy = GetCurrentUsername()
            };

            var tResult = await mUserService.InsertAsync(tUser);
            return Ok(tResult);
        }
        catch(Exception ex)
        {
            mLogger.LogError(ex, "Error creating handheld: {Name}", request.UserName);
            return StatusCode(StatusCodes.Status500InternalServerError, BadRequest(ex.Message));
        }
    }

    [Authorize]
    [HttpPatch("PatchUser/{id}")]
    [HttpPut("UpdateUser/{id}")] // Alternative route for PUT semantics
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PatchUser(int id, [FromBody] UpdateUserRequest request)
    {
        mLogger.LogInformation("Updating User ID: {Id} by user: {User}", id, GetCurrentUsername());

        if(request is null)
        {
            mLogger.LogWarning("PatchUser received null request");
            return BadRequest(new
            {
                success = false,
                message = "Invalid data received"
            });
        }

        // Verify URL ID matches request ID
        if(id != request.UserID)
        {
            mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.UserID);
            return BadRequest(new
            {
                success = false,
                message = "ID in URL does not match ID in request body"
            });
        }

        try
        {
            // Check if the handheld exists
            var tExistingUser = await mUserService.GetByIdAsync(id);

            if(tExistingUser is null)
            {
                mLogger.LogWarning("User with ID {Id} not found", id);
                return NotFound(new
                {
                    success = false,
                    message = $"User with ID {id} not found."
                });
            }

            // Validate UpdateUserRequest directly
            var tValidationResult = await mUpdateUserValidator.ValidateAsync(request);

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

                mLogger.LogWarning("PatchUser validation failed for ID {Id}: {Errors}",
                    id, System.Text.Json.JsonSerializer.Serialize(validationErrors));

                return BadRequest(new
                {
                    success = false,
                    message = $"Validation failed: {tErrorMessage}",
                    errors = validationErrors
                });
            }

            var tUser = new User
            {
                UserID = id, // Ensure ID is set from URL, not request body
                UserName = request.UserName,
                Password = request.Password,
                Hint = request.Hint,
                Salutation = request.Salutation,
                FirstName = request.FirstName,
                LastName = request.LastName,
                JobTitle = request.JobTitle,
                ResponsiblePersonID = request.ResponsiblePersonID,
                Email = request.Email,
                Address1 = request.Address1,
                Address2 = request.Address2,
                Address3 = request.Address3,
                Address4 = request.Address4,
                PostCode = request.PostCode,
                Telephone = request.Telephone,
                Fax = request.Fax,
                Mobile = request.Mobile,
                IsAdmin = request.IsAdmin,
                RunEmailEngine = request.RunEmailEngine,
                IsAuditor = request.IsAuditor,
                IsAuthor = request.IsAuthor,
                IsApprover = request.IsApprover,
                IsUser = request.IsUser,
                IsLoggedOn = request.IsLoggedOn,
                IsManager = request.IsManager,
                IsCreateIncident = request.IsCreateIncident,
                IsTakeActions = request.IsTakeActions,
                UserProfileID = request.UserProfileID,
                HandheldProfileID = request.HandheldProfileID,
                ManagerNameID = request.ManagerNameID,
                IsEqual = request.IsEqual,
                SendEmail = request.SendEmail,
                SendSMS = request.SendSMS,
                LastSyncronisation = request.LastSyncronisation,
                CostValue = request.CostValue,
                AuditDaysBack = request.AuditDaysBack,
                AuditDaysForward = request.AuditDaysForward,
                Active = request.Active,
                ReportPermissionID = request.ReportPermissionID,
                IsPasswordChanged = request.IsPasswordChanged,
                LastUpdated = request.LastUpdated,
                UpdatedBy = GetCurrentUsername()
            };

            var tResult = await mUserService.UpdateAsync(id, tUser);
            if(tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully updated User with ID: {Id}", id);
                return Ok(new
                {
                    success = true,
                    userId = tResult.Value,
                    message = "User updated successfully"
                });
            }
            else
            {
                mLogger.LogWarning($"Failed to update User with ID: {id}, Name: {request.UserName}");
                return BadRequest(new
                {
                    success = false,
                    message = $"Failed to update User: {request.UserName}",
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
    [HttpDelete("DeleteUserAsync/{id}")]
    public async Task<IActionResult> DeleteUserAsync(int id)
    {
        try
        {
            // Check if the handheld exists
            var tUser = await mUserService.GetByIdAsync(id);

            if(tUser == null)
            {
                mLogger.LogWarning("User with ID {Id} not found", id);
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            // Perform the delete operation
            var tResult = await mUserService.DeleteAsync(tUser);

            if(tResult.IsSuccess)
            {
                mLogger.LogInformation("Successfully deleted handheld with ID {Id}", id);
                return Ok(new { message = "User deleted successfully.", deletedId = id });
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
    #endregion
}

