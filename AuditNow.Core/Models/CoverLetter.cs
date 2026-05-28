using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class CoverLetter
{
    [Key]
    public int CoverLetterID { get; set; }
    [Required]
    [MaxLength(50)]
    public string? CoverLetterName { get; set; }
    [Required]
    [MaxLength(8000)]
    public string? CoverLetterText { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public DateTime? LastUpdated { get; set; }
    [Required]
    public bool Active { get; set; }
}
 