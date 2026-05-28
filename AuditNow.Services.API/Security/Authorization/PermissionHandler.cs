using AuditNow.CrossCutting.Identity;

using Microsoft.AspNetCore.Authorization;

namespace AuditNow.Services.API.Security.Authorization;

public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IUserAuthorizationService mUserAuthService;

    public PermissionHandler(IUserAuthorizationService userAuthService)
    {
        mUserAuthService = userAuthService;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        // Check if the user is authenticated
        var tUser = context.User;
        if(tUser == null || !tUser.Identity!.IsAuthenticated)
            return;

        // Retrieve the user's permissions from the IUserAuthorizationService
        var tPermissions = await mUserAuthService.GetPermissionsAsync(tUser);

        // Check if the user has the required permission
        if(tPermissions.Contains(requirement.Permission))
        {
            // If the user has the required permission, succeed the requirement
            context.Succeed(requirement);
        }
    }
}
