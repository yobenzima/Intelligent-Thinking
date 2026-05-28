using AuditNow.CrossCutting.Identity;
using AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers;

[ApiController]
[Route("api/usercontext")]
[Authorize]
public class UserContextController : ControllerBase
{
    private readonly IUserAuthorizationService mUserAuthService;

    public UserContextController(IUserAuthorizationService userAuthService)
    {
        mUserAuthService = userAuthService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var menus = await mUserAuthService.GetMenuTreeAsync(User);

        var tPermissions = await mUserAuthService.GetPermissionsAsync(User);

        var result = new UserContextDto
        {
            Menus = menus,
            Permissions = tPermissions.ToList()
        };

        return Ok(result);
    }
}
