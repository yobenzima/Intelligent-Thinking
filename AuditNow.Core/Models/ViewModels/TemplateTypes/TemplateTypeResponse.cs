using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.TemplateTypes;

public class TemplateTypeResponse
{
    public int TemplateTypeID { get; set; }
    public string? TemplateTypeName { get; set; }
    public bool IsScheduledAuditor { get; set; }
    public bool IsScheduledSite { get; set; }
    public bool IsReScheduledSite { get; set; }
    public bool IsNotification { get; set; }
    public bool IsAuditReport { get; set; }
    public bool IsScheduledSamples { get; set; }
    public bool IsForgotPassword { get; set; }
    public bool IsNewIncident { get; set; }
    public bool IsUpdateIncident { get; set; }
    public bool IsDeleteIncident { get; set; }
    public bool IsReassignedIncident { get; set; }
    public bool IsReactivatedIncident { get; set; }
    public bool IsNewAction { get; set; }
    public bool IsUpdateAction { get; set; }
    public bool IsDeleteAction { get; set; }
    public bool IsIncidentStatusNotification { get; set; }
    public bool IsEscalation { get; set; }
    public bool IsIncompleteAuditNotification { get; set; }
    public bool IsScheduledSurvey { get; set; }
    public bool IsCompletedSurvey { get; set; }
    public bool IsReminderSurvey { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}
