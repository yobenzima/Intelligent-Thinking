using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class HandheldReplication
{
    [Required]
    [MaxLength(25)]
    public string SQLUser { get; set; } 
    [Required]
    public int UserID { get; set; }
    [Required]
    public int SiteAuditID { get; set; }
    [Required]
    public int AuditID { get; set; }
    [Required]
    public int SiteID { get; set; }
    public int? ParentSiteID { get; set; }
    public int? HandheldProfileID { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 