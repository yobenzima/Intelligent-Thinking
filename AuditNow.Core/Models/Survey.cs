using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Survey
{
    [Key]
    public int SurveyID { get; set; }
    [Required]
    [MaxLength(75)]
    public string? SurveyTitle { get; set; } 
    [Required]
    [MaxLength(120)]
    public string? Message { get; set; } 
    [MaxLength(200)]
    public string? CompletedText { get; set; }
    [MaxLength(200)]
    public string? ExpiredText { get; set; }
    [MaxLength(8000)]
    public string? Image { get; set; }
    [Required]
    public bool AllowComments { get; set; }
    [Required]
    public bool CommentsMandatory { get; set; }
    public bool? IsAdhoc { get; set; }
    public bool? IsSelectDate { get; set; }
    public bool? IsShowSite { get; set; }
    public bool? IsReload { get; set; }
    [Required]
    public bool SendCompletedEmail { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    public string? WelcomeText { get; set; }
    [MaxLength(500)]
    public string? CustomEmailSubject { get; set; }
    public string? CustomEmailTemplate { get; set; }
}
 