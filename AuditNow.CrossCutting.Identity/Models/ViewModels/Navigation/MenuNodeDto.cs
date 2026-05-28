namespace AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;

public class MenuNodeDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string DisplayName { get; set; } = String.Empty;
    public string? IconClass { get; set; }
    public List<MenuNodeDto> Children { get; set; } = new();
}
