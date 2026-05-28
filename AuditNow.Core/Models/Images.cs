using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Images
{
    [Key]
    public int ImageID { get; set; }
    [Required]
    public int AccountID { get; set; }
    [Required]
    public int SiteID { get; set; }
    [Required]
    public int LocationID { get; set; }
    [Required]
    [MaxLength(8000)]
    public byte[]? Image { get; set; }
    [Required]
    [MaxLength(50)]
    public string? ImageName { get; set; }
    [Required]
    public DateTime DateCreated { get; set; }
    [Required]
    public DateTime DateUploaded { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 