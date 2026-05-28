using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Status
{
    [Key]
    public int StatusID { get; set; }
    [Required]
    [MaxLength(30)]
    [Column("Status")]
    public string? StatusName { get; set; }
    [Required]
    [MaxLength(20)]
    public string? Colour { get; set; }
    [Required]
    public bool IsOpen { get; set; }
    [Required]
    public bool IsClosed { get; set; }
    [Required]
    public bool IsPendingClosure { get; set; }
    [MaxLength(8000)]
    public string? Comments { get; set; }
    [Required]
    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 