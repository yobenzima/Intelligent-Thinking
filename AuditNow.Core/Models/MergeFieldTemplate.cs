using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class MergeFieldTemplate
{
    [Key]
    public int MergeFieldTemplateID { get; set; }
    [Required]
    public int MergeFieldID { get; set; }
    public int? TemplateTypeID { get; set; }
    public int? CoverLetterID { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(12)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
}
 