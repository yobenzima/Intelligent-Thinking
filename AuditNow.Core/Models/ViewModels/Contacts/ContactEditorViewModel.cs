using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Contacts;

/// <summary>
/// Wrapper ViewModel for the contact editor partial view
/// </summary>
public class ContactEditorViewModel
{
    public EditorMode Mode { get; init; }
    
    // For View and Edit modes
    public ContactResponse? Response { get; init; }
    
    // For Create mode
    public CreateContactRequest? CreateRequest { get; init; }
    
    // For Edit mode
    public UpdateContactRequest? UpdateRequest { get; init; }
    
    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;
    
    public int ContactID => Response?.ContactID ?? UpdateRequest?.ContactID ?? 0;
    public string Salutation => Response?.Salutation ?? UpdateRequest?.Salutation ?? CreateRequest?.Salutation ?? string.Empty;
    public string FirstName => Response?.FirstName ?? UpdateRequest?.FirstName ?? CreateRequest?.FirstName ?? string.Empty;
    public string Lastname => Response?.Lastname ?? UpdateRequest?.Lastname ?? CreateRequest?.Lastname ?? string.Empty;
    public string JobTitle => Response?.JobTitle ?? UpdateRequest?.JobTitle ?? CreateRequest?.JobTitle ?? string.Empty;
    public int? ResponsiblePersonID => Response?.ResponsiblePersonID ?? UpdateRequest?.ResponsiblePersonID ?? CreateRequest?.ResponsiblePersonID;
    public string? Email => Response?.Email ?? UpdateRequest?.Email ?? CreateRequest?.Email;
    public bool AddressSameAsSite => Response?.AddressSameAsSite ?? UpdateRequest?.AddressSameAsSite ?? CreateRequest?.AddressSameAsSite ?? false;
    public string Address1 => Response?.Address1 ?? UpdateRequest?.Address1 ?? CreateRequest?.Address1 ?? string.Empty;
    public string Address2 => Response?.Address2 ?? UpdateRequest?.Address2 ?? CreateRequest?.Address2 ?? string.Empty;
    public string? Address3 => Response?.Address3 ?? UpdateRequest?.Address3 ?? CreateRequest?.Address3;
    public string? Address4 => Response?.Address4 ?? UpdateRequest?.Address4 ?? CreateRequest?.Address4;
    public string? PostCode => Response?.PostCode ?? UpdateRequest?.PostCode ?? CreateRequest?.PostCode;
    public string Tel => Response?.Tel ?? UpdateRequest?.Tel ?? CreateRequest?.Tel ?? string.Empty;
    public string? Fax => Response?.Fax ?? UpdateRequest?.Fax ?? CreateRequest?.Fax;
    public string? Mobile => Response?.Mobile ?? UpdateRequest?.Mobile ?? CreateRequest?.Mobile;
    public string? Password => Response?.Password ?? UpdateRequest?.Password ?? CreateRequest?.Password;
    public bool? AllowTakeAction => Response?.AllowTakeAction ?? UpdateRequest?.AllowTakeAction ?? CreateRequest?.AllowTakeAction;
    public bool? AllowNewIncident => Response?.AllowNewIncident ?? UpdateRequest?.AllowNewIncident ?? CreateRequest?.AllowNewIncident;
    public bool SendEmail => Response?.SendEmail ?? UpdateRequest?.SendEmail ?? CreateRequest?.SendEmail ?? false;
    public bool SendSMS => Response?.SendSMS ?? UpdateRequest?.SendSMS ?? CreateRequest?.SendSMS ?? false;
    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? true;
    public int? ReportPermissionID => Response?.ReportPermissionID ?? UpdateRequest?.ReportPermissionID ?? CreateRequest?.ReportPermissionID;
    public bool? IsPasswordChanged => Response?.IsPasswordChanged ?? UpdateRequest?.IsPasswordChanged;
    public DateTime? LastUpdated => Response?.LastUpdated;
    public string? UpdatedBy => Response?.UpdatedBy;
    public Guid? ReplID => Response?.ReplID;
    
    // Factory methods for clean instantiation
    public static ContactEditorViewModel ForView(ContactResponse response) =>
        new() { Mode = EditorMode.View, Response = response };
    
    public static ContactEditorViewModel ForEdit(ContactResponse response) =>
        new() 
        { 
            Mode = EditorMode.Edit, 
            Response = response,
            UpdateRequest = new UpdateContactRequest
            {
                ContactID = response.ContactID,
                Salutation = response.Salutation,
                FirstName = response.FirstName,
                Lastname = response.Lastname,
                JobTitle = response.JobTitle,
                ResponsiblePersonID = response.ResponsiblePersonID,
                Email = response.Email,
                AddressSameAsSite = response.AddressSameAsSite,
                Address1 = response.Address1,
                Address2 = response.Address2,
                Address3 = response.Address3,
                Address4 = response.Address4,
                PostCode = response.PostCode,
                Tel = response.Tel,
                Fax = response.Fax,
                Mobile = response.Mobile,
                Password = response.Password,
                AllowTakeAction = response.AllowTakeAction,
                AllowNewIncident = response.AllowNewIncident,
                SendEmail = response.SendEmail,
                SendSMS = response.SendSMS,
                Active = response.Active,
                ReportPermissionID = response.ReportPermissionID,
                IsPasswordChanged = response.IsPasswordChanged
            }
        };
    
    public static ContactEditorViewModel ForCreate() =>
        new() 
        { 
            Mode = EditorMode.Create,
            CreateRequest = new CreateContactRequest()
        };
}
