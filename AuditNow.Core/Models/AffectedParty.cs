using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class AffectedParty
{
    [Key]
    public int AffectedPartyID { get; set; }
    [Column("AffectedParty")]
    public string? AffectedPartyName { get; set; } 
    public string? Comments { get; set; }
    public string? UpdatedBy { get; set; } 
    public DateTime LastUpdated { get; set; }
    public bool Active { get; set; }
}
 