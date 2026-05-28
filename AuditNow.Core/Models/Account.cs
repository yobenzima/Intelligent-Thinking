using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Account
{
    [Key]
    public int AccountID { get; set; }
    public int? AccountGroupID { get; set; }
    [Required]
    [MaxLength(75)]
    public string AccountName { get; set; } 
    public int? ParentAccountID { get; set; }
    [MaxLength(8000)]
    public string? Logo { get; set; }
    [MaxLength(150)]
    public string? LogoPath { get; set; }
    [MaxLength(25)]
    public string? Telephone { get; set; }
    [MaxLength(25)]
    public string? Fax { get; set; }
    [MaxLength(175)]
    public string? Email { get; set; }
    [MaxLength(200)]
    public string? Website { get; set; }
    [Required]
    [MaxLength(75)]
    public string Address1 { get; set; } 
    [Required]
    [MaxLength(75)]
    public string Address2 { get; set; } 
    [MaxLength(75)]
    public string? Address3 { get; set; }
    [MaxLength(75)]
    public string? Address4 { get; set; }
    [MaxLength(15)]
    public string? PostCode { get; set; }
    public int? LastRefAutoNumber { get; set; }
    public int? DateRange { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 