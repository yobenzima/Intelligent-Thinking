using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Contact
{
    [Key]
    public int ContactID { get; set; }
    [Required]
    [MaxLength(12)]
    public string? Salutation { get; set; } 
    [Required]
    [MaxLength(25)]
    public string? FirstName { get; set; } 
    [Required]
    [MaxLength(25)]
    public string? Lastname { get; set; } 
    [Required]
    [MaxLength(50)]
    public string? JobTitle { get; set; } 
    public int? ResponsiblePersonID { get; set; }
    [MaxLength(125)]
    public string? Email { get; set; }
    [Required]
    public bool AddressSameAsSite { get; set; }
    [Required]
    [MaxLength(75)]
    public string? Address1 { get; set; } 
    [Required]
    [MaxLength(75)]
    public string? Address2 { get; set; } 
    [MaxLength(75)]
    public string? Address3 { get; set; }
    [MaxLength(75)]
    public string? Address4 { get; set; }
    [MaxLength(15)]
    public string? PostCode { get; set; }
    [Required]
    [MaxLength(25)]
    public string? Tel { get; set; } 
    [MaxLength(25)]
    public string? Fax { get; set; }
    [MaxLength(25)]
    public string? Mobile { get; set; }
    [MaxLength(50)]
    public string? Password { get; set; }
    public bool? AllowTakeAction { get; set; }
    public bool? AllowNewIncident { get; set; }
    [Required]
    public bool SendEmail { get; set; }
    [Required]
    public bool SendSMS { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
    public int? ReportPermissionID { get; set; }
    public bool? IsPasswordChanged { get; set; }
}
 