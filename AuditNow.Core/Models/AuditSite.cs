using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AuditSite
{
    [Key]
    public int AuditSiteID { get; set; }
    [Required]
    public int AuditID { get; set; }
    [Required]
    public int SiteID { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(12)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 