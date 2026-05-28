using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteFTP : BaseEntity
{
    [Required]
    public int SiteFTPID { get; set; }
    [Required]
    public int FTPID { get; set; }
    [Required]
    public int SiteID { get; set; }
    [MaxLength(50)]
    public string? FolderName { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 