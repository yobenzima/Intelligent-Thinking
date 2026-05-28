namespace AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;

public class MenuAccessUpdateDto
{
    public List<string> SelectedMenus { get; set; } = new();
    public List<string> SelectedPermissions { get; set; } = new();
}
