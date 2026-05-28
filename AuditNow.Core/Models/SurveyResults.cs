using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SurveyResults : BaseEntity
{
    [Required]
    public int ResultID { get; set; }
    [Required]
    public int ScheduleID { get; set; }
    [Required]
    public int SectionID { get; set; }
    [Required]
    public int GroupID { get; set; }
    [Required]
    public int QuestionID { get; set; }
    public int? OptionID { get; set; }
    [MaxLength(300)]
    public string? ResultValue { get; set; }
    public bool? IsOptional { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
}
 