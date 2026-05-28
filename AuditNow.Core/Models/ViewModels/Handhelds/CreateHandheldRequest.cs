namespace AuditNow.Core.Models.ViewModels.Handhelds;

/// <summary>
/// Command model for creating a new handheld
/// </summary>
public record CreateHandheldRequest
{
    public string? HandheldName { get; init; }
    public string? SQLUser { get; init; }
    public string? SQLPassword { get; init; }
    public byte[]? ConfigFile { get; init; }
    public DateTime? ConfigTimestamp { get; init; }
    public DateTime LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
}
