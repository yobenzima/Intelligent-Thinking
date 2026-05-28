namespace AuditNow.Core.Models.ViewModels.HandheldProfiles;

/// <summary>
/// Command model for creating a new handheld profile
/// </summary>
public record CreateHandheldProfileRequest
{
    public string HandheldProfileName { get; init; } = string.Empty;
    public string? Description { get; init; }
    // Active defaults to true (set in service/controller)
    // HandheldProfileID, LastUpdated, UpdatedBy, ReplID are set by the system
}
