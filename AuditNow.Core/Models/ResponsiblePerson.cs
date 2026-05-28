using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class ResponsiblePerson
{
    [Key]
    public int ResponsiblePersonID { get; set; }
    [Required]
    [MaxLength(50)]
    [Column("ResponsiblePerson")]
    public string? ResponsiblePersonName { get; set; }
    [MaxLength(8000)]
    public string? Comments { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 