using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.IncidentActions;

/// <summary>
/// Editor wrapper for incident action management with mode-aware functionality
/// </summary>
public class IncidentActionsEditorViewModel
{
    public EditorMode Mode { get; set; }
    public IncidentActionsResponse? ViewData { get; set; }
    public CreateIncidentActionsRequest? CreateData { get; set; }
    public UpdateIncidentActionsRequest? UpdateData { get; set; }

    // Convenience properties with null coalescing for form binding
    public long IncidentActionsID => UpdateData?.IncidentActionsID ?? ViewData?.IncidentActionsID ?? 0;
    public long IncidentID => UpdateData?.IncidentID ?? CreateData?.IncidentID ?? ViewData?.IncidentID ?? 0;
    public DateTime? ActionDate => UpdateData?.ActionDate ?? CreateData?.ActionDate ?? ViewData?.ActionDate;
    public int ActionsID => UpdateData?.ActionsID ?? CreateData?.ActionsID ?? ViewData?.ActionsID ?? 0;
    public int? StatusID => UpdateData?.StatusID ?? CreateData?.StatusID ?? ViewData?.StatusID;
    public bool IsPublic => UpdateData?.IsPublic ?? CreateData?.IsPublic ?? ViewData?.IsPublic ?? false;
    public int? RootCauseID => UpdateData?.RootCauseID ?? CreateData?.RootCauseID ?? ViewData?.RootCauseID;
    public int? DelayReasonID => UpdateData?.DelayReasonID ?? CreateData?.DelayReasonID ?? ViewData?.DelayReasonID;
    public string? Title => UpdateData?.Title ?? CreateData?.Title ?? ViewData?.Title;
    public long PeriodValue => UpdateData?.PeriodValue ?? CreateData?.PeriodValue ?? ViewData?.PeriodValue ?? 0;
    public string? Description => UpdateData?.Description ?? CreateData?.Description ?? ViewData?.Description;
    public decimal? EstimatedCost => UpdateData?.EstimatedCost ?? CreateData?.EstimatedCost ?? ViewData?.EstimatedCost;
    public decimal? ActualCost => UpdateData?.ActualCost ?? CreateData?.ActualCost ?? ViewData?.ActualCost;
    public int? FeedbackUser => UpdateData?.FeedbackUser ?? CreateData?.FeedbackUser ?? ViewData?.FeedbackUser;
    public int? FeedbackContact => UpdateData?.FeedbackContact ?? CreateData?.FeedbackContact ?? ViewData?.FeedbackContact;
    public int? FeedbackConsumer => UpdateData?.FeedbackConsumer ?? CreateData?.FeedbackConsumer ?? ViewData?.FeedbackConsumer;
    public int? PreviousAssignedUser => UpdateData?.PreviousAssignedUser ?? CreateData?.PreviousAssignedUser ?? ViewData?.PreviousAssignedUser;
    public int? PreviousAssignedContact => UpdateData?.PreviousAssignedContact ?? CreateData?.PreviousAssignedContact ?? ViewData?.PreviousAssignedContact;
    public int? CurrentAssignedUser => UpdateData?.CurrentAssignedUser ?? CreateData?.CurrentAssignedUser ?? ViewData?.CurrentAssignedUser;
    public int? CurrentAssignedContact => UpdateData?.CurrentAssignedContact ?? CreateData?.CurrentAssignedContact ?? ViewData?.CurrentAssignedContact;
    public int? PreviousDepartmentID => UpdateData?.PreviousDepartmentID ?? CreateData?.PreviousDepartmentID ?? ViewData?.PreviousDepartmentID;
    public int? CurrentDepartmentID => UpdateData?.CurrentDepartmentID ?? CreateData?.CurrentDepartmentID ?? ViewData?.CurrentDepartmentID;
    public int? PreviousQuestionCategoryID => UpdateData?.PreviousQuestionCategoryID ?? CreateData?.PreviousQuestionCategoryID ?? ViewData?.PreviousQuestionCategoryID;
    public int? CurrentQuestionCategoryID => UpdateData?.CurrentQuestionCategoryID ?? CreateData?.CurrentQuestionCategoryID ?? ViewData?.CurrentQuestionCategoryID;
    public int? PreviousPriorityID => UpdateData?.PreviousPriorityID ?? CreateData?.PreviousPriorityID ?? ViewData?.PreviousPriorityID;
    public int? CurrentPriorityID => UpdateData?.CurrentPriorityID ?? CreateData?.CurrentPriorityID ?? ViewData?.CurrentPriorityID;
    public DateTime? DelayEscalationDate => UpdateData?.DelayEscalationDate ?? CreateData?.DelayEscalationDate ?? ViewData?.DelayEscalationDate;
    public int? CreatedByUser => UpdateData?.CreatedByUser ?? CreateData?.CreatedByUser ?? ViewData?.CreatedByUser;
    public int? CreatedByContact => UpdateData?.CreatedByContact ?? CreateData?.CreatedByContact ?? ViewData?.CreatedByContact;
    public int? UpdatedByID => UpdateData?.UpdatedByID ?? CreateData?.UpdatedByID ?? ViewData?.UpdatedByID;
    public string? UpdatedBy => ViewData?.UpdatedBy;
    public DateTime? LastUpdated => ViewData?.LastUpdated;
    public bool Active => UpdateData?.Active ?? ViewData?.Active ?? true;

    // Mode helpers
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    // Factory methods
    public static IncidentActionsEditorViewModel ForView(IncidentActionsResponse data)
    {
        return new IncidentActionsEditorViewModel
        {
            Mode = EditorMode.View,
            ViewData = data
        };
    }

    public static IncidentActionsEditorViewModel ForEdit(IncidentActionsResponse data)
    {
        return new IncidentActionsEditorViewModel
        {
            Mode = EditorMode.Edit,
            ViewData = data,
            UpdateData = new UpdateIncidentActionsRequest
            {
                IncidentActionsID = data.IncidentActionsID,
                IncidentID = data.IncidentID,
                ActionDate = data.ActionDate,
                ActionsID = data.ActionsID,
                StatusID = data.StatusID,
                IsPublic = data.IsPublic,
                RootCauseID = data.RootCauseID,
                DelayReasonID = data.DelayReasonID,
                Title = data.Title,
                PeriodValue = data.PeriodValue,
                Description = data.Description,
                EstimatedCost = data.EstimatedCost,
                ActualCost = data.ActualCost,
                FeedbackUser = data.FeedbackUser,
                FeedbackContact = data.FeedbackContact,
                FeedbackConsumer = data.FeedbackConsumer,
                PreviousAssignedUser = data.PreviousAssignedUser,
                PreviousAssignedContact = data.PreviousAssignedContact,
                CurrentAssignedUser = data.CurrentAssignedUser,
                CurrentAssignedContact = data.CurrentAssignedContact,
                PreviousDepartmentID = data.PreviousDepartmentID,
                CurrentDepartmentID = data.CurrentDepartmentID,
                PreviousQuestionCategoryID = data.PreviousQuestionCategoryID,
                CurrentQuestionCategoryID = data.CurrentQuestionCategoryID,
                PreviousPriorityID = data.PreviousPriorityID,
                CurrentPriorityID = data.CurrentPriorityID,
                DelayEscalationDate = data.DelayEscalationDate,
                CreatedByUser = data.CreatedByUser,
                CreatedByContact = data.CreatedByContact,
                UpdatedByID = data.UpdatedByID,
                Active = data.Active
            }
        };
    }

    public static IncidentActionsEditorViewModel ForCreate()
    {
        return new IncidentActionsEditorViewModel
        {
            Mode = EditorMode.Create,
            CreateData = new CreateIncidentActionsRequest()
        };
    }
}
