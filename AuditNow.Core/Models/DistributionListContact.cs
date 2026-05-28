using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class DistributionListContact
{
    [Key]
    public int DistributionListContactID { get; set; }
    [Required]
    public int DistributionListID { get; set; }
    public int? ContactID { get; set; }
    public int? UserID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 