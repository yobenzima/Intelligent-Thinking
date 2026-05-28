using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class SampleGroup
{
    [Key]
    public int SampleGroupID { get; set; }
    public int? SampleID { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("SampleGroup")]
    public string? SampleGroupName { get; set; }
    [MaxLength(8000)]
    public string? Comments { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 