using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SurveyOptions : BaseEntity
{
    [Required]
    public int SurveyOptionID { get; set; }
    [Required]
    public int SurveyGroupID { get; set; }
    [Required]
    [MaxLength(100)]
    public string Option { get; set; } 
    [Required]
    public int Score { get; set; }
    public int? OptionOrder { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(75)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 