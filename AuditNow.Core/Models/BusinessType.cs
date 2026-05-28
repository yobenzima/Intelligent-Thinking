using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class BusinessType
{
    [Key]
    public int BusinessTypeID { get; set; }
    public int? ParentBusinessTypeID { get; set; }
    [Column("BusinessType")]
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
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; } 
    public bool Active { get; set; }
}
 