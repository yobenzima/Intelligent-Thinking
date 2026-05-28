using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class QuestionType
{
    [Key]
    public int QuestionTypeID { get; set; }
    [Required]
    [MaxLength(50)]
    [Column("QuestionType")]
    public string? QuestionTypeName { get; set; }
    [Required]
    public bool IsSingleSelect { get; set; }
    [Required]
    public bool IsYesNo { get; set; }
    [Required]
    public bool IsNumeric { get; set; }
    [Required]
    public bool IsText { get; set; }
    [Required]
    public bool IsMultiSelect { get; set; }
    [Required]
    public bool IsTemparatureCapture { get; set; }
    [Required]
    public bool IsMicroCapture { get; set; }
    [Required]
    public bool IsTime { get; set; }
    [Required]
    public bool IsDate { get; set; }
    [MaxLength(8000)]
    public string? Comments { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid ReplID { get; set; }
}
 