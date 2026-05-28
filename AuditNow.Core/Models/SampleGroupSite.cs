using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SampleGroupSite
{
    [Key]
    public int SampleGroupSiteID { get; set; }
    [Required]
    public int AccountID { get; set; }
    [Required]
    public int SiteID { get; set; }
    [Required]
    public int SampleGroupID { get; set; }
    [MaxLength(25)]
    public string? SampleScore { get; set; }
    public decimal? SamplePercentage { get; set; }
    public decimal? SamplePassmark { get; set; }
    [Required]
    [MaxLength(15)]
    public string? SiteSampleRefNo { get; set; } 
    public int? LaboratoryUserID { get; set; }
    public int? LaboratoryContactID { get; set; }
    public int? LaboratoryID { get; set; }
    [Required]
    public DateTime OriginalDateDue { get; set; }
    [Required]
    public DateTime DateDue { get; set; }
    public DateTime? SampleStartDate { get; set; }
    public DateTime? SampleEndDate { get; set; }
    [Required]
    public bool IsComplete { get; set; }
    public DateTime? DateComplete { get; set; }
    public bool? IsScheduled { get; set; }
    [Required]
    public bool IsApproved { get; set; }
    [MaxLength(25)]
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public bool? IsAuditReportSent { get; set; }
    public bool? Published { get; set; }
    [MaxLength(50)]
    public string? PublishBy { get; set; }
    public DateTime? PublishDate { get; set; }
    [MaxLength(125)]
    public string? PublishURL { get; set; }
    [MaxLength(6000)]
    public string? SpecialInstructions { get; set; }
    [MaxLength(7000)]
    public string? SiteSampleComments { get; set; }
    [Required]
    public bool CommentsNotRequired { get; set; }
    [Required]
    public bool IncidentsLogged { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool IsExpired { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 