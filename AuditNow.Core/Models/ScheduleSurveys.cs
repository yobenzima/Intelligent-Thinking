using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class ScheduleSurveys
{
    [Key]
    public int ScheduleID { get; set; }
    [Required]
    public int SurveyID { get; set; }
    public int? AccountID { get; set; }
    public int? SiteID { get; set; }
    public int? UserID { get; set; }
    public int? ContactID { get; set; }
    public int? StaffID { get; set; }
    public int? DepartmentID { get; set; }
    [Required]
    public bool IsComplete { get; set; }
    [Required]
    public bool IsExpired { get; set; }
    [Required]
    [MaxLength(200)]
    public string SurveyLink { get; set; } 
    [Required]
    [MaxLength(25)]
    public string ReferenceNo { get; set; } 
    public DateTime? ScheduledDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public DateTime? LastNotifiedDate { get; set; }
    public DateTime? ExpiredDate { get; set; }
    [MaxLength(3000)]
    public string? Comments { get; set; }
    public bool? IsAdhoc { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 