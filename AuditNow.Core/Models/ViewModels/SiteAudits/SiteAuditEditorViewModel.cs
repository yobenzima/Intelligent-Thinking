using AuditNow.Core.Common;
using AuditNow.Core.Models;

namespace AuditNow.Core.Models.ViewModels.SiteAudits;

public class SiteAuditEditorViewModel
{
    public EditorMode Mode { get; init; }

    public SiteAuditResponse? Response { get; init; }
    public CreateSiteAuditRequest? CreateRequest { get; init; }
    public UpdateSiteAuditRequest? UpdateRequest { get; init; }
    public SiteAudit? Entity { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public int SiteAuditID => Entity?.SiteAuditID ?? Response?.SiteAuditID ?? UpdateRequest?.SiteAuditID ?? 0;
    public int AccountID => Entity?.AccountID ?? Response?.AccountID ?? UpdateRequest?.AccountID ?? CreateRequest?.AccountID ?? 0;
    public int SiteID => Entity?.SiteID ?? Response?.SiteID ?? UpdateRequest?.SiteID ?? CreateRequest?.SiteID ?? 0;
    public int AuditID => Entity?.AuditID ?? Response?.AuditID ?? UpdateRequest?.AuditID ?? CreateRequest?.AuditID ?? 0;

    public string? AuditScore => Entity?.AuditScore ?? Response?.AuditScore ?? UpdateRequest?.AuditScore ?? CreateRequest?.AuditScore;
    public decimal? AuditPercentage => Entity?.AuditPercentage ?? Response?.AuditPercentage ?? UpdateRequest?.AuditPercentage ?? CreateRequest?.AuditPercentage;
    public decimal? AuditPassmark => Entity?.AuditPassmark ?? Response?.AuditPassmark ?? UpdateRequest?.AuditPassmark ?? CreateRequest?.AuditPassmark;
    public string? AuditRefNo => Entity?.AuditRefNo ?? Response?.AuditRefNo ?? UpdateRequest?.AuditRefNo ?? CreateRequest?.AuditRefNo;

    public int AssignedUserID => Entity?.AssignedUserID ?? Response?.AssignedUserID ?? UpdateRequest?.AssignedUserID ?? CreateRequest?.AssignedUserID ?? 0;
    public int GeoLocationID => Entity?.GeoLocationID ?? Response?.GeoLocationID ?? UpdateRequest?.GeoLocationID ?? CreateRequest?.GeoLocationID ?? 1;

    public DateTime OriginalDateDue => Entity?.OriginalDateDue ?? Response?.OriginalDateDue ?? UpdateRequest?.OriginalDateDue ?? CreateRequest?.OriginalDateDue ?? DateTime.Now.Date;
    public DateTime DateDue => Entity?.DateDue ?? Response?.DateDue ?? UpdateRequest?.DateDue ?? CreateRequest?.DateDue ?? DateTime.Now.Date;

    public DateTime? AuditStartDate => Entity?.AuditStartDate ?? Response?.AuditStartDate ?? UpdateRequest?.AuditStartDate ?? CreateRequest?.AuditStartDate;
    public DateTime? AuditEndDate => Entity?.AuditEndDate ?? Response?.AuditEndDate ?? UpdateRequest?.AuditEndDate ?? CreateRequest?.AuditEndDate;

    public bool IsComplete => Entity?.IsComplete ?? Response?.IsComplete ?? UpdateRequest?.IsComplete ?? CreateRequest?.IsComplete ?? false;
    public DateTime? DateComplete => Entity?.DateComplete ?? Response?.DateComplete ?? UpdateRequest?.DateComplete ?? CreateRequest?.DateComplete;
    public bool? IsScheduled => Entity?.IsScheduled ?? Response?.IsScheduled ?? UpdateRequest?.IsScheduled ?? CreateRequest?.IsScheduled;

    public bool AuditApproved => Entity?.AuditApproved ?? Response?.AuditApproved ?? UpdateRequest?.AuditApproved ?? CreateRequest?.AuditApproved ?? false;
    public string? ApprovedBy => Entity?.ApprovedBy ?? Response?.ApprovedBy ?? UpdateRequest?.ApprovedBy ?? CreateRequest?.ApprovedBy;
    public DateTime? ApprovedDate => Entity?.ApprovedDate ?? Response?.ApprovedDate ?? UpdateRequest?.ApprovedDate ?? CreateRequest?.ApprovedDate;

    public bool? IsAuditReportSent => Entity?.IsAuditReportSent ?? Response?.IsAuditReportSent ?? UpdateRequest?.IsAuditReportSent ?? CreateRequest?.IsAuditReportSent;
    public bool? Published => Entity?.Published ?? Response?.Published ?? UpdateRequest?.Published ?? CreateRequest?.Published;
    public string? PublishBy => Entity?.PublishBy ?? Response?.PublishBy ?? UpdateRequest?.PublishBy ?? CreateRequest?.PublishBy;
    public DateTime? PublishDate => Entity?.PublishDate ?? Response?.PublishDate ?? UpdateRequest?.PublishDate ?? CreateRequest?.PublishDate;
    public string? PublishURL => Entity?.PublishURL ?? Response?.PublishURL ?? UpdateRequest?.PublishURL ?? CreateRequest?.PublishURL;

    public string? SpecialInstructions => Entity?.SpecialInstructions ?? Response?.SpecialInstructions ?? UpdateRequest?.SpecialInstructions ?? CreateRequest?.SpecialInstructions;
    public string? AuditComments => Entity?.AuditComments ?? Response?.AuditComments ?? UpdateRequest?.AuditComments ?? CreateRequest?.AuditComments;

    public bool ActionsNotRequired => Entity?.ActionsNotRequired ?? Response?.ActionsNotRequired ?? UpdateRequest?.ActionsNotRequired ?? CreateRequest?.ActionsNotRequired ?? false;
    public bool CommentsNotRequired => Entity?.CommentsNotRequired ?? Response?.CommentsNotRequired ?? UpdateRequest?.CommentsNotRequired ?? CreateRequest?.CommentsNotRequired ?? false;

    public int? LaboratoryID => Entity?.LaboratoryID ?? Response?.LaboratoryID ?? UpdateRequest?.LaboratoryID ?? CreateRequest?.LaboratoryID;
    public bool IncidentsLogged => Entity?.IncidentsLogged ?? Response?.IncidentsLogged ?? UpdateRequest?.IncidentsLogged ?? CreateRequest?.IncidentsLogged ?? false;

    public DateTime LastUpdated => Entity?.LastUpdated ?? Response?.LastUpdated ?? UpdateRequest?.LastUpdated ?? CreateRequest?.LastUpdated ?? DateTime.Now;
    public string? UpdatedBy => Entity?.UpdatedBy ?? Response?.UpdatedBy ?? UpdateRequest?.UpdatedBy ?? CreateRequest?.UpdatedBy;
    public bool IsExpired => Entity?.IsExpired ?? Response?.IsExpired ?? UpdateRequest?.IsExpired ?? CreateRequest?.IsExpired ?? false;
    public bool Active => Entity?.Active ?? Response?.Active ?? UpdateRequest?.Active ?? CreateRequest?.Active ?? true;

    public static SiteAuditEditorViewModel ForView(SiteAuditResponse response) =>
        new()
        {
            Mode = EditorMode.View,
            Response = response
        };

    public static SiteAuditEditorViewModel ForView(SiteAudit entity) =>
        new()
        {
            Mode = EditorMode.View,
            Entity = entity,
            Response = ToResponse(entity)
        };

    public static SiteAuditEditorViewModel ForEdit(UpdateSiteAuditRequest request) =>
        new()
        {
            Mode = EditorMode.Edit,
            UpdateRequest = request,
            Response = ToResponse(request)
        };

    public static SiteAuditEditorViewModel ForEdit(SiteAudit entity) =>
        new()
        {
            Mode = EditorMode.Edit,
            Entity = entity,
            UpdateRequest = ToUpdateRequest(entity),
            Response = ToResponse(entity)
        };

    public static SiteAuditEditorViewModel ForCreate() =>
        new()
        {
            Mode = EditorMode.Create,
            CreateRequest = new CreateSiteAuditRequest
            {
                DateDue = DateTime.Now.Date,
                OriginalDateDue = DateTime.Now.Date,
                ActionsNotRequired = false,
                CommentsNotRequired = false,
                IncidentsLogged = false,
                IsScheduled = true,
                IsComplete = false,
                AuditApproved = false,
                IsExpired = false,
                Active = true,
                LastUpdated = DateTime.Now
            }
        };

    private static UpdateSiteAuditRequest ToUpdateRequest(SiteAudit entity) =>
        new()
        {
            SiteAuditID = entity.SiteAuditID,
            AccountID = entity.AccountID,
            SiteID = entity.SiteID,
            AuditID = entity.AuditID,
            AuditScore = entity.AuditScore,
            AuditPercentage = entity.AuditPercentage,
            AuditPassmark = entity.AuditPassmark,
            AuditRefNo = entity.AuditRefNo,
            AssignedUserID = entity.AssignedUserID,
            GeoLocationID = entity.GeoLocationID,
            OriginalDateDue = entity.OriginalDateDue,
            DateDue = entity.DateDue,
            AuditStartDate = entity.AuditStartDate,
            AuditEndDate = entity.AuditEndDate,
            IsComplete = entity.IsComplete,
            DateComplete = entity.DateComplete,
            IsScheduled = entity.IsScheduled,
            AuditApproved = entity.AuditApproved,
            ApprovedBy = entity.ApprovedBy,
            ApprovedDate = entity.ApprovedDate,
            IsAuditReportSent = entity.IsAuditReportSent,
            Published = entity.Published,
            PublishBy = entity.PublishBy,
            PublishDate = entity.PublishDate,
            PublishURL = entity.PublishURL,
            SpecialInstructions = entity.SpecialInstructions,
            AuditComments = entity.AuditComments,
            ActionsNotRequired = entity.ActionsNotRequired,
            CommentsNotRequired = entity.CommentsNotRequired,
            LaboratoryID = entity.LaboratoryID,
            IncidentsLogged = entity.IncidentsLogged,
            LastUpdated = entity.LastUpdated,
            UpdatedBy = entity.UpdatedBy,
            IsExpired = entity.IsExpired,
            Active = entity.Active
        };

    private static SiteAuditResponse ToResponse(UpdateSiteAuditRequest request) =>
        new()
        {
            SiteAuditID = request.SiteAuditID,
            AccountID = request.AccountID,
            SiteID = request.SiteID,
            AuditID = request.AuditID,
            AuditScore = request.AuditScore,
            AuditPercentage = request.AuditPercentage,
            AuditPassmark = request.AuditPassmark,
            AuditRefNo = request.AuditRefNo,
            AssignedUserID = request.AssignedUserID,
            GeoLocationID = request.GeoLocationID,
            OriginalDateDue = request.OriginalDateDue,
            DateDue = request.DateDue,
            AuditStartDate = request.AuditStartDate,
            AuditEndDate = request.AuditEndDate,
            IsComplete = request.IsComplete,
            DateComplete = request.DateComplete,
            IsScheduled = request.IsScheduled,
            AuditApproved = request.AuditApproved,
            ApprovedBy = request.ApprovedBy,
            ApprovedDate = request.ApprovedDate,
            IsAuditReportSent = request.IsAuditReportSent,
            Published = request.Published,
            PublishBy = request.PublishBy,
            PublishDate = request.PublishDate,
            PublishURL = request.PublishURL,
            SpecialInstructions = request.SpecialInstructions,
            AuditComments = request.AuditComments,
            ActionsNotRequired = request.ActionsNotRequired,
            CommentsNotRequired = request.CommentsNotRequired,
            LaboratoryID = request.LaboratoryID,
            IncidentsLogged = request.IncidentsLogged,
            LastUpdated = request.LastUpdated,
            UpdatedBy = request.UpdatedBy,
            IsExpired = request.IsExpired,
            Active = request.Active
        };

    private static SiteAuditResponse ToResponse(SiteAudit entity) =>
        new()
        {
            SiteAuditID = entity.SiteAuditID,
            AccountID = entity.AccountID,
            SiteID = entity.SiteID,
            AuditID = entity.AuditID,
            AuditScore = entity.AuditScore,
            AuditPercentage = entity.AuditPercentage,
            AuditPassmark = entity.AuditPassmark,
            AuditRefNo = entity.AuditRefNo,
            AssignedUserID = entity.AssignedUserID,
            GeoLocationID = entity.GeoLocationID,
            OriginalDateDue = entity.OriginalDateDue,
            DateDue = entity.DateDue,
            AuditStartDate = entity.AuditStartDate,
            AuditEndDate = entity.AuditEndDate,
            IsComplete = entity.IsComplete,
            DateComplete = entity.DateComplete,
            IsScheduled = entity.IsScheduled,
            AuditApproved = entity.AuditApproved,
            ApprovedBy = entity.ApprovedBy,
            ApprovedDate = entity.ApprovedDate,
            IsAuditReportSent = entity.IsAuditReportSent,
            Published = entity.Published,
            PublishBy = entity.PublishBy,
            PublishDate = entity.PublishDate,
            PublishURL = entity.PublishURL,
            SpecialInstructions = entity.SpecialInstructions,
            AuditComments = entity.AuditComments,
            ActionsNotRequired = entity.ActionsNotRequired,
            CommentsNotRequired = entity.CommentsNotRequired,
            LaboratoryID = entity.LaboratoryID,
            IncidentsLogged = entity.IncidentsLogged,
            LastUpdated = entity.LastUpdated,
            UpdatedBy = entity.UpdatedBy,
            IsExpired = entity.IsExpired,
            Active = entity.Active
        };
}
