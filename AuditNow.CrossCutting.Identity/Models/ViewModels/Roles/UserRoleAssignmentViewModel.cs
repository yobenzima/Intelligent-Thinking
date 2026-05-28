using AuditNow.CrossCutting.Identity.Models.ViewModels.Roles;

namespace AuditNow.Web.Models.ViewModels;

public class UserRoleAssignmentViewModel
{
    public string UserId { get; set; } = "";

    public string UserName { get; set; } = "";

    public string Email { get; set; } = "";

    public List<RoleCheckboxDto> Roles { get; set; } = new();
}
