using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.Miscellaneous;

public class SiteAuditSelectFieldTypeViewModel
{
    public string? AuditRefNo { get; init; }
    public string? ApprovedDate { get; init; }
    public string? AuditEndDate { get; init; }
    public string? AuditStartDate { get; init; }
    public string? AuditTitle { get; init; }
    public string? DateComplete { get; init; }
    public string? DateDue { get; init; }
    public string? FinishDateRange { get; init; }
    public string? IncompleteAudits { get; init; }
    public string? LatestAuditScore { get; init; }
    public string? OriginalDateDue { get; init; }
    public string? PreviousAuditScore { get; init; }
    public string? SectionTitleAndScores { get; init; }
    public string? SpecialInstructions { get; init; }
    public string? StartDateRange { get; init; }
    public string? Incidents { get; init; }
}
