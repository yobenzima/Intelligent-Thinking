using AuditNow.Core.Common;
using System;

namespace AuditNow.Core.Models.ViewModels.TemplateTypes;

/// <summary>
/// Wrapper ViewModel for the template type editor partial view
/// </summary>
public class TemplateTypeEditorViewModel
{
    public EditorMode Mode { get; init; }

    // For View and Edit modes
    public TemplateTypeResponse? Response { get; init; }

    // For Create mode
    public CreateTemplateTypeRequest? CreateRequest { get; init; }

    // For Edit mode
    public UpdateTemplateTypeRequest? UpdateRequest { get; init; }

    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public int TemplateTypeID => Response?.TemplateTypeID ?? UpdateRequest?.TemplateTypeID ?? 0;
    public string TemplateTypeName => Response?.TemplateTypeName ?? UpdateRequest?.TemplateTypeName ?? CreateRequest?.TemplateTypeName ?? string.Empty;
    public bool IsScheduledAuditor => Response?.IsScheduledAuditor ?? UpdateRequest?.IsScheduledAuditor ?? CreateRequest?.IsScheduledAuditor ?? false;
    public bool IsScheduledSite => Response?.IsScheduledSite ?? UpdateRequest?.IsScheduledSite ?? CreateRequest?.IsScheduledSite ?? false;
    public bool IsReScheduledSite => Response?.IsReScheduledSite ?? UpdateRequest?.IsReScheduledSite ?? CreateRequest?.IsReScheduledSite ?? false;
    public bool IsNotification => Response?.IsNotification ?? UpdateRequest?.IsNotification ?? CreateRequest?.IsNotification ?? false;
    public bool IsAuditReport => Response?.IsAuditReport ?? UpdateRequest?.IsAuditReport ?? CreateRequest?.IsAuditReport ?? false;
    public bool IsScheduledSamples => Response?.IsScheduledSamples ?? UpdateRequest?.IsScheduledSamples ?? CreateRequest?.IsScheduledSamples ?? false;
    public bool IsForgotPassword => Response?.IsForgotPassword ?? UpdateRequest?.IsForgotPassword ?? CreateRequest?.IsForgotPassword ?? false;
    public bool IsNewIncident => Response?.IsNewIncident ?? UpdateRequest?.IsNewIncident ?? CreateRequest?.IsNewIncident ?? false;
    public bool IsUpdateIncident => Response?.IsUpdateIncident ?? UpdateRequest?.IsUpdateIncident ?? CreateRequest?.IsUpdateIncident ?? false;
    public bool IsDeleteIncident => Response?.IsDeleteIncident ?? UpdateRequest?.IsDeleteIncident ?? CreateRequest?.IsDeleteIncident ?? false;
    public bool IsReassignedIncident => Response?.IsReassignedIncident ?? UpdateRequest?.IsReassignedIncident ?? CreateRequest?.IsReassignedIncident ?? false;
    public bool IsReactivatedIncident => Response?.IsReactivatedIncident ?? UpdateRequest?.IsReactivatedIncident ?? CreateRequest?.IsReactivatedIncident ?? false;
    public bool IsNewAction => Response?.IsNewAction ?? UpdateRequest?.IsNewAction ?? CreateRequest?.IsNewAction ?? false;
    public bool IsUpdateAction => Response?.IsUpdateAction ?? UpdateRequest?.IsUpdateAction ?? CreateRequest?.IsUpdateAction ?? false;
    public bool IsDeleteAction => Response?.IsDeleteAction ?? UpdateRequest?.IsDeleteAction ?? CreateRequest?.IsDeleteAction ?? false;
    public bool IsIncidentStatusNotification => Response?.IsIncidentStatusNotification ?? UpdateRequest?.IsIncidentStatusNotification ?? CreateRequest?.IsIncidentStatusNotification ?? false;
    public bool IsEscalation => Response?.IsEscalation ?? UpdateRequest?.IsEscalation ?? CreateRequest?.IsEscalation ?? false;
    public bool IsIncompleteAuditNotification => Response?.IsIncompleteAuditNotification ?? UpdateRequest?.IsIncompleteAuditNotification ?? CreateRequest?.IsIncompleteAuditNotification ?? false;
    public bool IsScheduledSurvey => Response?.IsScheduledSurvey ?? UpdateRequest?.IsScheduledSurvey ?? CreateRequest?.IsScheduledSurvey ?? false;
    public bool IsCompletedSurvey => Response?.IsCompletedSurvey ?? UpdateRequest?.IsCompletedSurvey ?? CreateRequest?.IsCompletedSurvey ?? false;
    public bool IsReminderSurvey => Response?.IsReminderSurvey ?? UpdateRequest?.IsReminderSurvey ?? CreateRequest?.IsReminderSurvey ?? false;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? CreateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;

    // Factory methods for clean instantiation
    public static TemplateTypeEditorViewModel ForView(TemplateTypeResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static TemplateTypeEditorViewModel ForEdit(TemplateTypeResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateTemplateTypeRequest
            {
                TemplateTypeID = response.TemplateTypeID,
                TemplateTypeName = response.TemplateTypeName,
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
                Active = response.Active
            }
        };

    public static TemplateTypeEditorViewModel ForCreate() =>
        new()
        {
            Mode = EditorMode.Create,
            CreateRequest = new CreateTemplateTypeRequest()
        };
}