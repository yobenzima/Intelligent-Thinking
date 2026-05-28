using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class ActionRootCause
{
    [Key]
    public int ActionRootCauseID { get; set; }
    [Required]
    public int ActionID { get; set; }
    [Required]
    public int RootCauseID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}
 