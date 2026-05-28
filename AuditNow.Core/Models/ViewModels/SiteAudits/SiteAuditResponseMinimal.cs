using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.SiteAudits;

public class SiteAuditResponseMinimal
{
    public int SiteAuditID { get; set; }
    public int AuditID { get; set; }
    public int SiteID { get; set; }
    public string? SiteName { get; set; }
    public string? AuditScore { get; set; }
    public decimal? AuditPercentage { get; set; }
}
