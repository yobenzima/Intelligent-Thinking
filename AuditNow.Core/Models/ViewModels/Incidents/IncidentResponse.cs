namespace AuditNow.Core.Models.ViewModels.Incidents;

/// <summary>
/// Read model for displaying incident data
/// </summary>
public record IncidentResponse
{
    public long IncidentID { get; init; }
    public DateTime? IncidentDate { get; init; }
    public string? ReferenceNo { get; init; }
    public int? QuestionCategoryID { get; init; }
    public int? IncidentSourceID { get; init; }
    public int? IncidentTypeID { get; init; }
    public int? OriginalAssignedUser { get; init; }
    public int? OriginalAssignedContact { get; init; }
    public int? CurrentAssignedUser { get; init; }
    public int? CurrentAssignedContact { get; init; }
    public int? ResponsibleUser { get; init; }
    public int? AccountID { get; init; }
    public int? SiteID { get; init; }
    public int? DepartmentID { get; init; }
    public int? Location { get; init; }
    public int? IncidentTitleID { get; init; }
    public string? Title { get; init; }
    public string? Description { get; init; }
    public string? Comments { get; init; }
    public string? ActionsRequired { get; init; }
    public int? AffectedPartyID { get; init; }
    public int? ProductGroupID { get; init; }
    public int? ProductID { get; init; }
    public int? ComponentID { get; init; }
    public string? ProductReference { get; init; }
    public int? RiskPriorityID { get; init; }
    public int? OriginalPriorityID { get; init; }
    public int? PriorityID { get; init; }
    public int? RiskID { get; init; }
    public int ImpactLevel { get; init; }
    public DateTime? EsculationDate { get; init; }
    public string? Justification { get; init; }
    public DateTime? LastActionTaken { get; init; }
    public int StatusID { get; init; }
    public bool IsConsumerIssue { get; init; }
    public int? ConsumerID { get; init; }
    public DateTime? DelayedDate { get; init; }
    public int? SiteAuditID { get; init; }
    public int? QuestionID { get; init; }
    public int? OptionID { get; init; }
    public int? ResultID { get; init; }
    public int? SampleGroupSiteID { get; init; }
    public int? SampleID { get; init; }
    public int? SampleOptionID { get; init; }
    public int? SampleResultID { get; init; }
    public int? NonConformanceTypeID { get; init; }
    public int? NonConCount { get; init; }
    public DateTime? LastOccuranceDate { get; init; }
    public int? LoggedByUser { get; init; }
    public int? LoggedByContact { get; init; }
    public int? CreatedByUser { get; init; }
    public int? CreatedByContact { get; init; }
    public DateTime? LoggedDate { get; init; }
    public DateTime? IncidentPendingDate { get; init; }
    public DateTime? IncidentCloseDate { get; init; }
    public string? UpdatedBy { get; init; }
    public DateTime LastUpdated { get; init; }
    public bool Active { get; init; }
}
