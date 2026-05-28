using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SMSTemplate : BaseEntity
{
    [Required]
    public int SMSTemplateID { get; set; }
    [Required]
    [MaxLength(100)]
    public string SMSTemplateName { get; set; } 
    [Required]
    [MaxLength(1000)]
    public string SMSTemplateText { get; set; } 
    public int? TemplateTypeID { get; set; }
    [Required]
    public bool IsScheduledAuditor { get; set; }
    [Required]
    public bool IsScheduledSite { get; set; }
    [Required]
    public bool IsReScheduledSite { get; set; }
    [Required]
    public bool IsNotification { get; set; }
    [Required]
    public bool IsAuditReport { get; set; }
    [Required]
    public bool IsScheduledSamples { get; set; }
    [Required]
    public bool IsForgotPassword { get; set; }
    [Required]
    public bool IsNewIncident { get; set; }
    [Required]
    public bool IsUpdateIncident { get; set; }
    [Required]
    public bool IsDeleteIncident { get; set; }
    [Required]
    public bool IsReassignedIncident { get; set; }
    [Required]
    public bool IsReactivatedIncident { get; set; }
    [Required]
    public bool IsNewAction { get; set; }
    [Required]
    public bool IsUpdateAction { get; set; }
    [Required]
    public bool IsDeleteAction { get; set; }
    [Required]
    public bool IsIncidentStatusNotification { get; set; }
    [Required]
    public bool IsEscalation { get; set; }
    public bool? IsIncompleteAuditNotification { get; set; }
    public bool? IsScheduledSurvey { get; set; }
    public bool? IsCompletedSurvey { get; set; }
    public bool? IsReminderSurvey { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 