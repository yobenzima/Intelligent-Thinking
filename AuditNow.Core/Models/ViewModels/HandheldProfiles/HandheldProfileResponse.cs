namespace AuditNow.Core.Models.ViewModels.HandheldProfiles;

/// <summary>
/// Read model for displaying handheld profile data
/// </summary>
public record HandheldProfileResponse
{
    public int HandheldProfileID { get; init; }
    public string HandheldProfileName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
    public Guid ReplID { get; init; }
}
