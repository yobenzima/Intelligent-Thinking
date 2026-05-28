using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SectionLocation
{
    [Key]
    public int SectionLocationID { get; set; }
    [Required]
    public int SectionID { get; set; }
    [Required]
    public int LocationID { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(12)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 