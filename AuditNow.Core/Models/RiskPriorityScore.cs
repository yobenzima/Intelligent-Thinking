using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class RiskPriorityScore
{
    [Key]
    public int RiskPriorityScoreID { get; set; }
    [Required]
    public int RiskPriorityTypeID { get; set; }
    [Required]
    public int PriorityID { get; set; }
    [Required]
    public int RiskID { get; set; }
    [Required]
    public int Score { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public DateTime LastUpdated { get; set; }
}
 