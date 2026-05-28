using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Product
{
    [Required]
    public int ProductID { get; set; }
    [Required]
    public int ProductGroupID { get; set; }
    [MaxLength(50)]
    [Column("Product")]
    public string? ProductName { get; set; }
    [MaxLength(8000)]
    public string? Description { get; set; }
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    public DateTime? LastUpdated { get; set; }
    public bool? Active { get; set; }
}
 