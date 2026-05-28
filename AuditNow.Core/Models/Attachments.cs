using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Attachments : BaseEntity
{
    [Required]
    public int AttachmentID { get; set; }
    public int? EmailID { get; set; }
    public int? SiteAuditID { get; set; }
    public int? SampleGroupSiteID { get; set; }
    public int? IncidentActionID { get; set; }
    public int? IncidentID { get; set; }
    public int? ActionsID { get; set; }
    [MaxLength(8000)]
    public string? Attachment { get; set; }
    [MaxLength(75)]
    public string? FileName { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
}
 