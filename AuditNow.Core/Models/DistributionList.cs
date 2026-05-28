using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class DistributionList
{
    [Key]
    public int DistributionListID { get; set; }
    [Required]
    [MaxLength(200)]
    [Column("DistributionList")]
    public string? DistributionListName { get; set; } 
    [MaxLength(400)]
    public string? Description { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 