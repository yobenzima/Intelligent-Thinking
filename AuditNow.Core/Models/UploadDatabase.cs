using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class UploadDatabase : BaseEntity
{
    [Required]
    public int UploadID { get; set; }
    [Required]
    public int HandheldID { get; set; }
    [Required]
    [MaxLength(8000)]
    public string Database { get; set; } 
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 