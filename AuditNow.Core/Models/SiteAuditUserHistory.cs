using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditUserHistory : BaseEntity
{
    [Required]
    public int SiteAuditUserHistoryID { get; set; }
    [Required]
    public int SiteAuditID { get; set; }
    [Required]
    public int PreviousUserID { get; set; }
    [Required]
    public int CurrentUserID { get; set; }
    [MaxLength(400)]
    public string? Comment { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 