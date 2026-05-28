using AuditNow.CrossCutting.Identity;
using AuditNow.CrossCutting.Identity.Data;
using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.CrossCutting.Identity.Models;
using AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using System.Security.Claims;

namespace AuditNow.Services.Security;

public class UserAuthorizationService : IUserAuthorizationService
{
    private readonly AuditNowIdentityDbContext mIdentityDbContext;
    private readonly UserManager<ApplicationUser> mUserManager;

    public UserAuthorizationService(AuditNowIdentityDbContext context, UserManager<ApplicationUser> userManager)
    {
        mIdentityDbContext = context;
        mUserManager = userManager;
    }

    public async Task<List<MenuItemDto>> GetMenuTreeAsync(ClaimsPrincipal user)
    {
        // Get user ID
        var tUserId = mUserManager.GetUserId(user);

        // If user ID is null or empty, return empty menu
        if (string.IsNullOrEmpty(tUserId))
            return [];

        // Parse user ID to GUID
        if (!Guid.TryParse(tUserId, out var tUserGuid))
            return [];

        // Get user role IDs
        var tRoleIds =
            await mIdentityDbContext.UserRoles.Where(x => x.UserId == tUserGuid)
                .Select(x =>
                    x.RoleId)
                .ToListAsync();

        // Get allowed menu IDs
        var tAllowedMenuIds = await mIdentityDbContext.RoleMenuItems
                .Where(x => tRoleIds.Contains(x.RoleId))
                .Select(x => x.MenuItemId)
                .Distinct()
                .ToListAsync();

        // Load menus
        var tAllMenus = await mIdentityDbContext.MenuItems
                .Where(x => x.IsEnabled)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

        // My Account actions are surfaced in the user dropdown (top-right),
        // so we keep that branch out of the main top navigation tree.
        var tMyAccountRootIds = tAllMenus
            .Where(x => x.ParentId == null && x.DisplayName == "My Account")
            .Select(x => x.Id)
            .ToHashSet();

        if (tMyAccountRootIds.Any())
        {
            var tExcludedIds = new HashSet<Guid>(tMyAccountRootIds);
            bool tChanged;
            do
            {
                tChanged = false;
                foreach (var menu in tAllMenus.Where(m => m.ParentId.HasValue && tExcludedIds.Contains(m.ParentId.Value)))
                {
                    if (tExcludedIds.Add(menu.Id))
                        tChanged = true;
                }
            }
            while (tChanged);

            tAllMenus = tAllMenus
                .Where(x => !tExcludedIds.Contains(x.Id))
                .ToList();
        }

        var tPublicMenuIds = tAllMenus
            .Where(x =>
                (x.Controller == "Home" && x.Action == "Index") ||
                (x.Controller == "Dashboard" && x.Action == "Index") ||
                (x.Controller == "UserAccount" && x.Action == "Welcome") ||
                (x.Controller == "UserAccount" && x.Action == "UpdateUserDetails"))
            .Select(x => x.Id)
            .ToHashSet();

        return BuildMenuTree(tAllMenus, tAllowedMenuIds, tPublicMenuIds, null);
    }

    private List<MenuItemDto> BuildMenuTree(List<MenuItem> allMenus, List<Guid> allowedIds, HashSet<Guid> publicIds, Guid? parentId)
    {
        return allMenus
            .Where(x =>
                x.ParentId == parentId)

            .Select(menu =>
            {
                var tChildren =
                    BuildMenuTree(
                        allMenus,
                        allowedIds,
                        publicIds,
                        menu.Id);

                bool tCanAccess =
                    allowedIds.Contains(menu.Id)
                    || publicIds.Contains(menu.Id);

                // Hide menu if:
                // no access AND no child access
                if (!tCanAccess &&
                    !tChildren.Any())
                {
                    return null;
                }

                return new MenuItemDto
                {
                    Id = menu.Id,
                    DisplayName = menu.DisplayName,
                    Controller = menu.Controller,
                    Action = menu.Action,
                    Area = menu.Area,
                    IconClass = menu.IconClass,
                    SortOrder = menu.SortOrder,
                    Children = tChildren
                };
            })
            .Where(x => x != null)
            .Cast<MenuItemDto>()
            .ToList();
    }

    public async Task<HashSet<string>> GetPermissionsAsync(ClaimsPrincipal user)
    {
        // 1. Get user id (string)
        var userId = mUserManager.GetUserId(user);

        if (!Guid.TryParse(userId, out var userGuid))
            return new HashSet<string>();

        // 2. Get role ids for user
        var roleIds = await mIdentityDbContext.UserRoles
            .Where(ur => ur.UserId == userGuid)
            .Select(ur => ur.RoleId)
            .ToListAsync();

        if (!roleIds.Any())
            return new HashSet<string>();

        // 3. Get tPermissions via RolePermissions
        var tPermissions = await mIdentityDbContext.RolePermissions
            .Where(rp => roleIds.Contains(rp.RoleId))
            .Select(rp => rp.Permission.Code) // <-- important
            .Distinct()
            .ToListAsync();

        return tPermissions.ToHashSet();
    }
}