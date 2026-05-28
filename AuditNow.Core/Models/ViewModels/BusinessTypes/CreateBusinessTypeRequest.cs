namespace AuditNow.Core.Models.ViewModels.BusinessTypes;

/// <summary>
/// Command model for creating a new business type
/// </summary>
public record CreateBusinessTypeRequest
{
    public int? ParentBusinessTypeID { get; init; }
    public string BusinessTypeName { get; init; } = string.Empty;
    public bool LogIncidents { get; init; }
    public bool LogIncidentsClosed { get; init; }
    public bool? LogIncidentsByDepartment { get; init; }
    public bool AutoApprove { get; init; }
    public bool AutoMailAuditor { get; init; }
    public bool AutoMailAccountMain { get; init; }
    public bool AutoMailSiteMain { get; init; }
    public bool AutoMailSiteList { get; init; }
    public bool SiteScheduledNotification { get; init; }
    public bool AuditIncompleteNotification { get; init; }
    // Active defaults to true (set in service/controller)
    // BusinessTypeID, LastUpdated, UpdatedBy are set by the system
}
