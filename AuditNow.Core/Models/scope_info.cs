using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class scope_info : BaseEntity
{
    [Required]
    public int scope_local_id { get; set; }
    [Required]
    public Guid scope_id { get; set; }
    [Required]
    [MaxLength(100)]
    public string sync_scope_name { get; set; } 
    public string? scope_sync_knowledge { get; set; }
    public string? scope_tombstone_cleanup_knowledge { get; set; }
    public string? scope_timestamp { get; set; }
    public Guid? scope_config_id { get; set; }
    [Required]
    public int scope_restore_count { get; set; }
    public string? scope_user_comment { get; set; }
}
 