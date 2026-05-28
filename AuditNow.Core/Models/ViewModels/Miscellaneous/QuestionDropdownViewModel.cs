namespace AuditNow.Core.Models.ViewModels.Miscellaneous;

public class QuestionDropdownViewModel
{
    public int QuestionID { get; set; }
    public string? QuestionNumber { get; set; }
    public string Question { get; set; } = string.Empty;
    public int? ParentQuestionID { get; set; }
    public int? LinkedQuestionID { get; set; }
    public bool Active { get; set; }
}
