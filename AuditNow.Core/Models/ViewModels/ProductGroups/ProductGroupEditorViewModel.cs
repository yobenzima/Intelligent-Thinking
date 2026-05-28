using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.ProductGroups;

/// <summary>
/// Wrapper ViewModel for the product group editor partial view
/// </summary>
public class ProductGroupEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public ProductGroupResponse? Response { get; init; }
    public CreateProductGroupRequest? CreateRequest { get; init; }
    public UpdateProductGroupRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int ProductGroupID => Response?.ProductGroupID ?? UpdateRequest?.ProductGroupID ?? 0;
    public string ProductGroupName => Response?.ProductGroupName ?? UpdateRequest?.ProductGroupName ?? CreateRequest?.ProductGroupName ?? string.Empty;
    public string? Description => Response?.Description ?? UpdateRequest?.Description ?? CreateRequest?.Description;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static ProductGroupEditorViewModel ForView(ProductGroupResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static ProductGroupEditorViewModel ForEdit(ProductGroupResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateProductGroupRequest
            {
                ProductGroupID = response.ProductGroupID,
                ProductGroupName = response.ProductGroupName,
                Description = response.Description,
                Active = response.Active
            }
        };
    
    public static ProductGroupEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateProductGroupRequest() };
}
