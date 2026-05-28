using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SiteAuditSubSectionStatusPicture_Tracking : BaseEntity
{
    [Required]
    public int SiteAuditSubSectionStatusPictureID { get; set; }
    public int? update_scope_local_id { get; set; }
    public int? scope_update_peer_key { get; set; }
    public long? scope_update_peer_timestamp { get; set; }
    [Required]
    public int local_update_peer_key { get; set; }
    [Required]
    public string local_update_peer_timestamp { get; set; } 
    public int? create_scope_local_id { get; set; }
    public int? scope_create_peer_key { get; set; }
    public long? scope_create_peer_timestamp { get; set; }
    [Required]
    public int local_create_peer_key { get; set; }
    [Required]
    public long local_create_peer_timestamp { get; set; }
    [Required]
    public int sync_row_is_tombstone { get; set; }
    public long? restore_timestamp { get; set; }
    public DateTime? last_change_datetime { get; set; }
    public int? SiteAuditID { get; set; }
}
 