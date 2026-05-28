namespace AuditNow.Core.Models.ViewModels.AffectedParties;

/// <summary>
/// Read model for displaying affected party data
/// </summary>
public record AffectedPartyResponse
{
    public int AffectedPartyID { get; init; }
    public string AffectedPartyName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public DateTime LastUpdated { get; init; }
    public bool Active { get; init; }
}
