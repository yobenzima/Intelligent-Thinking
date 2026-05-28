using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class QMSEAMAssets : BaseEntity
{
    [Required]
    public int AccountID { get; set; }
    [Required]
    public int SiteID { get; set; }
    [Required]
    [MaxLength(150)]
    public string AssetNumber { get; set; } 
    public int? AssetID { get; set; }
}
 