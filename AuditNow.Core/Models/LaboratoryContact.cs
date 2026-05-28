using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class LaboratoryContact : BaseEntity
{
    [Required]
    public int LaboratoryContactID { get; set; }
    [Required]
    public int LaboratoryID { get; set; }
    public int? ContactID { get; set; }
    public int? UserID { get; set; }
    [Required]
    public bool IsLaboratoryMainContact { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(12)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 