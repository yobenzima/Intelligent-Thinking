using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Q314_INT_Banks : BaseEntity
{
    [MaxLength(255)]
    public string? Airport { get; set; }
    [MaxLength(255)]
    public string? Terminal { get; set; }
    [MaxLength(255)]
    public string? LandsideOrAirside { get; set; }
    [MaxLength(255)]
    public string? SiteName { get; set; }
    [MaxLength(255)]
    public string? SurveyTitle { get; set; }
    [MaxLength(255)]
    public string? ReferenceNo { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    [MaxLength(255)]
    public string? AcknowledgementByStaff { get; set; }
    [MaxLength(255)]
    public string? TheFriendlinessCourtesyOfStaff { get; set; }
    [MaxLength(255)]
    public string? TheEfficiencyOfStaff { get; set; }
    [MaxLength(255)]
    public string? TheSpeedOfService { get; set; }
    [MaxLength(255)]
    public string? AdequateNumberOfStaff { get; set; }
    [MaxLength(255)]
    public string? PresentabilityOfStaff { get; set; }
    [MaxLength(255)]
    public string? TidyCleanlinessOfTheOutlet { get; set; }
    [MaxLength(255)]
    public string? EaseOfLocatingTheItems { get; set; }
    [MaxLength(255)]
    public string? RangeVarietyOfProducts { get; set; }
    [MaxLength(255)]
    public string? ValueForMoneyCompetitiveness { get; set; }
    [MaxLength(255)]
    public string? AdequateStockLevels { get; set; }
    [MaxLength(255)]
    public string? PresentationDisplayOfProducts { get; set; }
    [MaxLength(255)]
    public string? OverallSatisfactionWithTheOutlet { get; set; }
    [MaxLength(255)]
    public string? ReasonForTravel { get; set; }
    [MaxLength(255)]
    public string? TypeOfFlight { get; set; }
    [MaxLength(255)]
    public string? IntervieweesName { get; set; }

    [MaxLength(255)]
    public string? IntervieweesTelephoneCellphoneNumber { get; set; }

    [MaxLength(255)]
    public string? IntervieweesEmail { get; set; }

    [MaxLength(255)]
    public string? IntervieweesAddress { get; set; }

    [MaxLength(255)]
    public string? ResearchersName { get; set; }
    [MaxLength(255)]
    public string? ReferenceNumber { get; set; }
}
 