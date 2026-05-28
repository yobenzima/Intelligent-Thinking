using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SurveyQuestionGroups : BaseEntity
{
    [Required]
    public int SurveyQuestionGroupID { get; set; }
    [Required]
    public int SurveyGroupID { get; set; }
    [Required]
    public int SurveyQuestionID { get; set; }
    [Required]
    public bool IsCombo { get; set; }
    [Required]
    public bool IsOptional { get; set; }
    [Required]
    public int GroupOrder { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    public bool? IsRestrictedValue { get; set; }
    public int? MinValue { get; set; }
    public int? MaxValue { get; set; }
}
 