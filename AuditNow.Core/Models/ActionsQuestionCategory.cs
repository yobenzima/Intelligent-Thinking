using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class ActionsQuestionCategory
{
    [Key]
    public int ActionQuestionCategoryID { get; set; }
    [Required]
    public int QuestionCategoryID { get; set; }
    [Required]
    public int ActionsID { get; set; }
    [Required]
    public bool IsActionMandatory { get; set; }
    [Required]
    public int OrderBy { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(12)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
}
 