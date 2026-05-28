using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Messages
{
    [Key]
    public int MessageID { get; set; }
    [Required]
    [MaxLength(100)]
    public string? Subject { get; set; } 
    [Required]
    [MaxLength(8000)]
    public string? Message { get; set; } 
    [Required]
    public DateTime MessageDate { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 