namespace AuditNow.Core.Models.ViewModels.BusinessTypes;

/// <summary>
/// Read model for displaying business type data
/// </summary>
public class BusinessTypeResponse
{
    public int BusinessTypeID { get; set; }
    public int? ParentBusinessTypeID { get; set; }
    public string ParentBusinessTypeName { get; set; } = string.Empty;
    public string BusinessTypeName { get; set; } = string.Empty;
    public bool LogIncidents { get; set; }
    public bool LogIncidentsClosed { get; set; }
    public bool? LogIncidentsByDepartment { get; set; }
    public bool AutoApprove { get; set; }
    public bool AutoMailAuditor { get; set; }
    public bool AutoMailAccountMain { get; set; }
    public bool AutoMailSiteMain { get; set; }
    public bool AutoMailSiteList { get; set; }
    public bool SiteScheduledNotification { get; set; }
    public bool AuditIncompleteNotification { get; set; }
    public DateTime? LastUpdated { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
    public bool Active { get; set; }
}
