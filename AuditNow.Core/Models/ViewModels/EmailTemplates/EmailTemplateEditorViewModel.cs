using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.EmailTemplates;

/// <summary>
/// Wrapper ViewModel for the email template editor partial view
/// </summary>
public class EmailTemplateEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public EmailTemplateResponse? Response { get; init; }
    
    // For Create mode
    public CreateEmailTemplateRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateEmailTemplateRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int EmailTemplateID => Response?.EmailTemplateID ?? UpdateRequest?.EmailTemplateID ?? 0;
    public string EmailTemplateName => Response?.EmailTemplateName ?? UpdateRequest?.EmailTemplateName ?? CreateRequest?.EmailTemplateName ?? string.Empty;
    public string EmailTemplateSubject => Response?.EmailTemplateSubject ?? UpdateRequest?.EmailTemplateSubject ?? CreateRequest?.EmailTemplateSubject ?? string.Empty;
    public string EmailTemplateText => Response?.EmailTemplateText ?? UpdateRequest?.EmailTemplateText ?? CreateRequest?.EmailTemplateText ?? string.Empty;
    public int? TemplateTypeID => Response?.TemplateTypeID ?? UpdateRequest?.TemplateTypeID ?? CreateRequest?.TemplateTypeID;
    public bool? IsScheduledAuditor => Response?.IsScheduledAuditor ?? UpdateRequest?.IsScheduledAuditor ?? CreateRequest?.IsScheduledAuditor;
    public bool? IsScheduledSite => Response?.IsScheduledSite ?? UpdateRequest?.IsScheduledSite ?? CreateRequest?.IsScheduledSite;
    public bool? IsReScheduledSite => Response?.IsReScheduledSite ?? UpdateRequest?.IsReScheduledSite ?? CreateRequest?.IsReScheduledSite;
    public bool? IsNotification => Response?.IsNotification ?? UpdateRequest?.IsNotification ?? CreateRequest?.IsNotification;
    public bool? IsAuditReport => Response?.IsAuditReport ?? UpdateRequest?.IsAuditReport ?? CreateRequest?.IsAuditReport;
    public bool? IsScheduledSamples => Response?.IsScheduledSamples ?? UpdateRequest?.IsScheduledSamples ?? CreateRequest?.IsScheduledSamples;
    public bool? IsForgotPassword => Response?.IsForgotPassword ?? UpdateRequest?.IsForgotPassword ?? CreateRequest?.IsForgotPassword;
    public bool? IsNewIncident => Response?.IsNewIncident ?? UpdateRequest?.IsNewIncident ?? CreateRequest?.IsNewIncident;
    public bool? IsUpdateIncident => Response?.IsUpdateIncident ?? UpdateRequest?.IsUpdateIncident ?? CreateRequest?.IsUpdateIncident;
    public bool? IsDeleteIncident => Response?.IsDeleteIncident ?? UpdateRequest?.IsDeleteIncident ?? CreateRequest?.IsDeleteIncident;
    public bool? IsReassignedIncident => Response?.IsReassignedIncident ?? UpdateRequest?.IsReassignedIncident ?? CreateRequest?.IsReassignedIncident;
    public bool? IsReactivatedIncident => Response?.IsReactivatedIncident ?? UpdateRequest?.IsReactivatedIncident ?? CreateRequest?.IsReactivatedIncident;
    public bool? IsNewAction => Response?.IsNewAction ?? UpdateRequest?.IsNewAction ?? CreateRequest?.IsNewAction;
    public bool? IsUpdateAction => Response?.IsUpdateAction ?? UpdateRequest?.IsUpdateAction ?? CreateRequest?.IsUpdateAction;
    public bool? IsDeleteAction => Response?.IsDeleteAction ?? UpdateRequest?.IsDeleteAction ?? CreateRequest?.IsDeleteAction;
    public bool? IsIncidentStatusNotification => Response?.IsIncidentStatusNotification ?? UpdateRequest?.IsIncidentStatusNotification ?? CreateRequest?.IsIncidentStatusNotification;
    public bool? IsEscalation => Response?.IsEscalation ?? UpdateRequest?.IsEscalation ?? CreateRequest?.IsEscalation;
    public bool? IsIncompleteAuditNotification => Response?.IsIncompleteAuditNotification ?? UpdateRequest?.IsIncompleteAuditNotification ?? CreateRequest?.IsIncompleteAuditNotification;
    public bool? IsScheduledSurvey => Response?.IsScheduledSurvey ?? UpdateRequest?.IsScheduledSurvey ?? CreateRequest?.IsScheduledSurvey;
    public bool? IsCompletedSurvey => Response?.IsCompletedSurvey ?? UpdateRequest?.IsCompletedSurvey ?? CreateRequest?.IsCompletedSurvey;
    public bool? IsReminderSurvey => Response?.IsReminderSurvey ?? UpdateRequest?.IsReminderSurvey ?? CreateRequest?.IsReminderSurvey;
    public bool? IsIncidentConsumerNotify => Response?.IsIncidentConsumerNotify ?? UpdateRequest?.IsIncidentConsumerNotify ?? CreateRequest?.IsIncidentConsumerNotify;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    // Factory methods for clean instantiation
    public static EmailTemplateEditorViewModel ForView(EmailTemplateResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static EmailTemplateEditorViewModel ForEdit(EmailTemplateResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateEmailTemplateRequest
            {
                EmailTemplateID = response.EmailTemplateID,
                EmailTemplateName = response.EmailTemplateName,
                EmailTemplateSubject = response.EmailTemplateSubject,
                EmailTemplateText = response.EmailTemplateText,
                TemplateTypeID = response.TemplateTypeID,
                IsScheduledAuditor = response.IsScheduledAuditor,
                IsScheduledSite = response.IsScheduledSite,
                IsReScheduledSite = response.IsReScheduledSite,
                IsNotification = response.IsNotification,
                IsAuditReport = response.IsAuditReport,
                IsScheduledSamples = response.IsScheduledSamples,
                IsForgotPassword = response.IsForgotPassword,
                IsNewIncident = response.IsNewIncident,
                IsUpdateIncident = response.IsUpdateIncident,
                IsDeleteIncident = response.IsDeleteIncident,
                IsReassignedIncident = response.IsReassignedIncident,
                IsReactivatedIncident = response.IsReactivatedIncident,
                IsNewAction = response.IsNewAction,
                IsUpdateAction = response.IsUpdateAction,
                IsDeleteAction = response.IsDeleteAction,
                IsIncidentStatusNotification = response.IsIncidentStatusNotification,
                IsEscalation = response.IsEscalation,
                IsIncompleteAuditNotification = response.IsIncompleteAuditNotification,
                IsScheduledSurvey = response.IsScheduledSurvey,
                IsCompletedSurvey = response.IsCompletedSurvey,
                IsReminderSurvey = response.IsReminderSurvey,
                IsIncidentConsumerNotify = response.IsIncidentConsumerNotify,
                Active = response.Active
            }
        };
    
    public static EmailTemplateEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateEmailTemplateRequest()
        };
}
