namespace AuditNow.CrossCutting.Identity.Models.ViewModels.Roles;

public class RoleCheckboxDto
{
    public string RoleId { get; set; } = String.Empty;
    public string RoleName { get; set; } = String.Empty;
    public bool IsSelected { get; set; }
}
