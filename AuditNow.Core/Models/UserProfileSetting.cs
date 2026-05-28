using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class UserProfileSetting : BaseEntity
{
    [Required]
    public int UserProfileSettingID { get; set; }
    [Required]
    public int UserProfileID { get; set; }
    [Required]
    public int UserSettingID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 