using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class HandheldUser
{
    [Key]
    public int HandheldUserID { get; set; }
    [Required]
    public int HandheldID { get; set; }
    [Required]
    public int UserID { get; set; }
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
 