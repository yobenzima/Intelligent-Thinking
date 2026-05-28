using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.BusinessTypes;

public class BusinessTypeViewModel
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
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
}
