using System;
using System.Collections.Generic;
using System.Text;

using System.Security.Claims;

using AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;

namespace AuditNow.CrossCutting.Identity;

public interface IUserAuthorizationService
{
    Task<List<MenuItemDto>> GetMenuTreeAsync(ClaimsPrincipal user);
    Task<HashSet<string>> GetPermissionsAsync(ClaimsPrincipal user);
}
