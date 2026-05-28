using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SurveyGroups
{
    [Key]
    public int SurveyGroupID { get; set; }
    public int? SurveyID { get; set; }
    [Required]
    public int QuestionTypeID { get; set; }
    [Required]
    [MaxLength(150)]
    public string? GroupName { get; set; } 
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public bool isMultipleGroup { get; set; }
}
 