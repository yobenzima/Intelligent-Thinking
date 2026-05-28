using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Dropdowns;
using AuditNow.Core.Models.ViewModels.Users;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class UsersProfile : Profile
{
    public UsersProfile()
    {
        // Map between User and UserViewModel using fields with the same names
        CreateMap<User, UserViewModel>()
            .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.UserID))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName ?? string.Empty))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password ?? string.Empty))
            .ForMember(dest => dest.Hint, opt => opt.MapFrom(src => src.Hint ?? string.Empty))
            .ForMember(dest => dest.Salutation, opt => opt.MapFrom(src => src.Salutation ?? string.Empty))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? string.Empty))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? string.Empty))
            .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.JobTitle ?? string.Empty))
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.MapFrom(src => src.ResponsiblePersonID))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? string.Empty))
            .ForMember(dest => dest.Address1, opt => opt.MapFrom(src => src.Address1 ?? string.Empty))
            .ForMember(dest => dest.Address2, opt => opt.MapFrom(src => src.Address2 ?? string.Empty))
            .ForMember(dest => dest.Address3, opt => opt.MapFrom(src => src.Address3 ?? string.Empty))
            .ForMember(dest => dest.Address4, opt => opt.MapFrom(src => src.Address4 ?? string.Empty))
            .ForMember(dest => dest.PostCode, opt => opt.MapFrom(src => src.PostCode ?? string.Empty))
            .ForMember(dest => dest.Telephone, opt => opt.MapFrom(src => src.Telephone ?? string.Empty))
            .ForMember(dest => dest.Fax, opt => opt.MapFrom(src => src.Fax ?? string.Empty))
            .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.Mobile ?? string.Empty))
            .ForMember(dest => dest.IsAdmin, opt => opt.MapFrom(src => src.IsAdmin))
            .ForMember(dest => dest.RunEmailEngine, opt => opt.MapFrom(src => src.RunEmailEngine))
            .ForMember(dest => dest.IsAuditor, opt => opt.MapFrom(src => src.IsAuditor))
            .ForMember(dest => dest.IsAuthor, opt => opt.MapFrom(src => src.IsAuthor))
            .ForMember(dest => dest.IsApprover, opt => opt.MapFrom(src => src.IsApprover))
            .ForMember(dest => dest.IsUser, opt => opt.MapFrom(src => src.IsUser))
            .ForMember(dest => dest.IsLoggedOn, opt => opt.MapFrom(src => src.IsLoggedOn ?? false))
            .ForMember(dest => dest.IsManager, opt => opt.MapFrom(src => src.IsManager ?? false))
            .ForMember(dest => dest.IsCreateIncident, opt => opt.MapFrom(src => src.IsCreateIncident)) // Default value
            .ForMember(dest => dest.IsTakeActions, opt => opt.MapFrom(src => src.IsTakeActions)) // Default value
            .ForMember(dest => dest.UserProfileID, opt => opt.MapFrom(src => src.UserProfileID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.HandheldProfileID, opt => opt.MapFrom(src => src.HandheldProfileID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.ManagerNameID, opt => opt.MapFrom(src => src.ManagerNameID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.IsEqual, opt => opt.MapFrom(src => src.IsEqual ?? false)) // Default value
            .ForMember(dest => dest.SendEmail, opt => opt.MapFrom(src => src.SendEmail))
            .ForMember(dest => dest.SendSMS, opt => opt.MapFrom(src => src.SendSMS))
            .ForMember(dest => dest.MachineID, opt => opt.MapFrom(src => src.MachineID ?? string.Empty))
            .ForMember(dest => dest.LastSyncronisation, opt => opt.MapFrom(src => src.LastSyncronisation))
            .ForMember(dest => dest.CostValue, opt => opt.MapFrom(src => src.CostValue ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.AuditDaysBack, opt => opt.MapFrom(src => src.AuditDaysBack))
            .ForMember(dest => dest.AuditDaysForward, opt => opt.MapFrom(src => src.AuditDaysForward))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.ReportPermissionID, opt => opt.MapFrom(src => src.ReportPermissionID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.IsPasswordChanged, opt => opt.MapFrom(src => src.IsPasswordChanged ?? false)) // Default value
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active)) // Default value true
            .ForMember(dest => dest.ReplID, opt => opt.MapFrom(src => src.ReplID))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        // Map between User and UserResponse using fields with the same names
        CreateMap<User, UserResponse>()
            .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.UserID))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName ?? string.Empty))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password ?? string.Empty))
            .ForMember(dest => dest.Hint, opt => opt.MapFrom(src => src.Hint ?? string.Empty))
            .ForMember(dest => dest.Salutation, opt => opt.MapFrom(src => src.Salutation ?? string.Empty))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? string.Empty))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? string.Empty))
            .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.JobTitle ?? string.Empty))
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.MapFrom(src => src.ResponsiblePersonID))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? string.Empty))
            .ForMember(dest => dest.Address1, opt => opt.MapFrom(src => src.Address1 ?? string.Empty))
            .ForMember(dest => dest.Address2, opt => opt.MapFrom(src => src.Address2 ?? string.Empty))
            .ForMember(dest => dest.Address3, opt => opt.MapFrom(src => src.Address3 ?? string.Empty))
            .ForMember(dest => dest.Address4, opt => opt.MapFrom(src => src.Address4 ?? string.Empty))
            .ForMember(dest => dest.PostCode, opt => opt.MapFrom(src => src.PostCode ?? string.Empty))
            .ForMember(dest => dest.Telephone, opt => opt.MapFrom(src => src.Telephone ?? string.Empty))
            .ForMember(dest => dest.Fax, opt => opt.MapFrom(src => src.Fax ?? string.Empty))
            .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.Mobile ?? string.Empty))
            .ForMember(dest => dest.IsAdmin, opt => opt.MapFrom(src => src.IsAdmin))
            .ForMember(dest => dest.RunEmailEngine, opt => opt.MapFrom(src => src.RunEmailEngine))
            .ForMember(dest => dest.IsAuditor, opt => opt.MapFrom(src => src.IsAuditor))
            .ForMember(dest => dest.IsAuthor, opt => opt.MapFrom(src => src.IsAuthor))
            .ForMember(dest => dest.IsApprover, opt => opt.MapFrom(src => src.IsApprover))
            .ForMember(dest => dest.IsUser, opt => opt.MapFrom(src => src.IsUser))
            .ForMember(dest => dest.IsLoggedOn, opt => opt.MapFrom(src => src.IsLoggedOn ?? false))
            .ForMember(dest => dest.IsManager, opt => opt.MapFrom(src => src.IsManager ?? false))
            .ForMember(dest => dest.IsCreateIncident, opt => opt.MapFrom(src => src.IsCreateIncident)) // Default value
            .ForMember(dest => dest.IsTakeActions, opt => opt.MapFrom(src => src.IsTakeActions)) // Default value
            .ForMember(dest => dest.UserProfileID, opt => opt.MapFrom(src => src.UserProfileID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.HandheldProfileID, opt => opt.MapFrom(src => src.HandheldProfileID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.ManagerNameID, opt => opt.MapFrom(src => src.ManagerNameID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.IsEqual, opt => opt.MapFrom(src => src.IsEqual ?? false)) // Default value
            .ForMember(dest => dest.SendEmail, opt => opt.MapFrom(src => src.SendEmail))
            .ForMember(dest => dest.SendSMS, opt => opt.MapFrom(src => src.SendSMS))
            .ForMember(dest => dest.MachineID, opt => opt.MapFrom(src => src.MachineID ?? string.Empty))
            .ForMember(dest => dest.LastSyncronisation, opt => opt.MapFrom(src => src.LastSyncronisation))
            .ForMember(dest => dest.CostValue, opt => opt.MapFrom(src => src.CostValue ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.AuditDaysBack, opt => opt.MapFrom(src => src.AuditDaysBack))
            .ForMember(dest => dest.AuditDaysForward, opt => opt.MapFrom(src => src.AuditDaysForward))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.ReportPermissionID, opt => opt.MapFrom(src => src.ReportPermissionID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.IsPasswordChanged, opt => opt.MapFrom(src => src.IsPasswordChanged ?? false)) // Default value
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active)) // Default value true
            .ForMember(dest => dest.ReplID, opt => opt.MapFrom(src => src.ReplID))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        // Map between CreateUserRequest and User using fields with the same names
        CreateMap<CreateUserRequest, User>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName ?? string.Empty))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password ?? string.Empty))
            .ForMember(dest => dest.Hint, opt => opt.MapFrom(src => src.Hint ?? string.Empty))
            .ForMember(dest => dest.Salutation, opt => opt.MapFrom(src => src.Salutation ?? string.Empty))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? string.Empty))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? string.Empty))
            .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.JobTitle ?? string.Empty))
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.MapFrom(src => src.ResponsiblePersonID))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? string.Empty))
            .ForMember(dest => dest.Address1, opt => opt.MapFrom(src => src.Address1 ?? string.Empty))
            .ForMember(dest => dest.Address2, opt => opt.MapFrom(src => src.Address2 ?? string.Empty))
            .ForMember(dest => dest.Address3, opt => opt.MapFrom(src => src.Address3 ?? string.Empty))
            .ForMember(dest => dest.Address4, opt => opt.MapFrom(src => src.Address4 ?? string.Empty))
            .ForMember(dest => dest.PostCode, opt => opt.MapFrom(src => src.PostCode ?? string.Empty))
            .ForMember(dest => dest.Telephone, opt => opt.MapFrom(src => src.Telephone ?? string.Empty))
            .ForMember(dest => dest.Fax, opt => opt.MapFrom(src => src.Fax ?? string.Empty))
            .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.Mobile ?? string.Empty))
            .ForMember(dest => dest.IsAdmin, opt => opt.MapFrom(src => src.IsAdmin))
            .ForMember(dest => dest.RunEmailEngine, opt => opt.MapFrom(src => src.RunEmailEngine))
            .ForMember(dest => dest.IsAuditor, opt => opt.MapFrom(src => src.IsAuditor))
            .ForMember(dest => dest.IsAuthor, opt => opt.MapFrom(src => src.IsAuthor))
            .ForMember(dest => dest.IsApprover, opt => opt.MapFrom(src => src.IsApprover))
            .ForMember(dest => dest.IsUser, opt => opt.MapFrom(src => src.IsUser))
            .ForMember(dest => dest.IsLoggedOn, opt => opt.MapFrom(src => src.IsLoggedOn))
            .ForMember(dest => dest.IsManager, opt => opt.MapFrom(src => src.IsManager ))
            .ForMember(dest => dest.IsCreateIncident, opt => opt.MapFrom(src => src.IsCreateIncident)) // Default value
            .ForMember(dest => dest.IsTakeActions, opt => opt.MapFrom(src => src.IsTakeActions)) // Default value
            .ForMember(dest => dest.UserProfileID, opt => opt.MapFrom(src => src.UserProfileID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.HandheldProfileID, opt => opt.MapFrom(src => src.HandheldProfileID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.ManagerNameID, opt => opt.MapFrom(src => src.ManagerNameID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.IsEqual, opt => opt.MapFrom(src => src.IsEqual)) // Default value
            .ForMember(dest => dest.SendEmail, opt => opt.MapFrom(src => src.SendEmail))
            .ForMember(dest => dest.SendSMS, opt => opt.MapFrom(src => src.SendSMS))
            .ForMember(dest => dest.LastSyncronisation, opt => opt.MapFrom(src => src.LastSyncronisation))
            .ForMember(dest => dest.CostValue, opt => opt.MapFrom(src => src.CostValue ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.AuditDaysBack, opt => opt.MapFrom(src => src.AuditDaysBack))
            .ForMember(dest => dest.AuditDaysForward, opt => opt.MapFrom(src => src.AuditDaysForward))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.ReportPermissionID, opt => opt.MapFrom(src => src.ReportPermissionID ?? 0)) // Default value 0 if null
            //.ForMember(dest => dest.IsPasswordChanged, opt => opt.MapFrom(src => src.IsPasswordChanged ?? false)) // Default value
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        // Map between UpdateUserRequest and User using fields with the same names
        CreateMap<UpdateUserRequest, User>()
            .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.UserID))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName ?? string.Empty))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password ?? string.Empty))
            .ForMember(dest => dest.Hint, opt => opt.MapFrom(src => src.Hint ?? string.Empty))
            .ForMember(dest => dest.Salutation, opt => opt.MapFrom(src => src.Salutation ?? string.Empty))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? string.Empty))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? string.Empty))
            .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.JobTitle ?? string.Empty))
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.MapFrom(src => src.ResponsiblePersonID))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? string.Empty))
            .ForMember(dest => dest.Address1, opt => opt.MapFrom(src => src.Address1 ?? string.Empty))
            .ForMember(dest => dest.Address2, opt => opt.MapFrom(src => src.Address2 ?? string.Empty))
            .ForMember(dest => dest.Address3, opt => opt.MapFrom(src => src.Address3 ?? string.Empty))
            .ForMember(dest => dest.Address4, opt => opt.MapFrom(src => src.Address4 ?? string.Empty))
            .ForMember(dest => dest.PostCode, opt => opt.MapFrom(src => src.PostCode ?? string.Empty))
            .ForMember(dest => dest.Telephone, opt => opt.MapFrom(src => src.Telephone ?? string.Empty))
            .ForMember(dest => dest.Fax, opt => opt.MapFrom(src => src.Fax ?? string.Empty))
            .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.Mobile ?? string.Empty))
            .ForMember(dest => dest.IsAdmin, opt => opt.MapFrom(src => src.IsAdmin))
            .ForMember(dest => dest.RunEmailEngine, opt => opt.MapFrom(src => src.RunEmailEngine))
            .ForMember(dest => dest.IsAuditor, opt => opt.MapFrom(src => src.IsAuditor))
            .ForMember(dest => dest.IsAuthor, opt => opt.MapFrom(src => src.IsAuthor))
            .ForMember(dest => dest.IsApprover, opt => opt.MapFrom(src => src.IsApprover))
            .ForMember(dest => dest.IsUser, opt => opt.MapFrom(src => src.IsUser))
            .ForMember(dest => dest.IsLoggedOn, opt => opt.MapFrom(src => src.IsLoggedOn ?? false))
            .ForMember(dest => dest.IsManager, opt => opt.MapFrom(src => src.IsManager ?? false))
            .ForMember(dest => dest.IsCreateIncident, opt => opt.MapFrom(src => src.IsCreateIncident)) // Default value
            .ForMember(dest => dest.IsTakeActions, opt => opt.MapFrom(src => src.IsTakeActions)) // Default value
            .ForMember(dest => dest.UserProfileID, opt => opt.MapFrom(src => src.UserProfileID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.HandheldProfileID, opt => opt.MapFrom(src => src.HandheldProfileID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.ManagerNameID, opt => opt.MapFrom(src => src.ManagerNameID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.IsEqual, opt => opt.MapFrom(src => src.IsEqual ?? false)) // Default value
            .ForMember(dest => dest.SendEmail, opt => opt.MapFrom(src => src.SendEmail))
            .ForMember(dest => dest.SendSMS, opt => opt.MapFrom(src => src.SendSMS))
            .ForMember(dest => dest.LastSyncronisation, opt => opt.MapFrom(src => src.LastSyncronisation))
            .ForMember(dest => dest.CostValue, opt => opt.MapFrom(src => src.CostValue ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.AuditDaysBack, opt => opt.MapFrom(src => src.AuditDaysBack))
            .ForMember(dest => dest.AuditDaysForward, opt => opt.MapFrom(src => src.AuditDaysForward))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.ReportPermissionID, opt => opt.MapFrom(src => src.ReportPermissionID ?? 0)) // Default value 0 if null
            .ForMember(dest => dest.IsPasswordChanged, opt => opt.MapFrom(src => src.IsPasswordChanged ?? false)) // Default value
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active)) // Default value true
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        // UserManagerViewModel
        CreateMap<User, UserManagerViewModel>()
            .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.UserID))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.UserName ?? string.Empty))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}
