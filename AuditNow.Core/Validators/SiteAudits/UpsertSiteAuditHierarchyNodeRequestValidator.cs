using AuditNow.Core.Models.ViewModels.SiteAudits;

using FluentValidation;

namespace AuditNow.Core.Validators.SiteAudits;

public class UpsertSiteAuditHierarchyNodeRequestValidator : AbstractValidator<UpsertSiteAuditHierarchyNodeRequest>
{
    private static readonly HashSet<string> sValidNodeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "section",
        "subsection",
        "paragraph",
        "clause",
        "question"
    };

    public UpsertSiteAuditHierarchyNodeRequestValidator()
    {
        RuleFor(x => x.NodeType)
            .NotEmpty()
            .WithMessage("NodeType is required.")
            .Must(v => !string.IsNullOrWhiteSpace(v) && sValidNodeTypes.Contains(v.Trim()))
            .WithMessage("NodeType must be one of: section, subsection, paragraph, clause, question.");

        RuleFor(x => x.ParentId)
            .GreaterThan(0)
            .When(x => x.Id <= 0 && !IsSection(x.NodeType))
            .WithMessage("ParentId must be greater than 0 when creating child nodes.");

        RuleFor(x => x)
            .Must(x => x.Id > 0 || x.SiteAuditId.GetValueOrDefault() > 0 || x.AuditId.GetValueOrDefault() > 0)
            .When(x => IsSection(x.NodeType))
            .WithMessage("Section create requires SiteAuditId or AuditId.");

        RuleFor(x => x.BatchCreateCount)
            .InclusiveBetween(1, 100)
            .When(x => x.Id <= 0 && x.BatchCreateCount.HasValue)
            .WithMessage("BatchCreateCount must be between 1 and 100 when creating nodes.");
    }

    private static bool IsSection(string? nodeType)
    {
        return string.Equals(nodeType?.Trim(), "section", StringComparison.OrdinalIgnoreCase);
    }
}
