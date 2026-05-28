using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class AccountGroup
{
    [Key]
    public int AccountGroupID { get; set; }
    [Required]
    [MaxLength(50)]
    [Column("AccountGroup")]
    public string? AccountGroupName { get; set; } 
    [MaxLength(8000)]
    public string? Comments { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 