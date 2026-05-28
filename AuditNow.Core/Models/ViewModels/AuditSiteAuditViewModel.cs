using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels;

public class AuditSiteAuditViewModel
{
    public int SiteAuditID { get; set; }
    public int AuditID { get; set; }
    public int AuditGroupID { get; set; }
    public string? AuditGroupName { get; set; }
    public string? AuditTitle { get; set; }
    public int TotalAuditScore { get; set; }
    public decimal Passmark { get; set; }
    public int AccountID { get; set; }
    public string? AccountName { get; set; }
    public int SiteID { get; set; }
    public int AssignedUserID { get; set; }
    public string? SiteName { get; set; }
    public string? AuditScore { get; set; }
    public decimal AuditPercentage { get; set; }
    public decimal AuditPassmark { get; set; }
    public int? ApprovedID { get; set; }
    public string? ApprovedUserName { get; set; }
    public int? ReportProfileID { get; set; }
    public string? AuditAuthor { get; set; }
    public string? AuditComments { get; set; }
    public DateTime? AuditStartDate { get; set; }
    public DateTime? AuditEndDate { get; set; }
    public bool IsComplete { get; set; }
    public DateTime? DateCompleted { get; set; }
    public bool Active { get; set; }
}
