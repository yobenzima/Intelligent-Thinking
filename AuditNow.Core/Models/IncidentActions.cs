using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class IncidentActions
{
    [Key]
    public long IncidentActionsID { get; set; }
    [Required]
    public long IncidentID { get; set; }
    public DateTime? ActionDate { get; set; }
    [Required]
    public int ActionsID { get; set; }
    public int? StatusID { get; set; }
    [Required]
    public bool IsPublic { get; set; }
    public int? RootCauseID { get; set; }
    public int? DelayReasonID { get; set; }
    [MaxLength(100)]
    public string? Title { get; set; }
    [Required]
    public long PeriodValue { get; set; }
    [MaxLength(8000)]
    public string? Description { get; set; }
    public decimal? EstimatedCost { get; set; }
    public decimal? ActualCost { get; set; }
    public int? FeedbackUser { get; set; }
    public int? FeedbackContact { get; set; }
    public int? FeedbackConsumer { get; set; }
    public int? PreviousAssignedUser { get; set; }
    public int? PreviousAssignedContact { get; set; }
    public int? CurrentAssignedUser { get; set; }
    public int? CurrentAssignedContact { get; set; }
    public int? PreviousDepartmentID { get; set; }
    public int? CurrentDepartmentID { get; set; }
    public int? PreviousQuestionCategoryID { get; set; }
    public int? CurrentQuestionCategoryID { get; set; }
    public int? PreviousPriorityID { get; set; }
    public int? CurrentPriorityID { get; set; }
    public DateTime? DelayEscalationDate { get; set; }
    public int? CreatedByUser { get; set; }
    public int? CreatedByContact { get; set; }
    public int? UpdatedByID { get; set; }
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    public DateTime? LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 