namespace AuditNow.Core.Models.ViewModels.Handhelds;

/// <summary>
/// Command model for updating an existing handheld
/// </summary>
public record UpdateHandheldRequest
{
    public int HandheldID { get; init; }
    public string HandheldName { get; init; } = string.Empty;
    public string? SQLUser { get; init; }
    public string? SQLPassword { get; init; }
    public byte[]? ConfigFile { get; init; }
    public DateTime? ConfigTimestamp { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy, ReplID are set by the system
}
