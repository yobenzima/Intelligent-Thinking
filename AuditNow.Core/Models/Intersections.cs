using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Intersections : BaseEntity
{
    [Required]
    public int ScheduleID { get; set; }
    [MaxLength(50)]
    public string? CompleteBy { get; set; }
    public DateTime? ExpiredDate { get; set; }
}
 