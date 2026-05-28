namespace AuditNow.Core.Models.ViewModels.Settings;

public record UpdateSettingsRequest
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public bool Active { get; init; } = true;
}
