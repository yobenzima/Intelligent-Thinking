namespace AuditNow.Core.Models.ViewModels.DistributionListContacts;

/// <summary>
/// Read model for displaying distribution list contact data
/// </summary>
public record DistributionListContactResponse
{
    public int DistributionListContactID { get; init; }
    public int DistributionListID { get; init; }
    public int? ContactID { get; init; }
    public int? UserID { get; init; }
    public DateTime LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; }
}
