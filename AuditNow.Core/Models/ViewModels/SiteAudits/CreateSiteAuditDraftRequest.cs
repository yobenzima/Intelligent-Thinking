namespace AuditNow.Core.Models.ViewModels.SiteAudits;

/// <summary>
/// Command model for saving a SiteAudit draft.
/// Supports both create (no SiteAuditID) and update (with SiteAuditID).
/// </summary>
public record CreateSiteAuditDraftRequest
{
    public int? SiteAuditID { get; set; }
    public int AuditID { get; set; }
    public int AccountID { get; set; }
    public int SiteID { get; set; }
    public int AssignedUserID { get; set; }
    public int GeoLocationID { get; set; }

    public string? AuditScore { get; set; }
    public decimal? AuditPercentage { get; set; }
    public decimal? AuditPassmark { get; set; }
    public string? AuditRefNo { get; set; }

    public DateTime? OriginalDateDue { get; set; }
    public DateTime? DateDue { get; set; }
    public DateTime? AuditStartDate { get; set; }
    public DateTime? AuditEndDate { get; set; }

    public bool? IsComplete { get; set; }
    public DateTime? DateComplete { get; set; }
    public bool? IsScheduled { get; set; }
    public bool? AuditApproved { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public bool? IsAuditReportSent { get; set; }
    public bool? Published { get; set; }
    public string? PublishBy { get; set; }
    public DateTime? PublishDate { get; set; }
    public string? PublishURL { get; set; }

    public string? SpecialInstructions { get; set; }
    public string? AuditComments { get; set; }
    public bool? ActionsNotRequired { get; set; }
    public bool? CommentsNotRequired { get; set; }
    public int? LaboratoryID { get; set; }
    public bool? IncidentsLogged { get; set; }

    public DateTime? LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool? IsExpired { get; set; }
    public bool? Active { get; set; }
}
