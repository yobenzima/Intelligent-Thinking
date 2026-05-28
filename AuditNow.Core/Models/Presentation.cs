using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Presentation
{
    [Key]
    public int PresentationID { get; set; }
    [Required]
    public int AccountID { get; set; }
    [Required]
    public int Year { get; set; }
    [Required]
    public int Quarter { get; set; }
    [Required]
    [MaxLength(8000)]
    public string? File { get; set; }
    [Required]
    [MaxLength(100)]
    public string? Filename { get; set; }
    [Required]
    public DateTime UploadDate { get; set; }
    [Required]
    public bool Active { get; set; }
}
 