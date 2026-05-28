using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditSectionStatusPicture
{
    [Key]
    public int SiteAuditSectionStatusPictureID { get; set; }
    [Required]
    public int SiteAuditID { get; set; }
    [Required]
    public int SectionID { get; set; }
    [Required]
    [MaxLength(200)]
    public string? FileName { get; set; } 
    [MaxLength(400)]
    public string? PictureCaption { get; set; }
    [Required]
    [MaxLength(8000)]
    public string? Picture { get; set; } 
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 