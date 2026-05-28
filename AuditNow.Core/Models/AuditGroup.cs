using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class AuditGroup
{
    [Key]
    public int AuditGroupID { get; set; }
    [Column("AuditGroup")]
    public string? AuditGroupName { get; set; }
    public string? Comments { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}
 