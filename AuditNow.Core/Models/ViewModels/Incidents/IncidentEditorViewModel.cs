using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Incidents;

/// <summary>
/// Editor wrapper for incident management with mode-aware functionality
/// </summary>
public class IncidentEditorViewModel
{
    public EditorMode Mode { get; set; }
    public IncidentResponse? ViewData { get; set; }
    public CreateIncidentRequest? CreateData { get; set; }
    public UpdateIncidentRequest? UpdateData { get; set; }

    // Convenience properties with null coalescing for form binding
    public long IncidentID => UpdateData?.IncidentID ?? ViewData?.IncidentID ?? 0;
    public DateTime? IncidentDate => UpdateData?.IncidentDate ?? CreateData?.IncidentDate ?? ViewData?.IncidentDate;
    public string? ReferenceNo => UpdateData?.ReferenceNo ?? CreateData?.ReferenceNo ?? ViewData?.ReferenceNo;
    public int? QuestionCategoryID => UpdateData?.QuestionCategoryID ?? CreateData?.QuestionCategoryID ?? ViewData?.QuestionCategoryID;
    public int? IncidentSourceID => UpdateData?.IncidentSourceID ?? CreateData?.IncidentSourceID ?? ViewData?.IncidentSourceID;
    public int? IncidentTypeID => UpdateData?.IncidentTypeID ?? CreateData?.IncidentTypeID ?? ViewData?.IncidentTypeID;
    public int? OriginalAssignedUser => UpdateData?.OriginalAssignedUser ?? CreateData?.OriginalAssignedUser ?? ViewData?.OriginalAssignedUser;
    public int? OriginalAssignedContact => UpdateData?.OriginalAssignedContact ?? CreateData?.OriginalAssignedContact ?? ViewData?.OriginalAssignedContact;
    public int? CurrentAssignedUser => UpdateData?.CurrentAssignedUser ?? CreateData?.CurrentAssignedUser ?? ViewData?.CurrentAssignedUser;
    public int? CurrentAssignedContact => UpdateData?.CurrentAssignedContact ?? CreateData?.CurrentAssignedContact ?? ViewData?.CurrentAssignedContact;
    public int? ResponsibleUser => UpdateData?.ResponsibleUser ?? CreateData?.ResponsibleUser ?? ViewData?.ResponsibleUser;
    public int? AccountID => UpdateData?.AccountID ?? CreateData?.AccountID ?? ViewData?.AccountID;
    public int? SiteID => UpdateData?.SiteID ?? CreateData?.SiteID ?? ViewData?.SiteID;
    public int? DepartmentID => UpdateData?.DepartmentID ?? CreateData?.DepartmentID ?? ViewData?.DepartmentID;
    public int? Location => UpdateData?.Location ?? CreateData?.Location ?? ViewData?.Location;
    public int? IncidentTitleID => UpdateData?.IncidentTitleID ?? CreateData?.IncidentTitleID ?? ViewData?.IncidentTitleID;
    public string? Title => UpdateData?.Title ?? CreateData?.Title ?? ViewData?.Title;
    public string? Description => UpdateData?.Description ?? CreateData?.Description ?? ViewData?.Description;
    public string? Comments => UpdateData?.Comments ?? CreateData?.Comments ?? ViewData?.Comments;
    public string? ActionsRequired => UpdateData?.ActionsRequired ?? CreateData?.ActionsRequired ?? ViewData?.ActionsRequired;
    public int? AffectedPartyID => UpdateData?.AffectedPartyID ?? CreateData?.AffectedPartyID ?? ViewData?.AffectedPartyID;
    public int? ProductGroupID => UpdateData?.ProductGroupID ?? CreateData?.ProductGroupID ?? ViewData?.ProductGroupID;
    public int? ProductID => UpdateData?.ProductID ?? CreateData?.ProductID ?? ViewData?.ProductID;
    public int? ComponentID => UpdateData?.ComponentID ?? CreateData?.ComponentID ?? ViewData?.ComponentID;
    public string? ProductReference => UpdateData?.ProductReference ?? CreateData?.ProductReference ?? ViewData?.ProductReference;
    public int? RiskPriorityID => UpdateData?.RiskPriorityID ?? CreateData?.RiskPriorityID ?? ViewData?.RiskPriorityID;
    public int? OriginalPriorityID => UpdateData?.OriginalPriorityID ?? CreateData?.OriginalPriorityID ?? ViewData?.OriginalPriorityID;
    public int? PriorityID => UpdateData?.PriorityID ?? CreateData?.PriorityID ?? ViewData?.PriorityID;
    public int? RiskID => UpdateData?.RiskID ?? CreateData?.RiskID ?? ViewData?.RiskID;
    public int ImpactLevel => UpdateData?.ImpactLevel ?? CreateData?.ImpactLevel ?? ViewData?.ImpactLevel ?? 0;
    public DateTime? EsculationDate => UpdateData?.EsculationDate ?? CreateData?.EsculationDate ?? ViewData?.EsculationDate;
    public string? Justification => UpdateData?.Justification ?? CreateData?.Justification ?? ViewData?.Justification;
    public DateTime? LastActionTaken => UpdateData?.LastActionTaken ?? CreateData?.LastActionTaken ?? ViewData?.LastActionTaken;
    public int StatusID => UpdateData?.StatusID ?? CreateData?.StatusID ?? ViewData?.StatusID ?? 0;
    public bool IsConsumerIssue => UpdateData?.IsConsumerIssue ?? CreateData?.IsConsumerIssue ?? ViewData?.IsConsumerIssue ?? false;
    public int? ConsumerID => UpdateData?.ConsumerID ?? CreateData?.ConsumerID ?? ViewData?.ConsumerID;
    public DateTime? DelayedDate => UpdateData?.DelayedDate ?? CreateData?.DelayedDate ?? ViewData?.DelayedDate;
    public int? SiteAuditID => UpdateData?.SiteAuditID ?? CreateData?.SiteAuditID ?? ViewData?.SiteAuditID;
    public int? QuestionID => UpdateData?.QuestionID ?? CreateData?.QuestionID ?? ViewData?.QuestionID;
    public int? OptionID => UpdateData?.OptionID ?? CreateData?.OptionID ?? ViewData?.OptionID;
    public int? ResultID => UpdateData?.ResultID ?? CreateData?.ResultID ?? ViewData?.ResultID;
    public int? SampleGroupSiteID => UpdateData?.SampleGroupSiteID ?? CreateData?.SampleGroupSiteID ?? ViewData?.SampleGroupSiteID;
    public int? SampleID => UpdateData?.SampleID ?? CreateData?.SampleID ?? ViewData?.SampleID;
    public int? SampleOptionID => UpdateData?.SampleOptionID ?? CreateData?.SampleOptionID ?? ViewData?.SampleOptionID;
    public int? SampleResultID => UpdateData?.SampleResultID ?? CreateData?.SampleResultID ?? ViewData?.SampleResultID;
    public int? NonConformanceTypeID => UpdateData?.NonConformanceTypeID ?? CreateData?.NonConformanceTypeID ?? ViewData?.NonConformanceTypeID;
    public int? NonConCount => UpdateData?.NonConCount ?? CreateData?.NonConCount ?? ViewData?.NonConCount;
    public DateTime? LastOccuranceDate => UpdateData?.LastOccuranceDate ?? CreateData?.LastOccuranceDate ?? ViewData?.LastOccuranceDate;
    public int? LoggedByUser => UpdateData?.LoggedByUser ?? CreateData?.LoggedByUser ?? ViewData?.LoggedByUser;
    public int? LoggedByContact => UpdateData?.LoggedByContact ?? CreateData?.LoggedByContact ?? ViewData?.LoggedByContact;
    public int? CreatedByUser => UpdateData?.CreatedByUser ?? CreateData?.CreatedByUser ?? ViewData?.CreatedByUser;
    public int? CreatedByContact => UpdateData?.CreatedByContact ?? CreateData?.CreatedByContact ?? ViewData?.CreatedByContact;
    public DateTime? LoggedDate => UpdateData?.LoggedDate ?? CreateData?.LoggedDate ?? ViewData?.LoggedDate;
    public DateTime? IncidentPendingDate => UpdateData?.IncidentPendingDate ?? CreateData?.IncidentPendingDate ?? ViewData?.IncidentPendingDate;
    public DateTime? IncidentCloseDate => UpdateData?.IncidentCloseDate ?? CreateData?.IncidentCloseDate ?? ViewData?.IncidentCloseDate;
    public string? UpdatedBy => ViewData?.UpdatedBy;
    public DateTime? LastUpdated => ViewData?.LastUpdated;
    public bool Active => UpdateData?.Active ?? ViewData?.Active ?? true;

    // Mode helpers
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    // Factory methods
    public static IncidentEditorViewModel ForView(IncidentResponse data)
    {
        return new IncidentEditorViewModel
        {
            Mode = EditorMode.View,
            ViewData = data
        };
    }

    public static IncidentEditorViewModel ForEdit(IncidentResponse data)
    {
        return new IncidentEditorViewModel
        {
            Mode = EditorMode.Edit,
            ViewData = data,
            UpdateData = new UpdateIncidentRequest
            {
                IncidentID = data.IncidentID,
                IncidentDate = data.IncidentDate,
                ReferenceNo = data.ReferenceNo,
                QuestionCategoryID = data.QuestionCategoryID,
                IncidentSourceID = data.IncidentSourceID,
                IncidentTypeID = data.IncidentTypeID,
                OriginalAssignedUser = data.OriginalAssignedUser,
                OriginalAssignedContact = data.OriginalAssignedContact,
                CurrentAssignedUser = data.CurrentAssignedUser,
                CurrentAssignedContact = data.CurrentAssignedContact,
                ResponsibleUser = data.ResponsibleUser,
                AccountID = data.AccountID,
                SiteID = data.SiteID,
                DepartmentID = data.DepartmentID,
                Location = data.Location,
                IncidentTitleID = data.IncidentTitleID,
                Title = data.Title,
                Description = data.Description,
                Comments = data.Comments,
                ActionsRequired = data.ActionsRequired,
                AffectedPartyID = data.AffectedPartyID,
                ProductGroupID = data.ProductGroupID,
                ProductID = data.ProductID,
                ComponentID = data.ComponentID,
                ProductReference = data.ProductReference,
                RiskPriorityID = data.RiskPriorityID,
                OriginalPriorityID = data.OriginalPriorityID,
                PriorityID = data.PriorityID,
                RiskID = data.RiskID,
                ImpactLevel = data.ImpactLevel,
                EsculationDate = data.EsculationDate,
                Justification = data.Justification,
                LastActionTaken = data.LastActionTaken,
                StatusID = data.StatusID,
                IsConsumerIssue = data.IsConsumerIssue,
                ConsumerID = data.ConsumerID,
                DelayedDate = data.DelayedDate,
                SiteAuditID = data.SiteAuditID,
                QuestionID = data.QuestionID,
                OptionID = data.OptionID,
                ResultID = data.ResultID,
                SampleGroupSiteID = data.SampleGroupSiteID,
                SampleID = data.SampleID,
                SampleOptionID = data.SampleOptionID,
                SampleResultID = data.SampleResultID,
                NonConformanceTypeID = data.NonConformanceTypeID,
                NonConCount = data.NonConCount,
                LastOccuranceDate = data.LastOccuranceDate,
                LoggedByUser = data.LoggedByUser,
                LoggedByContact = data.LoggedByContact,
                CreatedByUser = data.CreatedByUser,
                CreatedByContact = data.CreatedByContact,
                LoggedDate = data.LoggedDate,
                IncidentPendingDate = data.IncidentPendingDate,
                IncidentCloseDate = data.IncidentCloseDate,
                Active = data.Active
            }
        };
    }

    public static IncidentEditorViewModel ForCreate()
    {
        return new IncidentEditorViewModel
        {
            Mode = EditorMode.Create,
            CreateData = new CreateIncidentRequest()
        };
    }
}
