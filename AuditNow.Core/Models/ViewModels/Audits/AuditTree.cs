using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels.Audits;

public record AuditTreeDto
{
    public int AuditID { get; init; }
    public int? AuditGroupID { get; init; }
    public string? AuditTitle { get; init; }
    public string? Font { get; init; }
    public int FontSize { get; init; }
    public bool FontBold { get; init; }
    public bool FontItalic { get; init; }
    public bool FontUnderline { get; init; }
    public decimal FontColour { get; init; }
    public string? TextAlignment { get; init; }
    public int? TotalAuditScore { get; init; }
    public bool AuditRepresentativeRequired { get; init; }
    public bool AuditSignOffRequired { get; init; }
    public bool UserSignsOffAudit { get; init; }
    public bool RepresentativeIsContact { get; init; }
    public bool SignOffIsContact { get; init; }
    public string? SignOffDeclaration { get; init; }
    public string? RefusalDeclaration { get; init; }
    public string? Objective { get; init; }
    public int ExpectedDuration { get; init; }
    public decimal? Passmark { get; init; }
    public bool IsPassMarkPercent { get; init; }
    public bool Approved { get; init; }
    public string? Author { get; init; }
    public int? ApprovedID { get; init; }
    public int? CoverLetterID { get; init; }
    public DateTime? DateApproved { get; init; }
    public bool IsAllowAutoApprove { get; init; }
    public bool IsAllowApproveNoSampling { get; init; }
    public bool AutoNumber { get; init; }
    public bool AllowApproveQuestionChange { get; init; }
    public bool UseSectionWeights { get; init; }
    public bool UseImage { get; init; }
    public bool AutoComplete { get; init; }
    public int? ReportProfileID { get; init; }
    public DateTime LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; }
    public Guid ReplID { get; set; }
    public List<SectionTreeDto> Sections { get; init; } = new();
}
public record SectionTreeDto
{
    public int SectionID { get; init; }
    public int AuditID { get; init; }
    public string? SectionNumber { get; init; }
    public string? SectionTitle { get; init; }
    public string? Font { get; init; }
    public int FontSize { get; init; }
    public bool FontBold { get; init; }
    public bool FontItalic { get; init; }
    public bool FontUnderline { get; init; }
    public decimal FontColour { get; init; }
    public string? TextAlignment { get; init; }
    public int? TotalSectionScore { get; init; }
    public int? TotalNoQuestions { get; init; }
    public int? ExpectedDuration { get; init; }
    public int OrderWithinAudit { get; init; }
    public decimal? Passmark { get; init; }
    public bool IsPassMarkPercent { get; init; }
    public bool IsPassCritical { get; init; }
    public bool IsOptional { get; init; }
    public bool IsExcludeFromScoring { get; init; }
    public bool OptionalCommentsMandatory { get; init; }
    public decimal? SectionWeight { get; init; }
    public string? Author { get; init; }
    public bool? Approved { get; init; }
    public int? ApprovedID { get; init; }
    public int? AuditImageID { get; init; }
    public string? Plotting { get; init; }
    public DateTime? DateApproved { get; init; }
    public DateTime LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; }
    public Guid ReplID { get; set; }
    public List<SubSectionTreeDto> SubSections { get; init; } = new();
}
public record SubSectionTreeDto
{
    public int SubSectionID { get; init; }
    public int SectionID { get; init; }
    public string? SubSectionNumber { get; init; }
    public string? SubSectionTitle { get; init; }
    public string? Font { get; init; }
    public int FontSize { get; init; }
    public bool FontBold { get; init; }
    public bool FontItalic { get; init; }
    public bool FontUnderline { get; init; }
    public decimal FontColour { get; init; }
    public string? TextAlignment { get; init; }
    public int TotalSubSectionScore { get; init; }
    public int? TotalNoQuestions { get; init; }
    public int? ExpectedDuration { get; init; }
    public int? OrderWithinSection { get; init; }
    public decimal Passmark { get; init; }
    public bool? IsPassMarkPercent { get; init; }
    public bool IsPassCritical { get; init; }
    public bool IsOptional { get; init; }
    public bool IsExcludeFromScoring { get; init; }
    public bool OptionalCommentsMandatory { get; init; }
    public int? AuditImageID { get; init; }
    public string? Plotting { get; init; }
    public string? Author { get; init; }
    public bool? Approved { get; init; }
    public int? ApprovedID { get; init; }
    public DateTime? DateApproved { get; init; }
    public DateTime LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; }
    public Guid ReplID { get; set; }
    public List<ParagraphTreeDto> Paragraphs { get; init; } = new();
}
public record ParagraphTreeDto
{
    [Key]
    public int ParagraphID { get; set; }
    public int SubSectionID { get; set; }
    public string? ParagraphNumber { get; set; }
    public string? ParagraphTitle { get; set; }
    public string? ParagraphName { get; set; }
    public string? TitleFont { get; set; }
    public int TitleFontSize { get; set; }
    public bool TitleFontBold { get; set; }
    public bool TitleFontItalic { get; set; }
    public bool TitleFontUnderlined { get; set; }
    public int? TotalParagraphScore { get; set; }
    public int OrderWithinSubSection { get; set; }
    public string? Author { get; set; }
    public bool Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
    public Guid ReplID { get; set; }
    public List<ClauseTreeDto> Clauses { get; init; } = new();
}
public record QuestionTreeDto
{
    public int QuestionID { get; set; }
    public int? ParentQuestionID { get; set; }
    public int? LinkedQuestionID { get; set; }
    public int? ParentQuestionOptionID { get; set; }
    public int? SectionID { get; set; }
    public int? SubSectionID { get; set; }
    public int? ClauseID { get; set; }
    public int? SubClauseID { get; set; }
    public string? Question { get; set; }
    public string? QuestionNumber { get; set; }
    public string? QuestionStandard { get; set; }
    public int OriginalQuestionID { get; set; }
    public int QuestionOrder { get; set; }
    public int QuestionTotalScore { get; set; }
    public int QuestionTypeID { get; set; }
    public int QuestionCategoryID { get; set; }
    public int? UnitTypeID { get; set; }
    public bool ShowSelectedReccommendations { get; set; }
    public bool? IsMultiResult { get; set; }
    public bool? IsMultiComment { get; set; }
    public bool AlowComments { get; set; }
    public bool IsOptional { get; set; }
    public bool OptionalCommentsMandatory { get; set; }
    public bool TakePhotoGraph { get; set; }
    public bool RecordNotes { get; set; }
    public bool AllowActions { get; set; }
    public bool? IsAutomated { get; set; }
    public bool? IsConsequential { get; set; }
    public string? AuditNotes { get; set; }
    public bool Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public int? RiskPriorityTypeID { get; set; }
    public int? RiskID { get; set; }
    public int? Priority { get; set; }
    public int? ImpactLevel { get; set; }
    public bool? UserInputGPS { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
    public bool AlwaysPromptLocations { get; set; }
    public bool? SetGps { get; set; }
    public Guid ReplID { get; set; }

}
public record ClauseTreeDto
{
    public int ClauseID { get; init; }
    public int ParagraphID { get; init; }
    public string? ClauseNumber { get; init; }
    public string? ClauseTitle { get; init; }
    public string? Clause { get; init; }
    public string? ClauseReferenceNo { get; init; }
    public int ResponsiblePersonID { get; init; }
    public int OrderWithinParagraph { get; init; }
    public int TotalClauseScore { get; init; }
    public string? Author { get; init; }
    public bool? Approved { get; init; }
    public int? ApprovedID { get; init; }
    public DateTime? DateApproved { get; init; }
    public DateTime LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool? UseMultipleResponsiblePerson { get; init; }
    public bool Active { get; init; }
    public List<QuestionTreeDto> Questions { get; init; } = new();
}

public record AuditTreeItemDto
{
    public int Id { get; init; }
    public int? ParentId { get; init; }

    public string? Level { get; init; }   // Section | SubSection | Paragraph | Clause | Question
    public string? Number { get; init; }
    public string? Title { get; init; }

    public int? Score { get; init; }
    public bool Active { get; init; }
}

