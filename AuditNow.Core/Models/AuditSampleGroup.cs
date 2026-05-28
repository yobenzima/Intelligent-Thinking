using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AuditSampleGroup
{
    [Key]
    public int AuditSampleGroupID { get; set; }
    [Required]
    public int AuditID { get; set; }
    [Required]
    public int SampleGroupID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
}
 