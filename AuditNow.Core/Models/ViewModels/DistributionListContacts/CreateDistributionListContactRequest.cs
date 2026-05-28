namespace AuditNow.Core.Models.ViewModels.DistributionListContacts;

/// <summary>
/// Command model for creating a new distribution list contact
/// </summary>
public record CreateDistributionListContactRequest
{
    public int DistributionListID { get; init; }
    public int? ContactID { get; init; }
    public int? UserID { get; init; }
    // Active defaults to true (set in service/controller)
    // DistributionListContactID, LastUpdated, UpdatedBy are set by the system
}
