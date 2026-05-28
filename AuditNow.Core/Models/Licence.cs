using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Licence : BaseEntity
{
    [Required]
    public int LicenceID { get; set; }
    [Required]
    [MaxLength(50)]
    public string LicenceKey { get; set; } 
    [MaxLength(50)]
    public string? ActivationCode { get; set; }
    public bool? IsActivated { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 