using AuditNow.CrossCutting.Identity.Data;
using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.CrossCutting.Identity.Models;
using AuditNow.CrossCutting.Identity.Models.ViewModels.Roles;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[ApiController]
[Route("api/userroles")]
[Authorize] // later restrict to Admin
public class UserRoleController : ControllerBase
{
    private readonly UserManager<ApplicationUser> mUserManager;
    private readonly RoleManager<ApplicationRole> mRoleManager;

    public UserRoleController(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        mUserManager = userManager;
        mRoleManager = roleManager;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        // All users and tRoles, then determine which tRoles each tUser has
        var tUsers = mUserManager.Users.ToList();
        var tRoles = mRoleManager.Roles.ToList();

        // List of User / Role assignments
        var tUserRoleAssignment = new List<UserRoleAssignmentDto>();

        // For each tUser, get their roles and build the assignment list
        foreach(var tUser in tUsers)
        {
            // Get the roles for this tUser
            var tUserRoles = await mUserManager.GetRolesAsync(tUser);

            // Assign the user and their role selections
            tUserRoleAssignment.Add(new UserRoleAssignmentDto
            {
                UserId = tUser.Id.ToString(),
                UserName = tUser.UserName!,
                Email = tUser.Email!,
                Roles = tRoles.Select(r => new RoleDto
                {
                    RoleId = r.Id.ToString(),
                    RoleName = r.Name!,
                    IsSelected = tUserRoles.Contains(r.Name!)
                }).ToList()
            });
        }

        return Ok(tUserRoleAssignment);
    }

    [HttpPost("update")]
    public async Task<IActionResult> Update(UserRoleUpdateDto model)
    {
        var user = await mUserManager.FindByIdAsync(model.UserId);

        if(user == null)
            return NotFound();

        var currentRoles = await mUserManager.GetRolesAsync(user);

        await mUserManager.RemoveFromRolesAsync(user, currentRoles);

        if(model.SelectedRoles != null && model.SelectedRoles.Any())
        {
            await mUserManager.AddToRolesAsync(user, model.SelectedRoles);
        }

        return Ok();
    }
}
