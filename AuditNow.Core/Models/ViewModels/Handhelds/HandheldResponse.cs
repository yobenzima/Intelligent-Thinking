namespace AuditNow.Core.Models.ViewModels.Handhelds;

/// <summary>
/// Read model for displaying handheld data
/// </summary>
public record HandheldResponse
{
    public int HandheldID { get; init; }
    public string? HandheldName { get; init; }
    public string? SQLUser { get; init; }
    public string? SQLPassword { get; init; }
    public byte[]? ConfigFile { get; init; }
    public DateTime? ConfigTimestamp { get; init; }
    public DateTime LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; }
}
