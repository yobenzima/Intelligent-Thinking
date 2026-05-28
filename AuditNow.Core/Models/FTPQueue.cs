using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class FTPQueue : BaseEntity
{
    [Required]
    public int FTPQueueID { get; set; }
    [MaxLength(125)]
    public string? DocumentName { get; set; }
    [MaxLength(8000)]
    public string? Document { get; set; }
    [Required]
    public DateTime AuditDate { get; set; }
    [Required]
    public int FTPSiteID { get; set; }
    public int? SiteID { get; set; }
    [Required]
    public DateTime DateQueued { get; set; }
    public DateTime? DateUploaded { get; set; }
    [Required]
    public bool IsUploaded { get; set; }
}
 