namespace AuditNow.Core.Models.ViewModels.SiteAudits;

/// <summary>
/// Root payload for hierarchy view after selecting an Audit.
/// </summary>
public record SiteAuditHierarchyViewResponse
{
    public int AuditID { get; init; }
    public IReadOnlyList<SiteAuditHierarchyNodeResponse> Nodes { get; init; } = [];
    public string? DebugWarning { get; init; }
}
