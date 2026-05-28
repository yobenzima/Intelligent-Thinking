using AuditNow.Core.Models.ViewModels.Clauses;
using AuditNow.Core.Models.ViewModels.Paragraphs;
using AuditNow.Core.Models.ViewModels.Questions;
using AuditNow.Core.Models.ViewModels.Sections;
using AuditNow.Core.Models.ViewModels.SiteAudits;
using AuditNow.Core.Models.ViewModels.SubSections;
using AuditNow.CrossCutting.Contracts;

namespace AuditNow.Services.API.Mapper;

public static class AuditTreeMapper
{
    public static AuditTreeNode ToNode(SiteAuditResponse x) => new()
    {
        Id = $"siteaudit-{x.SiteAuditID}",
        ParentId = null,
        Name = $"SiteAudit {x.SiteAuditID}",
        Type = "SiteAudit",
        HasChildren = true
    };

    public static AuditTreeNode ToNode(SectionResponse x, int siteAuditId) => new()
    {
        Id = $"section-{x.SectionID}",
        ParentId = $"siteaudit-{siteAuditId}",
        Name = x.SectionTitle ?? "",
        Type = "Section",
        HasChildren = true
    };

    public static AuditTreeNode ToNode(SubSectionResponse x) => new()
    {
        Id = $"subsection-{x.SubSectionID}",
        ParentId = $"section-{x.SectionID}",
        Name = x.SubSectionTitle ?? "",
        Type = "SubSection",
        HasChildren = true
    };

    public static AuditTreeNode ToNode(ParagraphResponse x) => new()
    {
        Id = $"paragraph-{x.ParagraphID}",
        ParentId = $"subsection-{x.SubSectionID}",
        Name = x.ParagraphTitle ?? "",
        Type = "Paragraph",
        HasChildren = true
    };

    public static AuditTreeNode ToNode(ClauseResponse x) => new()
    {
        Id = $"clause-{x.ClauseID}",
        ParentId = $"paragraph-{x.ParagraphID}",
        Name = x.ClauseTitle ?? "",
        Type = "Clause",
        HasChildren = true
    };

    public static AuditTreeNode ToNode(QuestionResponse x) => new()
    {
        Id = $"question-{x.QuestionID}",
        ParentId = $"clause-{x.ClauseID}",
        Name = x.QuestionName ?? "",
        Type = "Question",
        HasChildren = false
    };
}
