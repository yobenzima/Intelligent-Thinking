using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AuditImage
{
    [Key]
    public int AuditImageID { get; set; }
    [Required]
    public int AuditID { get; set; }
    [Required]
    public int ParentImageID { get; set; }
    [MaxLength(8000)]
    public string? Image { get; set; }
    [Required]
    public DateTime lastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 