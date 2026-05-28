using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class HandheldProfile
{
    [Key]
    public int HandheldProfileID { get; set; }
    [Required]
    [MaxLength(200)]
    [Column("HandheldProfile")]
    public string? HandheldProfileName { get; set; } 
    [MaxLength(500)]
    public string? Description { get; set; }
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
 