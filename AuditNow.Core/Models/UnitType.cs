using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class UnitType 
{
    [Key]
    [Required]
    public int UnitTypeID { get; set; }
    [Required]
    [MaxLength(50)]
    [Column("UnitType")]
    public string UnitTypeName { get; set; } = string.Empty;
    [Required]
    [MaxLength(12)]
    public string SymbolForScreen { get; set; } = string.Empty;
    [MaxLength(8000)]
    public string? Comments { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } = string.Empty;
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 