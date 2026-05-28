namespace AuditNow.Core.Models.ViewModels.SiteAudits;

public class UpsertSiteAuditHierarchyNodeRequest
{
    public string NodeType { get; set; } = string.Empty;
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public int? SiteAuditId { get; set; }
    public int? AuditId { get; set; }
    public string? Number { get; set; }
    public string? Title { get; set; }
    public int? Score { get; set; }
    public int? DisplayOrder { get; set; }
    public int? BatchCreateCount { get; set; }
    public SectionHierarchyFields? Section { get; set; }
    public SubSectionHierarchyFields? SubSection { get; set; }
    public ParagraphHierarchyFields? Paragraph { get; set; }
    public ClauseHierarchyFields? Clause { get; set; }
    public QuestionHierarchyFields? Question { get; set; }
}

public class SectionHierarchyFields
{
    public string? Font { get; set; }
    public int? FontSize { get; set; }
    public bool? FontBold { get; set; }
    public bool? FontItalic { get; set; }
    public bool? FontUnderline { get; set; }
    public decimal? FontColour { get; set; }
    public string? TextAlignment { get; set; }
    public int? TotalNoQuestions { get; set; }
    public int? ExpectedDuration { get; set; }
    public decimal? Passmark { get; set; }
    public bool? IsPassMarkPercent { get; set; }
    public bool? IsPassCritical { get; set; }
    public bool? IsOptional { get; set; }
    public bool? IsExcludeFromScoring { get; set; }
    public bool? OptionalCommentsMandatory { get; set; }
    public decimal? SectionWeight { get; set; }
    public string? Author { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public int? AuditImageID { get; set; }
    public string? Plotting { get; set; }
    public DateTime? DateApproved { get; set; }
    public bool? Active { get; set; }
}

public class SubSectionHierarchyFields
{
    public string? Font { get; set; }
    public int? FontSize { get; set; }
    public bool? FontBold { get; set; }
    public bool? FontItalic { get; set; }
    public bool? FontUnderline { get; set; }
    public bool? FontColour { get; set; }
    public string? TextAlignment { get; set; }
    public int? TotalNoQuestions { get; set; }
    public int? ExpectedDuration { get; set; }
    public decimal? Passmark { get; set; }
    public bool? IsPassMarkPercent { get; set; }
    public bool? IsPassCritical { get; set; }
    public bool? IsOptional { get; set; }
    public bool? IsExcludeFromScoring { get; set; }
    public bool? OptionalCommentsMandatory { get; set; }
    public int? AuditImageID { get; set; }
    public string? Plotting { get; set; }
    public string? Author { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public bool? Active { get; set; }
}

public class ParagraphHierarchyFields
{
    public string? ParagraphName { get; set; }
    public string? TitleFont { get; set; }
    public int? TitleFontSize { get; set; }
    public bool? TitleFontBold { get; set; }
    public bool? TitleFontItalic { get; set; }
    public bool? TitleFontUnderlined { get; set; }
    public string? Author { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public bool? Active { get; set; }
}

public class ClauseHierarchyFields
{
    public string? ClauseName { get; set; }
    public string? ClauseReferenceNo { get; set; }
    public int? ResponsiblePersonID { get; set; }
    public string? Author { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public bool? Active { get; set; }
    public bool? UseMultipleResponsiblePerson { get; set; }
}

public class QuestionHierarchyFields
{
    public int? ParentQuestionID { get; set; }
    public int? LinkedQuestionID { get; set; }
    public int? ParentQuestionOptionID { get; set; }
    public int? SubClauseID { get; set; }
    public string? QuestionStandard { get; set; }
    public int? OriginalQuestionID { get; set; }
    public int? QuestionTypeID { get; set; }
    public int? QuestionCategoryID { get; set; }
    public int? UnitTypeID { get; set; }
    public bool? ShowSelectedReccommendations { get; set; }
    public bool? IsMultiResult { get; set; }
    public bool? IsMultiComment { get; set; }
    public bool? AlowComments { get; set; }
    public bool? IsOptional { get; set; }
    public bool? OptionalCommentsMandatory { get; set; }
    public bool? TakePhotoGraph { get; set; }
    public bool? RecordNotes { get; set; }
    public bool? AllowActions { get; set; }
    public bool? IsAutomated { get; set; }
    public bool? IsConsequential { get; set; }
    public string? AuditNotes { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public int? RiskPriorityTypeID { get; set; }
    public int? RiskID { get; set; }
    public int? Priority { get; set; }
    public int? ImpactLevel { get; set; }
    public bool? UserInputGPS { get; set; }
    public bool? Active { get; set; }
    public bool? AlwaysPromptLocations { get; set; }
    public bool? SetGps { get; set; }
}
