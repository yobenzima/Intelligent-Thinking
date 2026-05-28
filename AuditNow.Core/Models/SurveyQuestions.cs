using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SurveyQuestions : BaseEntity
{
    [Required]
    public int SurveyQuestionID { get; set; }
    [Required]
    [MaxLength(200)]
    public string Question { get; set; } 
    [Required]
    public int SurveySectionID { get; set; }
    public int? QuestionCategory { get; set; }
    [Required]
    [MaxLength(30)]
    public string QuestionNumber { get; set; } 
    [Required]
    public int QuestionOrder { get; set; }
    [Required]
    public bool AllowComments { get; set; }
    [Required]
    public bool CommentsMandatory { get; set; }
    public bool? IsOptional { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 