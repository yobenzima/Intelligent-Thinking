namespace AuditNow.Core.Models.ViewModels.Contacts;

/// <summary>
/// Command model for creating a new contact
/// </summary>
public record CreateContactRequest
{
    public string Salutation { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string Lastname { get; init; } = string.Empty;
    public string JobTitle { get; init; } = string.Empty;
    public int? ResponsiblePersonID { get; init; }
    public string? Email { get; init; }
    public bool AddressSameAsSite { get; init; }
    public string Address1 { get; init; } = string.Empty;
    public string Address2 { get; init; } = string.Empty;
    public string? Address3 { get; init; }
    public string? Address4 { get; init; }
    public string? PostCode { get; init; }
    public string Tel { get; init; } = string.Empty;
    public string? Fax { get; init; }
    public string? Mobile { get; init; }
    public string? Password { get; init; }
    public bool? AllowTakeAction { get; init; }
    public bool? AllowNewIncident { get; init; }
    public bool SendEmail { get; init; }
    public bool SendSMS { get; init; }
    public int? ReportPermissionID { get; init; }
    // Active defaults to true (set in service/controller)
    // ContactID, LastUpdated, UpdatedBy, ReplID, IsPasswordChanged are set by the system
}
