using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AuditInfoOption
{
    [Key]
    public long AuditInfoOptionID { get; set; }
    [Required]
    public int AuditInfoID { get; set; }
    [Required]
    [MaxLength(100)]
    public string AuditInfoOptionName { get; set; } 
    [Required]
    public long AuditInfoOptionOrder { get; set; }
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
 