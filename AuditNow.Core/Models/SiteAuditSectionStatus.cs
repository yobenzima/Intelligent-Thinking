using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditSectionStatus
{
    [Key]
    public int SiteAuditSectionStatusID { get; set; }
    [Required]
    public int SiteAuditID { get; set; }
    public decimal? SectionScore { get; set; }
    public decimal? SectionPassMark { get; set; }
    [Required]
    public int SectionID { get; set; }
    [Required]
    public bool IsCompleted { get; set; }
    [Required]
    public bool IsOptionalSelected { get; set; }
    [MaxLength(8000)]
    public string? SectionComments { get; set; }
    [MaxLength(8000)]
    public string? OptionsSelectedComments { get; set; }
    public bool? IsApproved { get; set; }
    [MaxLength(25)]
    public string? ApprovedBy { get; set; }
    public DateTime? DateApproved { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 