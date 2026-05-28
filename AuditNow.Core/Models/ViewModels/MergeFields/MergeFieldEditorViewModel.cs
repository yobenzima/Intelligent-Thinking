using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.MergeFields;

/// <summary>
/// Wrapper ViewModel for the merge field editor partial view
/// </summary>
public class MergeFieldEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public MergeFieldResponse? Response { get; init; }
    
    // For Create mode
    public CreateMergeFieldRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateMergeFieldRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int MergeFieldID => Response?.MergeFieldID ?? UpdateRequest?.MergeFieldID ?? 0;
    public string MergeFieldName => Response?.MergeFieldName ?? UpdateRequest?.MergeFieldName ?? CreateRequest?.MergeFieldName ?? string.Empty;
    public string Table => Response?.Table ?? UpdateRequest?.Table ?? CreateRequest?.Table ?? string.Empty;
    public string Field => Response?.Field ?? UpdateRequest?.Field ?? CreateRequest?.Field ?? string.Empty;
    public string? Query => Response?.Query ?? UpdateRequest?.Query ?? CreateRequest?.Query;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    
    // Factory methods for clean instantiation
    public static MergeFieldEditorViewModel ForView(MergeFieldResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static MergeFieldEditorViewModel ForEdit(MergeFieldResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateMergeFieldRequest
            {
                MergeFieldID = response.MergeFieldID,
                MergeFieldName = response.MergeFieldName,
                Table = response.Table,
                Field = response.Field,
                Query = response.Query,
                Active = response.Active
            }
        };
    
    public static MergeFieldEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateMergeFieldRequest()
        };
}