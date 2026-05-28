using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteContact : BaseEntity
{
    [Required]
    public int SiteContactID { get; set; }
    [Required]
    public int SiteID { get; set; }
    public int? ContactID { get; set; }
    public int? UserID { get; set; }
    [Required]
    public bool IsSiteMainContact { get; set; }
    public bool? IsSiteResponsibleUser { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(12)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 