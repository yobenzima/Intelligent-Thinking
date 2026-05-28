using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Frequencies;

/// <summary>
/// Wrapper ViewModel for the frequency editor partial view
/// </summary>
public class FrequencyEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    public FrequencyResponse? Response { get; init; }
    public CreateFrequencyRequest? CreateRequest { get; init; }
    public UpdateFrequencyRequest? UpdateRequest { get; init; }
    
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int FrequencyID => Response?.FrequencyID ?? UpdateRequest?.FrequencyID ?? 0;
    public string FrequencyName => Response?.FrequencyName ?? UpdateRequest?.FrequencyName ?? CreateRequest?.FrequencyName ?? string.Empty;
    public int OrderBy => Response?.OrderBy ?? UpdateRequest?.OrderBy ?? CreateRequest?.OrderBy ?? 0;
    public bool IsOnceOff => Response?.IsOnceOff ?? UpdateRequest?.IsOnceOff ?? CreateRequest?.IsOnceOff ?? false;
    public bool IsDaily => Response?.IsDaily ?? UpdateRequest?.IsDaily ?? CreateRequest?.IsDaily ?? false;
    public bool IsWeekly => Response?.IsWeekly ?? UpdateRequest?.IsWeekly ?? CreateRequest?.IsWeekly ?? false;
    public bool IsFortnightly => Response?.IsFortnightly ?? UpdateRequest?.IsFortnightly ?? CreateRequest?.IsFortnightly ?? false;
    public bool IsMonthly => Response?.IsMonthly ?? UpdateRequest?.IsMonthly ?? CreateRequest?.IsMonthly ?? false;
    public bool IsBiMonthly => Response?.IsBiMonthly ?? UpdateRequest?.IsBiMonthly ?? CreateRequest?.IsBiMonthly ?? false;
    public bool IsQuarterly => Response?.IsQuarterly ?? UpdateRequest?.IsQuarterly ?? CreateRequest?.IsQuarterly ?? false;
    public bool IsSixMonthly => Response?.IsSixMonthly ?? UpdateRequest?.IsSixMonthly ?? CreateRequest?.IsSixMonthly ?? false;
    public bool IsAnnual => Response?.IsAnnual ?? UpdateRequest?.IsAnnual ?? CreateRequest?.IsAnnual ?? false;
    public bool IsAdhoc => Response?.IsAdhoc ?? UpdateRequest?.IsAdhoc ?? CreateRequest?.IsAdhoc ?? false;
    public bool IsShift => Response?.IsShift ?? UpdateRequest?.IsShift ?? CreateRequest?.IsShift ?? false;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    
    public static FrequencyEditorViewModel ForView(FrequencyResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static FrequencyEditorViewModel ForEdit(FrequencyResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateFrequencyRequest
            {
                FrequencyID = response.FrequencyID,
                FrequencyName = response.FrequencyName,
                OrderBy = response.OrderBy,
                IsOnceOff = response.IsOnceOff,
                IsDaily = response.IsDaily,
                IsWeekly = response.IsWeekly,
                IsFortnightly = response.IsFortnightly,
                IsMonthly = response.IsMonthly,
                IsBiMonthly = response.IsBiMonthly,
                IsQuarterly = response.IsQuarterly,
                IsSixMonthly = response.IsSixMonthly,
                IsAnnual = response.IsAnnual,
                IsAdhoc = response.IsAdhoc,
                IsShift = response.IsShift
            }
        };
    
    public static FrequencyEditorViewModel ForCreate() =>
        new() { Mode = EditorMode.Create, CreateRequest = new CreateFrequencyRequest() };
}
