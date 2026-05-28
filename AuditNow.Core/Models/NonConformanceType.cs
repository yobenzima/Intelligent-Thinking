using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class NonConformanceType
{
    [Key]
    public int NonConformanceTypeID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("NonConformanceType")]
    public string? NonConformanceTypeName { get; set; }
    public int? DefaultPercentageMarkDown { get; set; }
    [Required]
    [MaxLength(9)]
    public string? NonConAbbreviation { get; set; }
    [MaxLength(800)]
    public string? Description { get; set; }
    public bool? RequiresMarkDown { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 