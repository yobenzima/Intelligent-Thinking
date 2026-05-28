namespace AuditNow.Core.Models.ViewModels.SiteAudits;

/// <summary>
/// Reusable contract for any SiteAudit hierarchy row: SiteAudit, Section, SubSection, Paragraph, Clause, or Question.
/// This is intentionally broader than the current implementation so the same shape can be reused at every level.
/// </summary>
public record SiteAuditHierarchyNodeRecord
{
    public string NodeType { get; init; } = string.Empty;

    public int Id { get; init; }
    public int? ParentId { get; init; }

    public int? SiteAuditID { get; init; }
    public int? AuditID { get; init; }
    public int? SectionID { get; init; }
    public int? SubSectionID { get; init; }
    public int? ParagraphID { get; init; }
    public int? ClauseID { get; init; }
    public int? QuestionID { get; init; }

    public string? Number { get; init; }
    public string? Title { get; init; }
    public int? Score { get; init; }
    public int? DisplayOrder { get; init; }
    public bool HasChildren { get; init; }
}