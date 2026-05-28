using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Email : BaseEntity
{
    [Required]
    public int EmailID { get; set; }
    public int? SiteAuditPDFID { get; set; }
    public int? IncidentID { get; set; }
    public int? ActionID { get; set; }
    [Required]
    [MaxLength(125)]
    public string From { get; set; } 
    [Required]
    [MaxLength(200)]
    public string To { get; set; } 
    [MaxLength(8000)]
    public string? CC { get; set; }
    [Required]
    [MaxLength(125)]
    public string Subject { get; set; } 
    [Required]
    [MaxLength(8000)]
    public string Body { get; set; } 
    public DateTime? DateCreated { get; set; }
    public DateTime? DateSent { get; set; }
    [Required]
    public bool IsSent { get; set; }
}
 