using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class GH_Report_QuestionCategory : BaseEntity
{
    [Required]
    public int GHQuestionCategoryID { get; set; }
    public int? SiteAuditID { get; set; }
    public int? ResultID { get; set; }
    [MaxLength(500)]
    public string? AuditFlightNo { get; set; }
    [MaxLength(500)]
    public string? AuditACType { get; set; }
    [MaxLength(500)]
    public string? AuditACRegistration { get; set; }
    [MaxLength(500)]
    public string? Auditor { get; set; }
    [MaxLength(75)]
    public string? SiteName { get; set; }
    public int? SiteID { get; set; }
    public int? QuestionID { get; set; }
    [MaxLength(5000)]
    public string? Question { get; set; }
    [MaxLength(5000)]
    public string? EffectivenessQuestions { get; set; }
    public int? QuestionOrder { get; set; }
    [MaxLength(100)]
    public string? Section { get; set; }
    [MaxLength(200)]
    public string? SectionBreakDown { get; set; }
    [MaxLength(150)]
    public string? Qtype { get; set; }
    public int? QuestionTypeID { get; set; }
    [MaxLength(500)]
    public string? Results { get; set; }
    [MaxLength(500)]
    public string? QuestionValue { get; set; }
    public decimal? ResultValue { get; set; }
    public decimal? TimeResult { get; set; }
    public bool? IsNonCompliant { get; set; }
    public DateTime? DateDue { get; set; }
    [MaxLength(5000)]
    public string? Comments { get; set; }
}
 