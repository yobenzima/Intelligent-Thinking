namespace AuditNow.Core.Models.ViewModels.HandheldProfiles;

/// <summary>
/// Command model for updating an existing handheld profile
/// </summary>
public record UpdateHandheldProfileRequest
{
    public int HandheldProfileID { get; init; }
    public string HandheldProfileName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy, ReplID are set by the system
}
