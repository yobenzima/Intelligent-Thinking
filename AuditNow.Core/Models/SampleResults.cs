using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SampleResults
{
    [Key]
    public int SampleResultID { get; set; }
    public int? SampleGroupSiteID { get; set; }
    public int? SiteAuditID { get; set; }
    [Required]
    public int SampleID { get; set; }
    [Required]
    public int SubSampleID { get; set; }
    [Required]
    public int SampleOptionID { get; set; }
    public int? NonConformanceTypeID { get; set; }
    [Required]
    public int Result { get; set; }
    [MaxLength(300)]
    public string? Comment { get; set; }
    [MaxLength(300)]
    public string? LabComment { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
}
 