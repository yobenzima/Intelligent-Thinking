using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.CoverLetters;

/// <summary>
/// Wrapper ViewModel for the cover letter editor partial view
/// </summary>
public class CoverLetterEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public CoverLetterResponse? Response { get; init; }
    
    // For Create mode
    public CreateCoverLetterRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateCoverLetterRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int CoverLetterID => Response?.CoverLetterID ?? UpdateRequest?.CoverLetterID ?? 0;
    public string CoverLetterName => Response?.CoverLetterName ?? UpdateRequest?.CoverLetterName ?? CreateRequest?.CoverLetterName ?? string.Empty;
    public string CoverLetterText => Response?.CoverLetterText ?? UpdateRequest?.CoverLetterText ?? CreateRequest?.CoverLetterText ?? string.Empty;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    // Factory methods for clean instantiation
    public static CoverLetterEditorViewModel ForView(CoverLetterResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static CoverLetterEditorViewModel ForEdit(CoverLetterResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateCoverLetterRequest
            {
                CoverLetterID = response.CoverLetterID,
                CoverLetterName = response.CoverLetterName,
                CoverLetterText = response.CoverLetterText,
                Active = response.Active
            }
        };
    
    public static CoverLetterEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateCoverLetterRequest()
        };
}