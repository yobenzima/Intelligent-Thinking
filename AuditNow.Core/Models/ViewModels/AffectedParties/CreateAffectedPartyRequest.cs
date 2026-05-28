namespace AuditNow.Core.Models.ViewModels.AffectedParties;

/// <summary>
/// Command model for creating a new affected party
/// </summary>
public record CreateAffectedPartyRequest
{
    public string AffectedPartyName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    // Active defaults to true (set in service/controller)
    // AffectedPartyID, LastUpdated, UpdatedBy are set by the system
}
