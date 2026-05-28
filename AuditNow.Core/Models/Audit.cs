using AuditNow.Core.Models.ViewModels;

using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Audit
{
    [Key]
    public int AuditID { get; set; }
    public int? AuditGroupID { get; set; }
    public string? AuditTitle { get; set; }
    public string? Font { get; set; }
    public int? FontSize { get; set; }
    public bool? FontBold { get; set; }
    public bool? FontItalic { get; set; }
    public bool? FontUnderline { get; set; }
    public decimal? FontColour { get; set; }
    public string? TextAlignment { get; set; }
    public int? TotalAuditScore { get; set; }
    public bool? AuditRepresentativeRequired { get; set; }
    public bool? AuditSignOffRequired { get; set; }
    public bool? UserSignsOffAudit { get; set; }
    public bool? RepresentativeIsContact { get; set; }
    public bool? SignOffIsContact { get; set; }
    public string? SignOffDeclaration { get; set; }
    public string? RefusalDeclaration { get; set; }
    public string? Objective { get; set; }
    public int? ExpectedDuration { get; set; }
    public decimal? Passmark { get; set; }
    public bool? IsPassMarkPercent { get; set; }
    public string? Author { get; set; }  
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public int? CoverLetterID { get; set; }
    public DateTime? DateApproved { get; set; }
    public bool? IsAllowAutoApprove { get; set; }
    public bool? IsAllowApproveNoSampling { get; set; }
    public bool AutoNumber { get; set; }
    public bool AllowApproveQuestionChange { get; set; }
    public bool? UseSectionWeights { get; set; }
    public bool? UseImage { get; set; }
    public bool? AutoComplete { get; set; }
    public int? ReportProfileID { get; set; }
    public DateTime? LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }   
    public bool Active { get; set; }
    public Guid? ReplID { get; set; }
    public ICollection<Section> Sections { get; init; } = new List<Section>();
}
