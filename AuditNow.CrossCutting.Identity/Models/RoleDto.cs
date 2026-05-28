namespace AuditNow.CrossCutting.Identity.Models;

public class RoleDto
{
    public string RoleId { get; set; } = String.Empty;
    public string RoleName { get; set; } = String.Empty;
    public bool IsSelected { get; set; }
}
