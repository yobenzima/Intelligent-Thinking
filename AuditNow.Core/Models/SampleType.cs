using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class SampleType
{
    [Key]
    public int SampleTypeID { get; set; }
    [Required]
    [MaxLength(50)]
    [Column("SampleType")]
    public string SampleTypeName { get; set; } 
    [Required]
    public int OrderBy { get; set; }
    [MaxLength(8000)]
    public string? Comments { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string Updatedby { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 