namespace AuditNow.Core.Models.ViewModels.IncidentActions;

/// <summary>
/// Read model for displaying incident action data
/// </summary>
public record IncidentActionsResponse
{
    public long IncidentActionsID { get; init; }
    public long IncidentID { get; init; }
    public DateTime? ActionDate { get; init; }
    public int ActionsID { get; init; }
    public int? StatusID { get; init; }
    public bool IsPublic { get; init; }
    public int? RootCauseID { get; init; }
    public int? DelayReasonID { get; init; }
    public string? Title { get; init; }
    public long PeriodValue { get; init; }
    public string? Description { get; init; }
    public decimal? EstimatedCost { get; init; }
    public decimal? ActualCost { get; init; }
    public int? FeedbackUser { get; init; }
    public int? FeedbackContact { get; init; }
    public int? FeedbackConsumer { get; init; }
    public int? PreviousAssignedUser { get; init; }
    public int? PreviousAssignedContact { get; init; }
    public int? CurrentAssignedUser { get; init; }
    public int? CurrentAssignedContact { get; init; }
    public int? PreviousDepartmentID { get; init; }
    public int? CurrentDepartmentID { get; init; }
    public int? PreviousQuestionCategoryID { get; init; }
    public int? CurrentQuestionCategoryID { get; init; }
    public int? PreviousPriorityID { get; init; }
    public int? CurrentPriorityID { get; init; }
    public DateTime? DelayEscalationDate { get; init; }
    public int? CreatedByUser { get; init; }
    public int? CreatedByContact { get; init; }
    public int? UpdatedByID { get; init; }
    public string? UpdatedBy { get; init; }
    public DateTime? LastUpdated { get; init; }
    public bool Active { get; init; }
}
