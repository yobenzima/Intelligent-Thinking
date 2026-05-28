namespace AuditNow.Core.Models.ViewModels.Audits;

/// <summary>
/// Read model for displaying audit data
/// </summary>
public record AuditResponse
{
    public int AuditID { get; init; }
    public int? AuditGroupID { get; init; }
    public string? AuditTitle { get; init; }
    public string? Font { get; init; }
    public int? FontSize { get; init; }
    public bool? FontBold { get; init; }
    public bool? FontItalic { get; init; }
    public bool? FontUnderline { get; init; }
    public decimal? FontColour { get; init; }
    public string? TextAlignment { get; init; }
    public int? TotalAuditScore { get; init; }
    public bool? AuditRepresentativeRequired { get; init; }
    public bool? AuditSignOffRequired { get; init; }
    public bool? UserSignsOffAudit { get; init; }
    public bool? RepresentativeIsContact { get; init; }
    public bool? SignOffIsContact { get; init; }
    public string? SignOffDeclaration { get; init; }
    public string? RefusalDeclaration { get; init; }
    public string? Objective { get; init; }
    public int? ExpectedDuration { get; init; }
    public decimal? Passmark { get; init; }
    public bool? IsPassMarkPercent { get; init; }
    public string? Author { get; init; }
    public bool? Approved { get; init; }
    public int? ApprovedID { get; init; }
    public int? CoverLetterID { get; init; }
    public DateTime? DateApproved { get; init; }
    public bool? IsAllowAutoApprove { get; init; }
    public bool? IsAllowApproveNoSampling { get; init; }
    public bool AutoNumber { get; init; }
    public bool AllowApproveQuestionChange { get; init; }
    public bool? UseSectionWeights { get; init; }
    public bool? UseImage { get; init; }
    public bool? AutoComplete { get; init; }
    public int? ReportProfileID { get; init; }
    public DateTime? LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; }
    public Guid? ReplID { get; init; }
}
