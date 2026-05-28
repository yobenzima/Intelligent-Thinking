namespace AuditNow.Core.Models.ViewModels.Contacts;

/// <summary>
/// Read model for displaying contact data
/// </summary>
public record ContactResponse
{
    public int ContactID { get; init; }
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
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
    public Guid ReplID { get; init; }
    public int? ReportPermissionID { get; init; }
    public bool? IsPasswordChanged { get; init; }
}
