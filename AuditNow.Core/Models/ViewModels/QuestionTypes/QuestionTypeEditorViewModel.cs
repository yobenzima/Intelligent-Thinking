using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.QuestionTypes;

public class QuestionTypeEditorViewModel
{
    public EditorMode Mode { get; init; }
    public QuestionTypeResponse? Response { get; init; }
    public CreateQuestionTypeRequest? CreateRequest { get; init; }
    public UpdateQuestionTypeRequest? UpdateRequest { get; init; }

    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public int QuestionTypeID => Response?.QuestionTypeID ?? UpdateRequest?.QuestionTypeID ?? 0;
    public string QuestionTypeName => Response?.QuestionTypeName ?? UpdateRequest?.QuestionTypeName ?? CreateRequest?.QuestionTypeName ?? string.Empty;
    public bool IsSingleSelect => Response?.IsSingleSelect ?? UpdateRequest?.IsSingleSelect ?? CreateRequest?.IsSingleSelect ?? false;
    public bool IsYesNo => Response?.IsYesNo ?? UpdateRequest?.IsYesNo ?? CreateRequest?.IsYesNo ?? false;
    public bool IsNumeric => Response?.IsNumeric ?? UpdateRequest?.IsNumeric ?? CreateRequest?.IsNumeric ?? false;
    public bool IsText => Response?.IsText ?? UpdateRequest?.IsText ?? CreateRequest?.IsText ?? false;
    public bool IsMultiSelect => Response?.IsMultiSelect ?? UpdateRequest?.IsMultiSelect ?? CreateRequest?.IsMultiSelect ?? false;
    public bool IsTemparatureCapture => Response?.IsTemparatureCapture ?? UpdateRequest?.IsTemparatureCapture ?? CreateRequest?.IsTemparatureCapture ?? false;
    public bool IsMicroCapture => Response?.IsMicroCapture ?? UpdateRequest?.IsMicroCapture ?? CreateRequest?.IsMicroCapture ?? false;
    public bool IsTime => Response?.IsTime ?? UpdateRequest?.IsTime ?? CreateRequest?.IsTime ?? false;
    public bool IsDate => Response?.IsDate ?? UpdateRequest?.IsDate ?? CreateRequest?.IsDate ?? false;
    public string? Comments => Response?.Comments ?? UpdateRequest?.Comments ?? CreateRequest?.Comments;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;

    public static QuestionTypeEditorViewModel ForView(QuestionTypeResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static QuestionTypeEditorViewModel ForEdit(QuestionTypeResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateQuestionTypeRequest
            {
                QuestionTypeID = response.QuestionTypeID,
                QuestionTypeName = response.QuestionTypeName,
                IsSingleSelect = response.IsSingleSelect,
                IsYesNo = response.IsYesNo,
                IsNumeric = response.IsNumeric,
                IsText = response.IsText,
                IsMultiSelect = response.IsMultiSelect,
                IsTemparatureCapture = response.IsTemparatureCapture,
                IsMicroCapture = response.IsMicroCapture,
                IsTime = response.IsTime,
                IsDate = response.IsDate,
                Comments = response.Comments,
                Active = response.Active
            }
        };

    public static QuestionTypeEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateQuestionTypeRequest() };
}
