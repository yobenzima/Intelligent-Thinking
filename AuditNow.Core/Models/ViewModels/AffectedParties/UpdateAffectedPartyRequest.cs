namespace AuditNow.Core.Models.ViewModels.AffectedParties;

/// <summary>
/// Command model for updating an existing affected party
/// </summary>
public record UpdateAffectedPartyRequest
{
    public int AffectedPartyID { get; init; }
    public string AffectedPartyName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
