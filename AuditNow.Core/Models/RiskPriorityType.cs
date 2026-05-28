using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class RiskPriorityType
{
    [Key]
    public int RiskPriorityTypeID { get; set; }
    [Required]
    [MaxLength(100)]
    public string? RiskPriority { get; set; }
    [MaxLength(8000)]
    public string? Description { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 