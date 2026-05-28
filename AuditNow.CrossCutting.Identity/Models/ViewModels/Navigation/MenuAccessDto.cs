using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;

public class MenuAccessDto
{    
    public List<RoleDto> Roles { get; set; } = new();
    public List<MenuItem> Menus { get; set; } = new();
    public List<string> AssignedMenus { get; set; } = new();
    public List<string> AssignedPermissions { get; set; } = new();
    public List<PermissionDto> Permissions { get; set; } = new();
}
