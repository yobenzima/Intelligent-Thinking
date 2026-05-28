using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SampleOptions
{
    [Key]
    public int SampleOptionID { get; set; }
    [Required]
    public int SubSampleID { get; set; }
    [Required]
    public int StartRange { get; set; }
    [Required]
    public int FinishRange { get; set; }
    [Required]
    public int Score { get; set; }
    public int? NonConformanceTypeID { get; set; }
    public int? LogIncident { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(100)]
    public string UpdatedBy { get; set; } 
    public bool? Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 