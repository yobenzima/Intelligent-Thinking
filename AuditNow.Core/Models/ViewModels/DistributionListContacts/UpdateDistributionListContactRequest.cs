namespace AuditNow.Core.Models.ViewModels.DistributionListContacts;

/// <summary>
/// Command model for updating an existing distribution list contact
/// </summary>
public record UpdateDistributionListContactRequest
{
    public int DistributionListContactID { get; init; }
    public int DistributionListID { get; init; }
    public int? ContactID { get; init; }
    public int? UserID { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
