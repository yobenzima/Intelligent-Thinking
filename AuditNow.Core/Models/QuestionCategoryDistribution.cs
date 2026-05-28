using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class QuestionCategoryDistribution
{
    [Key]
    public int QuestionCategoryDistributionID { get; set; }
    [Required]
    public int QuestionCategoryID { get; set; }
    [Required]
    public int DistributionListID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 