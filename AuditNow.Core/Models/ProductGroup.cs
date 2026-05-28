using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class ProductGroup
{
    [Key]
    public int ProductGroupID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("ProductGroup")]
    public string ProductGroupName { get; set; } 
    [MaxLength(8000)]
    public string? Description { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 