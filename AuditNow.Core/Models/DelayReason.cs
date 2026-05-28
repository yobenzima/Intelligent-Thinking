using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class DelayReason
{
    [Key]
    public int DelayReasonID { get; set; }
    [Required]
    [MaxLength(300)]
    [Column("DelayReason")]
    public string? DelayReasonName { get; set; }
    [MaxLength(1000)]
    public string? Description { get; set; }
    public bool? IsOther { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
}
 