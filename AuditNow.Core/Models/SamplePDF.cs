using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SamplePDF : BaseEntity
{
    [Required]
    public int SamplePDFID { get; set; }
    public int? SiteAuditID { get; set; }
    public int? SampleGroupSiteID { get; set; }
    [MaxLength(100)]
    public string? PDFFileName { get; set; }
    [MaxLength(8000)]
    public string? PDFFile { get; set; }
    public int? VersionNo { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(25)]
    public string? UpdateBy { get; set; }
    public bool? Active { get; set; }
}
 