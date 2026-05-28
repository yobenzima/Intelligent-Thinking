using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AuditRefusal
{
    [Key]
    public int AuditRefusalID { get; set; }
    [Required]
    public int SiteAuditID { get; set; }
    public int? ContactID { get; set; }
    public int? UserID { get; set; }
    [Required]
    public bool IsRefusal { get; set; }
    public bool? IsSignOff { get; set; }
    public bool? IsRepresentative { get; set; }
    [MaxLength(200)]
    public string? SignOffName { get; set; }
    public DateTime? DateOfRefusal { get; set; }
    [MaxLength(8000)]
    public string? ReasonForRefusal { get; set; }
    [MaxLength(8000)]
    public string? Signature { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    public bool? Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 