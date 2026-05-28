using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.MergeFields;

/// <summary>
/// Wrapper ViewModel for the merge field template editor partial view
/// </summary>
public class MergeFieldTemplateEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public MergeFieldTemplateResponse? Response { get; init; }
    
    // For Create mode
    public CreateMergeFieldTemplateRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateMergeFieldTemplateRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int MergeFieldTemplateID => Response?.MergeFieldTemplateID ?? UpdateRequest?.MergeFieldTemplateID ?? 0;
    public int MergeFieldID => Response?.MergeFieldID ?? UpdateRequest?.MergeFieldID ?? CreateRequest?.MergeFieldID ?? 0;
    public int? TemplateTypeID => Response?.TemplateTypeID ?? UpdateRequest?.TemplateTypeID ?? CreateRequest?.TemplateTypeID;
    public int? CoverLetterID => Response?.CoverLetterID ?? UpdateRequest?.CoverLetterID ?? CreateRequest?.CoverLetterID;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    // Factory methods for clean instantiation
    public static MergeFieldTemplateEditorViewModel ForView(MergeFieldTemplateResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static MergeFieldTemplateEditorViewModel ForEdit(MergeFieldTemplateResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateMergeFieldTemplateRequest
            {
                MergeFieldTemplateID = response.MergeFieldTemplateID,
                MergeFieldID = response.MergeFieldID,
                TemplateTypeID = response.TemplateTypeID,
                CoverLetterID = response.CoverLetterID,
                Active = response.Active
            }
        };
    
    public static MergeFieldTemplateEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateMergeFieldTemplateRequest()
        };
}