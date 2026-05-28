using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Laboratory : BaseEntity
{
    [Required]
    public int LaboratoryID { get; set; }
    [Required]
    [MaxLength(200)]
    public string LabName { get; set; } 
    [Required]
    [MaxLength(200)]
    public string Address1 { get; set; } 
    [Required]
    [MaxLength(200)]
    public string Address2 { get; set; } 
    [MaxLength(200)]
    public string? Address3 { get; set; }
    [MaxLength(200)]
    public string? Address4 { get; set; }
    [MaxLength(12)]
    public string? PostCode { get; set; }
    [MaxLength(25)]
    public string? Tel { get; set; }
    [MaxLength(25)]
    public string? Fax { get; set; }
    [MaxLength(200)]
    public string? Email { get; set; }
    [MaxLength(200)]
    public string? Website { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 