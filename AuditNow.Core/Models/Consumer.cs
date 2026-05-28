using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Consumer : BaseEntity
{
    [Required]
    public int ConsumerID { get; set; }
    [Required]
    [MaxLength(12)]
    public string Salutation { get; set; } 
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } 
    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } 
    [MaxLength(50)]
    public string? IDNumber { get; set; }
    [Required]
    [MaxLength(50)]
    public string Address1 { get; set; } 
    [Required]
    [MaxLength(50)]
    public string Address2 { get; set; } 
    [MaxLength(50)]
    public string? Address3 { get; set; }
    [MaxLength(50)]
    public string? Address4 { get; set; }
    [MaxLength(20)]
    public string? PostCode { get; set; }
    [MaxLength(25)]
    public string? Tel { get; set; }
    [MaxLength(25)]
    public string? Fax { get; set; }
    [MaxLength(25)]
    public string? Mobile { get; set; }
    [MaxLength(175)]
    public string? Email { get; set; }
    [Required]
    public bool SendEmail { get; set; }
    [Required]
    public bool SendSMS { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 