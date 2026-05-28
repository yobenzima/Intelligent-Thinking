using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Models.ViewModels.Roles;

public class UserRoleUpdateDto
{
    public string UserId { get; set; } = string.Empty;
    public List<string> SelectedRoles { get; set; } = new();
}
