using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Incident
{
    [Key]
    public long IncidentID { get; set; }
    public DateTime? IncidentDate { get; set; }
    [MaxLength(25)]
    public string? ReferenceNo { get; set; }
    public int? QuestionCategoryID { get; set; }
    public int? IncidentSourceID { get; set; }
    public int? IncidentTypeID { get; set; }
    public int? OriginalAssignedUser { get; set; }
    public int? OriginalAssignedContact { get; set; }
    public int? CurrentAssignedUser { get; set; }
    public int? CurrentAssignedContact { get; set; }
    public int? ResponsibleUser { get; set; }
    public int? AccountID { get; set; }
    public int? SiteID { get; set; }
    public int? DepartmentID { get; set; }
    public int? Location { get; set; }
    public int? IncidentTitleID { get; set; }
    [Required]
    [MaxLength(100)]
    public string? Title { get; set; } 
    [Required]
    [MaxLength(8000)]
    public string? Description { get; set; } 
    [MaxLength(8000)]
    public string? Comments { get; set; }
    [MaxLength(8000)]
    public string? ActionsRequired { get; set; }
    public int? AffectedPartyID { get; set; }
    public int? ProductGroupID { get; set; }
    public int? ProductID { get; set; }
    public int? ComponentID { get; set; }
    [MaxLength(200)]
    public string? ProductReference { get; set; }
    public int? RiskPriorityID { get; set; }
    public int? OriginalPriorityID { get; set; }
    public int? PriorityID { get; set; }
    public int? RiskID { get; set; }
    [Required]
    public int ImpactLevel { get; set; }
    public DateTime? EsculationDate { get; set; }
    [Required]
    [MaxLength(250)]
    public string? Justification { get; set; } 
    public DateTime? LastActionTaken { get; set; }
    [Required]
    public int StatusID { get; set; }
    [Required]
    public bool IsConsumerIssue { get; set; }
    public int? ConsumerID { get; set; }
    public DateTime? DelayedDate { get; set; }
    public int? SiteAuditID { get; set; }
    public int? QuestionID { get; set; }
    public int? OptionID { get; set; }
    public int? ResultID { get; set; }
    public int? SampleGroupSiteID { get; set; }
    public int? SampleID { get; set; }
    public int? SampleOptionID { get; set; }
    public int? SampleResultID { get; set; }
    public int? NonConformanceTypeID { get; set; }
    public int? NonConCount { get; set; }
    public DateTime? LastOccuranceDate { get; set; }
    public int? LoggedByUser { get; set; }
    public int? LoggedByContact { get; set; }
    public int? CreatedByUser { get; set; }
    public int? CreatedByContact { get; set; }
    public DateTime? LoggedDate { get; set; }
    public DateTime? IncidentPendingDate { get; set; }
    public DateTime? IncidentCloseDate { get; set; }
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 