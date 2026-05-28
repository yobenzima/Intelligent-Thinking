using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SampleStatus : BaseEntity
{
    [Required]
    public int SampleStatusID { get; set; }
    [Required]
    [MaxLength(50)]
    public string SampleReferenceNo { get; set; } 
    public int? SampleGroupSiteID { get; set; }
    public int? SiteAuditID { get; set; }
    [Required]
    public int SampleID { get; set; }
    [Required]
    public bool IsTaken { get; set; }
    public bool? IsOptional { get; set; }
    [MaxLength(300)]
    public string? Comment { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 