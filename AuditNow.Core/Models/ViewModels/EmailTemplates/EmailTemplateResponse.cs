namespace AuditNow.Core.Models.ViewModels.EmailTemplates;

/// <summary>
/// Read model for displaying email template data
/// </summary>
public record EmailTemplateResponse
{
    public int EmailTemplateID { get; init; }
    public string EmailTemplateName { get; init; } = string.Empty;
    public string EmailTemplateSubject { get; init; } = string.Empty;
    public string EmailTemplateText { get; init; } = string.Empty;
    public int? TemplateTypeID { get; init; }
    public bool? IsScheduledAuditor { get; init; }
    public bool? IsScheduledSite { get; init; }
    public bool? IsReScheduledSite { get; init; }
    public bool? IsNotification { get; init; }
    public bool? IsAuditReport { get; init; }
    public bool? IsScheduledSamples { get; init; }
    public bool? IsForgotPassword { get; init; }
    public bool? IsNewIncident { get; init; }
    public bool? IsUpdateIncident { get; init; }
    public bool? IsDeleteIncident { get; init; }
    public bool? IsReassignedIncident { get; init; }
    public bool? IsReactivatedIncident { get; init; }
    public bool? IsNewAction { get; init; }
    public bool? IsUpdateAction { get; init; }
    public bool? IsDeleteAction { get; init; }
    public bool? IsIncidentStatusNotification { get; init; }
    public bool? IsEscalation { get; init; }
    public bool? IsIncompleteAuditNotification { get; init; }
    public bool? IsScheduledSurvey { get; init; }
    public bool? IsCompletedSurvey { get; init; }
    public bool? IsReminderSurvey { get; init; }
    public bool? IsIncidentConsumerNotify { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
}
