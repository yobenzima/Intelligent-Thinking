using AuditNow.Core.Common;

using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace AuditNow.Core.Models.ViewModels;

public sealed class DashboardIndexViewModel
{
    public IReadOnlyList<AuditSiteAuditViewModel> Results { get; init; } = Array.Empty<AuditSiteAuditViewModel>();
    private readonly DashboardFilterDefaultsOptions mDashboardFilterDefaults;
    private DateTime? mAuditStartDate;
    private DateTime? mAuditEndDate;
    private int mNumberOfAuditDays;

    public DashboardIndexViewModel(IOptions<DashboardFilterDefaultsOptions> dashboardFilterDefaults)
    {
        mDashboardFilterDefaults = dashboardFilterDefaults.Value;
    }

    public bool? IsComplete { get; init; }
    public bool? AuditActiveStatus { get; init; } // Active/Inactive status of the audit, if applicable. True for active audits, false for inactive audits, null for all audits.
    public int NumberOfAuditDays
    {
        get
        {
            mNumberOfAuditDays = mDashboardFilterDefaults.NumberOfAuditDays;
            return mNumberOfAuditDays;
        }
        init
        {
            mNumberOfAuditDays = value;
        }
    }

    public int MaxRecords { get; init; }
    public DateTime? AuditStartDate
    {
        get => mAuditStartDate ?? CalculateAuditStartDate();
        init => mAuditStartDate = value;
    }

    private DateTime CalculateAuditStartDate()
    {
        var tCalculatedStartDate = DateTime.Now.AddDays(-NumberOfAuditDays);
        tCalculatedStartDate = new DateTime(tCalculatedStartDate.Year, tCalculatedStartDate.Month, 1); // Set to the beginning of that month
        return tCalculatedStartDate;
    }

    public DateTime? AuditEndDate
    {
        get => mAuditEndDate ?? CalculateAuditEndDate();
        init => mAuditEndDate = value;
    }

    private DateTime CalculateAuditEndDate()
    {
        int tToday = DateTime.Now.Day;
        int tCurrentMonth = DateTime.Now.Month;
        int tCurrentYear = DateTime.Now.Year;
        int tDaysInMonth = DateTime.DaysInMonth(tCurrentYear, tCurrentMonth);
        var tCalculatedEndDate = new DateTime(tCurrentYear, tCurrentMonth, tDaysInMonth); // Set to the end of the current month
        return tCalculatedEndDate;
    }

    public int? AccountID { get; init; }
    public int? SiteID { get; init; }
    public int? AuditGroupID { get; init; }
    public int? AuditID { get; init; }
    public int? AssignedUserID { get; init; }
    public DateTime? EffectiveFromDate { get; init; }
    public int TotalSiteAudits { get; init; }
    public int CompleteSiteAudits { get; init; }
    public int IncompleteSiteAudits { get; init; }
    public int ApprovedAudits { get; init; }
    public int UnapprovedAudits { get; init; }
    public decimal AvgAuditPercentage { get; init; }
    public decimal AvgAuditPassmark { get; init; }
    public decimal? AvgAuditScore { get; init; }
    public int ActiveAudits { get; init; }
    public int InactiveAudits { get; init; }

    public List<DashboardChartItem> CompleteStats { get; init; } = [];
    public List<DashboardChartItem> AuditsByApprover { get; init; } = [];
    public List<DashboardChartItem> AuditsByGroup { get; init; } = [];
    public List<DashboardChartItem> AuditsBySite { get; init; } = [];
    public List<DashboardChartItem> SiteAuditCompletionsByMonth { get; init; } = [];
    public List<DashboardChartItem> AuditsByCompletionStatus { get; init; } = [];
    public List<DashboardChartItem> AuditsByAccount { get; init; } = [];
    public List<DashboardChartItem> AuditsByActiveStats { get; init; } = [];
}

public sealed class DashboardChartItem
{
    [JsonProperty("label")]
    public string Label { get; set; } = string.Empty;

    [JsonProperty("count")]
    public int Count { get; set; }
}
