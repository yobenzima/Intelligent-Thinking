using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class UserMessage : BaseEntity
{
    [Required]
    public int UserMessageID { get; set; }
    [Required]
    public int UserID { get; set; }
    [Required]
    public int MessageID { get; set; }
    [Required]
    public bool MessageRead { get; set; }
    public DateTime? DateRead { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(12)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 