using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Component
{
    [Key]
    public int ComponentID { get; set; }
    [Required]
    [MaxLength(50)]
    [Column("Component")]
    public string? ComponentName { get; set; }
    [MaxLength(100)]
    public string? Description { get; set; }
    [Required]
    public int ProductID { get; set; }
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 