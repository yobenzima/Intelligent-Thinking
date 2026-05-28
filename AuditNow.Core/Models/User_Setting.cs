using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class User_Setting : BaseEntity
{
    [Required]
    public int UserSettingID { get; set; }
    [Required]
    [MaxLength(100)]
    public string UserSetting { get; set; } 
    [MaxLength(500)]
    public string? Description { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 