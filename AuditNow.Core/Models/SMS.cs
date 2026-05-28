using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class SMS
{
    [Key]
    public int SMSID { get; set; }
    public int? IncidentID { get; set; }
    public int? ActionID { get; set; }
    [Required]
    [MaxLength(2000)]
    public string? To { get; set; }
    [Required]
    [MaxLength(1000)]
    [Column("SMS")]
    public string? SMSName { get; set; }
    public DateTime? DateCreated { get; set; }
    public DateTime? DateSent { get; set; }
    [Required]
    public bool IsSent { get; set; }
}
 