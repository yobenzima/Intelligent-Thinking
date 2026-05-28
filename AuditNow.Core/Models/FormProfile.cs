using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class FormProfile
{
    [Key]
    public int FormProfileID { get; set; }
    [Required]
    public int FormID { get; set; }
    [Required]
    public int ProfileID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
}
 