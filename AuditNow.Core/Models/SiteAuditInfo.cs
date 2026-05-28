using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditInfo
{
    [Key]
    public long SiteAuditInfoID { get; set; }
    [Required]
    public long SiteAuditID { get; set; }
    [Required]
    public int AuditInfoID { get; set; }
    public long? AuditInfoOptionID { get; set; }
    [MaxLength(100)]
    public string? AuditInfoResult { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid rowguid { get; set; }
}
 