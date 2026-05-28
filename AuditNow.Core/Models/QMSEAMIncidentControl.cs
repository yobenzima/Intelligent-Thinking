using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class QMSEAMIncidentControl : BaseEntity
{
    [Required]
    public int AccountID { get; set; }
    [Required]
    public int SiteID { get; set; }
    [Required]
    public int IncidentID { get; set; }
    public int? WorkRequestID { get; set; }
    public bool? IsSent { get; set; }
    public DateTime? DateSent { get; set; }
    public bool? IsClosed { get; set; }
    public DateTime? DateClosed { get; set; }
}
 