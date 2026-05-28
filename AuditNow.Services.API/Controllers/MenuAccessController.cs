using AuditNow.CrossCutting.Identity.Data;
using AuditNow.CrossCutting.Identity.Models;
using AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;
using AuditNow.CrossCutting.Identity.Security;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuditNow.Services.API.Controllers;

[ApiController]
[Route("api/menuaccess")]
[Authorize]
public class MenuAccessController : ControllerBase
{
    private readonly AuditNowIdentityDbContext mIdentityDbContext;

    public MenuAccessController(AuditNowIdentityDbContext context)
    {
        mIdentityDbContext = context;
    }

    [HttpGet]
    [Permission("MenuAccess.View")]
    public async Task<IActionResult> Get()
    {
        var tUserRoles = await mIdentityDbContext.Roles
            .OrderBy(r => r.Name)
            .Select(r => new RoleDto
            {
                RoleId = r.Id.ToString(),
                RoleName = r.Name!
            })
            .ToListAsync();

        var tMenuItems = await mIdentityDbContext.MenuItems
            .Where(x => x.IsEnabled)
            .OrderBy(x => x.SortOrder)
            .ToListAsync();

        var tRoleMenuItems = await mIdentityDbContext.RoleMenuItems
            .ToListAsync();

        var tPermissions = await mIdentityDbContext.Permissions.ToListAsync();

        var tRolePermissions = await mIdentityDbContext.RolePermissions.ToListAsync();

        var tResult = new MenuAccessDto
        {
            Roles = tUserRoles,
            Menus = tMenuItems,
            AssignedMenus = tRoleMenuItems
                .Select(x => $"{x.RoleId}_{x.MenuItemId}")
                .ToList(),
            AssignedPermissions = tRolePermissions
                .Select(x => $"{x.RoleId}_{x.PermissionsId}")
                .ToList(),
            Permissions = tPermissions.Select(p => new PermissionDto
            {
                Id = p.Id,
                Code = p.Code!,
                Description = p.Description!,
                Category = p.Category!,
                MenuItemId = p.MenuItemId.HasValue ? p.MenuItemId.Value.ToString() : string.Empty,
                ActionName = GetActionName(p.Code),
                ResourceName = GetResourceName(p.Code)
            }).ToList()
        };

        return Ok(tResult);
    }

    [HttpPost("save")]
    [Permission("MenuAccess.Edit")]
    public async Task<IActionResult> Save([FromBody] MenuAccessUpdateDto model)
    {
        if (model == null || model.SelectedMenus == null)
            return BadRequest("Invalid payload");

        var tSelectedPermissions = model.SelectedPermissions ?? [];

        var tParseRoleMenuItems = new HashSet<(Guid RoleId, Guid MenuItemId)>();
        foreach (var key in model.SelectedMenus.Where(x => !string.IsNullOrWhiteSpace(x)))
        {
            var tParts = key.Split('_');
            if (tParts.Length != 2)
                continue;

            if (Guid.TryParse(tParts[0], out var tRoleId) && Guid.TryParse(tParts[1], out var tMenuItemId))
                tParseRoleMenuItems.Add((tRoleId, tMenuItemId));
        }

        var tParseRolePermissions = new HashSet<(Guid RoleId, Guid PermissionId)>();
        foreach (var key in tSelectedPermissions.Where(x => !string.IsNullOrWhiteSpace(x)))
        {
            var tParts = key.Split('_');
            if (tParts.Length != 2)
                continue;

            if (Guid.TryParse(tParts[0], out var tRoleId) && Guid.TryParse(tParts[1], out var tPermissionId))
                tParseRolePermissions.Add((tRoleId, tPermissionId));
        }

        // Remove tExistingRoleMenuItems assignments
        var tExistingRoleMenuItems = mIdentityDbContext.RoleMenuItems;
        mIdentityDbContext.RoleMenuItems.RemoveRange(tExistingRoleMenuItems);

        // Insert new ones
        foreach (var item in tParseRoleMenuItems)
        {
            mIdentityDbContext.RoleMenuItems.Add(new RoleMenuItem
            {
                RoleId = item.RoleId,
                MenuItemId = item.MenuItemId
            });
        }

        // Remove tExistingRoleMenuItems permissions
        mIdentityDbContext.RolePermissions.RemoveRange(mIdentityDbContext.RolePermissions);

        // Add new ones
        foreach (var item in tParseRolePermissions)
        {
            mIdentityDbContext.RolePermissions.Add(new RolePermission
            {
                RoleId = item.RoleId,
                PermissionsId = item.PermissionId
            });
        }
        using var tTransaction = await mIdentityDbContext.Database.BeginTransactionAsync();

        try
        {
            await mIdentityDbContext.SaveChangesAsync();
            await tTransaction.CommitAsync();
            return Ok(new { success = true });
        }
        catch
        {
            await tTransaction.RollbackAsync();
            throw; // Let the global exception handler deal with it, and ensure we don't end up in a half-updated state.
                   // TODO: Enhance this to return a more specific error.
        }
    }

    private static string GetActionName(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return string.Empty;

        var tLastDot = code.LastIndexOf('.');
        if (tLastDot < 0 || tLastDot >= code.Length - 1)
            return code;

        return code[(tLastDot + 1)..];
    }

    private static string GetResourceName(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return string.Empty;

        var tLastDot = code.LastIndexOf('.');
        if (tLastDot <= 0)
            return code;

        return code[..tLastDot];
    }
}
