using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SurveySectionStatus : BaseEntity
{
    [Required]
    public int SurveySectionStatusID { get; set; }
    [Required]
    public int SurveyScheduleID { get; set; }
    [Required]
    public int SurveySectionID { get; set; }
    [MaxLength(300)]
    public string? Comments { get; set; }
    [Required]
    public bool IsComplete { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 