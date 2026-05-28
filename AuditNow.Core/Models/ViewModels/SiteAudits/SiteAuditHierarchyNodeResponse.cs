namespace AuditNow.Core.Models.ViewModels.SiteAudits;

/// <summary>
/// Generic node contract for lazy-loading SiteAudit hierarchy levels.
/// </summary>
public record SiteAuditHierarchyNodeResponse
{
    public string? SelectionDirective { get; init; }
    public string? SelectionTargetNodeType { get; init; }
    public int? SelectionTargetNodeId { get; init; }
    public string? NumberingRuleApplied { get; init; }
    public bool? AllowManualNumberOverride { get; init; }
    public int? BatchCreatedCount { get; init; }

    public string NodeType { get; init; } = string.Empty;
    public int Id { get; init; }
    public int? ParentId { get; init; }
    public string? Number { get; init; }
    public string? Title { get; init; }
    public int? Score { get; init; }
    public int? DisplayOrder { get; init; }
    public bool HasChildren { get; init; }
    public int? SectionID { get; init; }
    public int? SubSectionID { get; init; }
    public int? ClauseID { get; init; }

    // Section-specific fields used by the dynamic hierarchy editor when NodeType == Section.
    public string? SectionFont { get; init; }
    public int? SectionFontSize { get; init; }
    public bool? SectionFontBold { get; init; }
    public bool? SectionFontItalic { get; init; }
    public bool? SectionFontUnderline { get; init; }
    public decimal? SectionFontColour { get; init; }
    public string? SectionTextAlignment { get; init; }
    public int? SectionTotalNoQuestions { get; init; }
    public int? SectionExpectedDuration { get; init; }
    public decimal? SectionPassmark { get; init; }
    public bool? SectionIsPassMarkPercent { get; init; }
    public bool? SectionIsPassCritical { get; init; }
    public bool? SectionIsOptional { get; init; }
    public bool? SectionIsExcludeFromScoring { get; init; }
    public bool? SectionOptionalCommentsMandatory { get; init; }
    public decimal? SectionWeight { get; init; }
    public string? SectionAuthor { get; init; }
    public bool? SectionApproved { get; init; }
    public int? SectionApprovedID { get; init; }
    public int? SectionAuditImageID { get; init; }
    public string? SectionPlotting { get; init; }
    public DateTime? SectionDateApproved { get; init; }
    public bool? SectionActive { get; init; }

    // SubSection-specific fields used by the dynamic hierarchy editor when NodeType == SubSection.
    public string? SubSectionFont { get; init; }
    public int? SubSectionFontSize { get; init; }
    public bool? SubSectionFontBold { get; init; }
    public bool? SubSectionFontItalic { get; init; }
    public bool? SubSectionFontUnderline { get; init; }
    public bool? SubSectionFontColour { get; init; }
    public string? SubSectionTextAlignment { get; init; }
    public int? SubSectionTotalNoQuestions { get; init; }
    public int? SubSectionExpectedDuration { get; init; }
    public decimal? SubSectionPassmark { get; init; }
    public bool? SubSectionIsPassMarkPercent { get; init; }
    public bool? SubSectionIsPassCritical { get; init; }
    public bool? SubSectionIsOptional { get; init; }
    public bool? SubSectionIsExcludeFromScoring { get; init; }
    public bool? SubSectionOptionalCommentsMandatory { get; init; }
    public int? SubSectionAuditImageID { get; init; }
    public string? SubSectionPlotting { get; init; }
    public string? SubSectionAuthor { get; init; }
    public bool? SubSectionApproved { get; init; }
    public int? SubSectionApprovedID { get; init; }
    public DateTime? SubSectionDateApproved { get; init; }
    public bool? SubSectionActive { get; init; }

    // Paragraph-specific fields used by the dynamic hierarchy editor when NodeType == Paragraph.
    public string? ParagraphName { get; init; }
    public string? ParagraphTitleFont { get; init; }
    public int? ParagraphTitleFontSize { get; init; }
    public bool? ParagraphTitleFontBold { get; init; }
    public bool? ParagraphTitleFontItalic { get; init; }
    public bool? ParagraphTitleFontUnderlined { get; init; }
    public string? ParagraphAuthor { get; init; }
    public bool? ParagraphApproved { get; init; }
    public int? ParagraphApprovedID { get; init; }
    public DateTime? ParagraphDateApproved { get; init; }
    public bool? ParagraphActive { get; init; }

    // Clause-specific fields used by the dynamic hierarchy editor when NodeType == Clause.
    public string? ClauseName { get; init; }
    public string? ClauseReferenceNo { get; init; }
    public int? ClauseResponsiblePersonID { get; init; }
    public string? ClauseAuthor { get; init; }
    public bool? ClauseApproved { get; init; }
    public int? ClauseApprovedID { get; init; }
    public DateTime? ClauseDateApproved { get; init; }
    public bool? ClauseActive { get; init; }
    public bool? ClauseUseMultipleResponsiblePerson { get; init; }

    // Question-specific fields used by the dynamic hierarchy editor when NodeType == Question.
    public int? QuestionParentQuestionID { get; init; }
    public int? QuestionLinkedQuestionID { get; init; }
    public int? QuestionParentQuestionOptionID { get; init; }
    public int? QuestionSubClauseID { get; init; }
    public string? QuestionStandard { get; init; }
    public int? QuestionOriginalQuestionID { get; init; }
    public int? QuestionTypeID { get; init; }
    public int? QuestionCategoryID { get; init; }
    public int? QuestionUnitTypeID { get; init; }
    public bool? QuestionShowSelectedReccommendations { get; init; }
    public bool? QuestionIsMultiResult { get; init; }
    public bool? QuestionIsMultiComment { get; init; }
    public bool? QuestionAlowComments { get; init; }
    public bool? QuestionIsOptional { get; init; }
    public bool? QuestionOptionalCommentsMandatory { get; init; }
    public bool? QuestionTakePhotoGraph { get; init; }
    public bool? QuestionRecordNotes { get; init; }
    public bool? QuestionAllowActions { get; init; }
    public bool? QuestionIsAutomated { get; init; }
    public bool? QuestionIsConsequential { get; init; }
    public string? QuestionAuditNotes { get; init; }
    public bool? QuestionApproved { get; init; }
    public int? QuestionApprovedID { get; init; }
    public DateTime? QuestionDateApproved { get; init; }
    public int? QuestionRiskPriorityTypeID { get; init; }
    public int? QuestionRiskID { get; init; }
    public int? QuestionPriority { get; init; }
    public int? QuestionImpactLevel { get; init; }
    public bool? QuestionUserInputGPS { get; init; }
    public bool? QuestionActive { get; init; }
    public bool? QuestionAlwaysPromptLocations { get; init; }
    public bool? QuestionSetGps { get; init; }
}
