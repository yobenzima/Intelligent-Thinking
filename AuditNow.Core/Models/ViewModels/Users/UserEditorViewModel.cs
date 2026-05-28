using AuditNow.Core.Common;

namespace AuditNow.Core.Models.ViewModels.Users;

/// <summary>
/// Wrapper ViewModel for the user editor partial view
/// </summary>
public class UserEditorViewModel
{
    public EditorMode Mode { get; init; }

    // For View and Edit modes
    public UserResponse? Response { get; init; }

    // For Create mode
    public CreateUserRequest? CreateRequest { get; init; }

    // For Edit mode
    public UpdateUserRequest? UpdateRequest { get; init; }

    // Convenience properties
    public bool IsViewMode => Mode == EditorMode.View;
    public bool IsEditMode => Mode == EditorMode.Edit;
    public bool IsCreateMode => Mode == EditorMode.Create;

    public int UserID => Response?.UserID
    ?? UpdateRequest?.UserID
    ?? 0;

    public string UserName => Response?.UserName
        ?? UpdateRequest?.UserName
        ?? CreateRequest?.UserName
        ?? string.Empty;

    public string Salutation => Response?.Salutation
        ?? UpdateRequest?.Salutation
        ?? CreateRequest?.Salutation
        ?? string.Empty;
    public string FirstName => Response?.FirstName
        ?? UpdateRequest?.FirstName
        ?? CreateRequest?.FirstName
        ?? string.Empty;

    public string LastName => Response?.LastName
        ?? UpdateRequest?.LastName
        ?? CreateRequest?.LastName
        ?? string.Empty;

    public string Password => Response?.Password
    ?? UpdateRequest?.Password
    ?? CreateRequest?.Password
    ?? string.Empty;

    public string ConfirmPassword => Response?.ConfirmPassword
        ?? UpdateRequest?.ConfirmPassword
        ?? CreateRequest?.ConfirmPassword
        ?? string.Empty;

    public string Hint => Response?.Hint
        ?? UpdateRequest?.Hint
        ?? CreateRequest?.Hint
        ?? string.Empty;

    public int? ResponsiblePersonID => Response?.ResponsiblePersonID
        ?? UpdateRequest?.ResponsiblePersonID
        ?? CreateRequest?.ResponsiblePersonID;

    public string Email => Response?.Email
        ?? UpdateRequest?.Email
        ?? CreateRequest?.Email
        ?? string.Empty;
    public string Telephone => Response?.Telephone
    ?? UpdateRequest?.Telephone
    ?? CreateRequest?.Telephone
    ?? string.Empty;

    public string Fax => Response?.Fax
        ?? UpdateRequest?.Fax
        ?? CreateRequest?.Fax
        ?? string.Empty;

    public string Mobile => Response?.Mobile
        ?? UpdateRequest?.Mobile
        ?? CreateRequest?.Mobile
        ?? string.Empty;

    public string Address1 => Response?.Address1
        ?? UpdateRequest?.Address1
        ?? CreateRequest?.Address1
        ?? string.Empty;

    public string Address2 => Response?.Address2
        ?? UpdateRequest?.Address2
        ?? CreateRequest?.Address2
        ?? string.Empty;

    public string Address3 => Response?.Address3
        ?? UpdateRequest?.Address3
        ?? CreateRequest?.Address3
        ?? string.Empty;

    public string Address4 => Response?.Address4
        ?? UpdateRequest?.Address4
        ?? CreateRequest?.Address4
        ?? string.Empty;

    public string PostCode => Response?.PostCode
        ?? UpdateRequest?.PostCode
        ?? CreateRequest?.PostCode
        ?? string.Empty;

    public string JobTitle => Response?.JobTitle
        ?? UpdateRequest?.JobTitle
        ?? CreateRequest?.JobTitle
        ?? string.Empty;

    public bool IsAdmin => Response?.IsAdmin
        ?? UpdateRequest?.IsAdmin
        ?? CreateRequest?.IsAdmin
        ?? false;

    public int? UserProfileID => Response?.UserProfileID
        ?? UpdateRequest?.UserProfileID
        ?? CreateRequest?.UserProfileID;

    public int? HandheldProfileID => Response?.HandheldProfileID
        ?? UpdateRequest?.HandheldProfileID
        ?? CreateRequest?.HandheldProfileID;

    public int? ManagerNameID => Response?.ManagerNameID
        ?? UpdateRequest?.ManagerNameID
        ?? CreateRequest?.ManagerNameID;

    public int? ReportPermissionID => Response?.ReportPermissionID
        ?? UpdateRequest?.ReportPermissionID
        ?? CreateRequest?.ReportPermissionID;

    public decimal? CostValue => Response?.CostValue
       ?? UpdateRequest?.CostValue
       ?? CreateRequest?.CostValue;

    public int AuditDaysBack => Response?.AuditDaysBack
        ?? UpdateRequest?.AuditDaysBack
        ?? CreateRequest?.AuditDaysBack
        ?? 0;

    public int AuditDaysForward => Response?.AuditDaysForward
        ?? UpdateRequest?.AuditDaysForward
        ?? CreateRequest?.AuditDaysForward
        ?? 0;

    public bool RunEmailEngine => Response?.RunEmailEngine
        ?? UpdateRequest?.RunEmailEngine
        ?? CreateRequest?.RunEmailEngine
        ?? false;

    public bool IsAuditor => Response?.IsAuditor
        ?? UpdateRequest?.IsAuditor
        ?? CreateRequest?.IsAuditor
        ?? false;

    public bool IsAuthor => Response?.IsAuthor
        ?? UpdateRequest?.IsAuthor
        ?? CreateRequest?.IsAuthor
        ?? false;

    public bool IsApprover => Response?.IsApprover
        ?? UpdateRequest?.IsApprover
        ?? CreateRequest?.IsApprover
        ?? false;

    public bool IsUser => Response?.IsUser
        ?? UpdateRequest?.IsUser
        ?? CreateRequest?.IsUser
        ?? false;

    public bool IsCreateIncident => Response?.IsCreateIncident
        ?? UpdateRequest?.IsCreateIncident
        ?? CreateRequest?.IsCreateIncident
        ?? false;

    public bool IsTakeActions => Response?.IsTakeActions
        ?? UpdateRequest?.IsTakeActions
        ?? CreateRequest?.IsTakeActions
        ?? false;

    public bool? IsEqual => Response?.IsEqual
        ?? UpdateRequest?.IsEqual
        ?? CreateRequest?.IsEqual;

    public bool SendEmail => Response?.SendEmail
        ?? UpdateRequest?.SendEmail
        ?? CreateRequest?.SendEmail
        ?? false;

    public bool SendSMS => Response?.SendSMS
        ?? UpdateRequest?.SendSMS
        ?? CreateRequest?.SendSMS
        ?? false;

    public bool? IsManager => Response?.IsManager
        ?? UpdateRequest?.IsManager
        ?? CreateRequest?.IsManager;   

    public bool Active => Response?.Active ?? UpdateRequest?.Active ?? CreateRequest?.Active ?? false;

    public DateTime? LastUpdated => Response?.LastUpdated
        ?? UpdateRequest?.LastUpdated
        ?? CreateRequest?.LastUpdated
        ?? default;
    public string UpdatedBy => Response?.UpdatedBy
        ?? UpdateRequest?.UpdatedBy
        ?? CreateRequest?.UpdatedBy
        ?? string.Empty;

    // Factory methods for clean instantiation
    public static UserEditorViewModel ForView(UserResponse response) =>
        new() { Mode = EditorMode.View, Response = response };

    public static UserEditorViewModel ForEdit(UserResponse response) =>
        new()
        {
            Mode = EditorMode.Edit,
            Response = response,
            UpdateRequest = new UpdateUserRequest
            {
                UserID = response.UserID,
                UserName = response.UserName,
                Password = response.Password,
                Hint = response.Hint,
                Salutation = response.Salutation,
                FirstName = response.FirstName,
                LastName = response.LastName,
                JobTitle = response.JobTitle,
                ResponsiblePersonID = response.ResponsiblePersonID,
                Email = response.Email,
                Address1 = response.Address1,
                Address2 = response.Address2,
                Address3 = response.Address3,
                Address4 = response.Address4,
                PostCode = response.PostCode,
                Telephone = response.Telephone,
                Fax = response.Fax,
                Mobile = response.Mobile,
                IsAdmin = response.IsAdmin,
                RunEmailEngine = response.RunEmailEngine,
                IsAuditor = response.IsAuditor,
                IsAuthor = response.IsAuthor,
                IsApprover = response.IsApprover,
                IsUser = response.IsUser,
                IsLoggedOn = response.IsLoggedOn,
                IsManager = response.IsManager,
                IsCreateIncident = response.IsCreateIncident,
                IsTakeActions = response.IsTakeActions,
                UserProfileID = response.UserProfileID,
                HandheldProfileID = response.HandheldProfileID,
                ManagerNameID = response.ManagerNameID,
                IsEqual = response.IsEqual,
                SendEmail = response.SendEmail,
                SendSMS = response.SendSMS,
                LastSyncronisation = response.LastSyncronisation,
                CostValue = response.CostValue,
                AuditDaysBack = response.AuditDaysBack,
                AuditDaysForward = response.AuditDaysForward,
                LastUpdated = response.LastUpdated,
                UpdatedBy = response.UpdatedBy,
                Active = response.Active,
                ReportPermissionID = response.ReportPermissionID,
                IsPasswordChanged = response.IsPasswordChanged,
            }
        };

    public static UserEditorViewModel ForCreate() =>
        new()
        {
            Mode = EditorMode.Create,
            CreateRequest = new CreateUserRequest()
        };
}
