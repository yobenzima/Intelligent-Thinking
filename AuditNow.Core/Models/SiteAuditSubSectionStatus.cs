using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditSubSectionStatus : BaseEntity
{
    [Required]
    public int SiteAuditSubSectionStatusID { get; set; }
    [Required]
    public int SiteAuditID { get; set; }
    public decimal? SubSectionScore { get; set; }
    public decimal? SubSectionPassMark { get; set; }
    [Required]
    public int SubSectionID { get; set; }
    [MaxLength(8000)]
    public string? SubSectionComments { get; set; }
    [Required]
    public bool IsOptionalSelected { get; set; }
    [Required]
    public bool IsCompleted { get; set; }
    [MaxLength(8000)]
    public string? OptionsSelectedComments { get; set; }
    public bool? IsApproved { get; set; }
    [MaxLength(25)]
    public string? ApprovedBy { get; set; }
    public DateTime? DateApproved { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 