namespace AuditNow.Core.Models.ViewModels.BusinessTypes;

/// <summary>
/// Command model for updating an existing business type
/// </summary>
public record UpdateBusinessTypeRequest
{
    public int BusinessTypeID { get; init; }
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
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy are set by the system
}
