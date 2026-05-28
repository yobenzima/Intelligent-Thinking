using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class QMSEAMLog : BaseEntity
{
    [Required]
    public int usn_log { get; set; }
    public DateTime? log_date { get; set; }
    public string? log_result { get; set; }
    public int? number_of_records { get; set; }
    public DateTime? start_time { get; set; }
    public DateTime? end_time { get; set; }
}
 