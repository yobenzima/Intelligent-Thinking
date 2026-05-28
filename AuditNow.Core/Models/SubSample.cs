using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SubSample : BaseEntity
{
    [Required]
    public int SubSampleID { get; set; }
    [Required]
    public int SampleID { get; set; }
    [Required]
    [MaxLength(100)]
    public string SubSampleName { get; set; } 
    [Required]
    public int UnitTypeID { get; set; }
    [Required]
    public int OrderBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 