using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class GHReport : BaseEntity
{
    [Required]
    public int GHReportID { get; set; }

    public int? ResultID { get; set; }
    public int? SiteAuditID { get; set; }
    public int? ParentCategoryID { get; set; }
    [MaxLength(200)]
    public string? ParentQuestionCategory { get; set; }
    public decimal? ParentPassmark { get; set; }
    public int? QuestionCategoryID { get; set; }
    [MaxLength(200)]
    public string? QuestionCategory { get; set; }
    public decimal? Passmark { get; set; }
    public int? QuestionID { get; set; }
    [MaxLength(300)]
    public string? Question { get; set; }
    public int? LocationID { get; set; }
    [MaxLength(200)]
    public string? Location { get; set; }
    public int? SiteID { get; set; }
    [MaxLength(200)]
    public string? SiteName { get; set; }
    [MaxLength(50)]
    public string? AuditFlightNo { get; set; }
    [MaxLength(50)]
    public string? AuditACType { get; set; }
    [MaxLength(50)]
    public string? AuditACRegistration { get; set; }
    public DateTime? AuditDate { get; set; }
    public DateTime? DateDue { get; set; }
    [MaxLength(200)]
    public string? Auditor { get; set; }
    public int? QuestionTotalScore { get; set; }
    public int? OptionScore { get; set; }
    public int? NonConformanceTypeID { get; set; }
    public int? DefaultCommentID { get; set; }
    [MaxLength(6000)]
    public string? QCComments { get; set; }
    [MaxLength(8000)]
    public string? ARComments { get; set; }
    [MaxLength(400)]
    public string? ARCComments { get; set; }
    public int? ARCCommentID { get; set; }
}
 