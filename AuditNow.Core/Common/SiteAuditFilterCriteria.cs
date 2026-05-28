using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Common;

public class SiteAuditFilterCriteria
{
    public int? AccountID { get; set; }
    public int? SiteID { get; set; }
    public int? AuditGroupID { get; set; }
    public int? AuditID { get; set; }
    public int? AssignedUserID { get; set; }
    public bool? IsComplete { get; set; }
    public DateTime? AuditStartDate { get; set; }
    public DateTime? AuditEndDate { get; set; }
    public bool? AuditActiveStatus { get; set; }
    public int? NumberOfAuditDays { get; set; } = null; // Provided as DashboardFilterDefaults.NumberOfAuditDays in configuration
    public int PagingLimit { get; set; } = 100; // Default paging limit for dashboard filters
    public int? MaxRecords { get; set; } = null;

    /// <summary>
    /// Gets the calculated AuditStartDate based on NumberOfAuditDays if AuditStartDate is not explicitly set
    /// </summary>
    public DateTime? GetAuditStartDate()
    {
        if(AuditStartDate.HasValue)
            return AuditStartDate.Value;

        if(NumberOfAuditDays.HasValue && NumberOfAuditDays.Value > 0)
        {
            AuditStartDate = DateTime.Now.AddDays(-NumberOfAuditDays.Value);
            return new DateTime(AuditStartDate.Value.Year, AuditStartDate.Value.Month, 1);
        }

        return null;
    }
}
