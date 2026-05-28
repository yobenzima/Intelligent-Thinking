using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Models.ViewModels.Roles;

public class UserRoleAssignmentDto
{
    public string UserId { get; set; } = String.Empty;
    public string UserName { get; set; } = String.Empty;
    public string Email { get; set; } = String.Empty;
    public List<RoleDto> Roles { get; set; } = new();
}
