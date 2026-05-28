namespace AuditNow.Core.Models.ViewModels.QuestionTypes;

public record QuestionTypeResponse
{
    public int QuestionTypeID { get; init; }
    public string QuestionTypeName { get; init; } = string.Empty;
    public bool IsSingleSelect { get; init; }
    public bool IsYesNo { get; init; }
    public bool IsNumeric { get; init; }
    public bool IsText { get; init; }
    public bool IsMultiSelect { get; init; }
    public bool IsTemparatureCapture { get; init; }
    public bool IsMicroCapture { get; init; }
    public bool IsTime { get; init; }
    public bool IsDate { get; init; }
    public string? Comments { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
}
