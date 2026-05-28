using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Contacts;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class ContactProfile : Profile
{
    public ContactProfile()
    {
        // Entity to Response (for queries)
        CreateMap<Contact, ContactResponse>()
            .ForMember(dest => dest.ContactID, opt => opt.MapFrom(src => src.ContactID))
            .ForMember(dest => dest.Salutation, opt => opt.MapFrom(src => src.Salutation ?? string.Empty))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? string.Empty))
            .ForMember(dest => dest.Lastname, opt => opt.MapFrom(src => src.Lastname ?? string.Empty))
            .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.JobTitle ?? string.Empty))
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.MapFrom(src => src.ResponsiblePersonID))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.AddressSameAsSite, opt => opt.MapFrom(src => src.AddressSameAsSite))
            .ForMember(dest => dest.Address1, opt => opt.MapFrom(src => src.Address1 ?? string.Empty))
            .ForMember(dest => dest.Address2, opt => opt.MapFrom(src => src.Address2 ?? string.Empty))
            .ForMember(dest => dest.Address3, opt => opt.MapFrom(src => src.Address3))
            .ForMember(dest => dest.Address4, opt => opt.MapFrom(src => src.Address4))
            .ForMember(dest => dest.PostCode, opt => opt.MapFrom(src => src.PostCode))
            .ForMember(dest => dest.Tel, opt => opt.MapFrom(src => src.Tel ?? string.Empty))
            .ForMember(dest => dest.Fax, opt => opt.MapFrom(src => src.Fax))
            .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.Mobile))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
            .ForMember(dest => dest.AllowTakeAction, opt => opt.MapFrom(src => src.AllowTakeAction))
            .ForMember(dest => dest.AllowNewIncident, opt => opt.MapFrom(src => src.AllowNewIncident))
            .ForMember(dest => dest.SendEmail, opt => opt.MapFrom(src => src.SendEmail))
            .ForMember(dest => dest.SendSMS, opt => opt.MapFrom(src => src.SendSMS))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.ReplID, opt => opt.MapFrom(src => src.ReplID))
            .ForMember(dest => dest.ReportPermissionID, opt => opt.MapFrom(src => src.ReportPermissionID))
            .ForMember(dest => dest.IsPasswordChanged, opt => opt.MapFrom(src => src.IsPasswordChanged))
            .ReverseMap();

        // Create Request to Entity
        CreateMap<CreateContactRequest, Contact>()
            .ForMember(dest => dest.ContactID, opt => opt.Ignore())
            .ForMember(dest => dest.Salutation, opt => opt.MapFrom(src => src.Salutation))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.Lastname, opt => opt.MapFrom(src => src.Lastname))
            .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.JobTitle))
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.MapFrom(src => src.ResponsiblePersonID))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.AddressSameAsSite, opt => opt.MapFrom(src => src.AddressSameAsSite))
            .ForMember(dest => dest.Address1, opt => opt.MapFrom(src => src.Address1))
            .ForMember(dest => dest.Address2, opt => opt.MapFrom(src => src.Address2))
            .ForMember(dest => dest.Address3, opt => opt.MapFrom(src => src.Address3))
            .ForMember(dest => dest.Address4, opt => opt.MapFrom(src => src.Address4))
            .ForMember(dest => dest.PostCode, opt => opt.MapFrom(src => src.PostCode))
            .ForMember(dest => dest.Tel, opt => opt.MapFrom(src => src.Tel))
            .ForMember(dest => dest.Fax, opt => opt.MapFrom(src => src.Fax))
            .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.Mobile))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
            .ForMember(dest => dest.AllowTakeAction, opt => opt.MapFrom(src => src.AllowTakeAction))
            .ForMember(dest => dest.AllowNewIncident, opt => opt.MapFrom(src => src.AllowNewIncident))
            .ForMember(dest => dest.SendEmail, opt => opt.MapFrom(src => src.SendEmail))
            .ForMember(dest => dest.SendSMS, opt => opt.MapFrom(src => src.SendSMS))
            .ForMember(dest => dest.ReportPermissionID, opt => opt.MapFrom(src => src.ReportPermissionID))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(_ => true))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(_ => DateTime.Now))
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()) // Set in controller
            .ForMember(dest => dest.ReplID, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.IsPasswordChanged, opt => opt.MapFrom(_ => false))
            .ReverseMap();

        // Update Request to Entity
        CreateMap<UpdateContactRequest, Contact>()
            .ForMember(dest => dest.ContactID, opt => opt.MapFrom(src => src.ContactID))
            .ForMember(dest => dest.Salutation, opt => opt.MapFrom(src => src.Salutation))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.Lastname, opt => opt.MapFrom(src => src.Lastname))
            .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.JobTitle))
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.MapFrom(src => src.ResponsiblePersonID))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.AddressSameAsSite, opt => opt.MapFrom(src => src.AddressSameAsSite))
            .ForMember(dest => dest.Address1, opt => opt.MapFrom(src => src.Address1))
            .ForMember(dest => dest.Address2, opt => opt.MapFrom(src => src.Address2))
            .ForMember(dest => dest.Address3, opt => opt.MapFrom(src => src.Address3))
            .ForMember(dest => dest.Address4, opt => opt.MapFrom(src => src.Address4))
            .ForMember(dest => dest.PostCode, opt => opt.MapFrom(src => src.PostCode))
            .ForMember(dest => dest.Tel, opt => opt.MapFrom(src => src.Tel))
            .ForMember(dest => dest.Fax, opt => opt.MapFrom(src => src.Fax))
            .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.Mobile))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
            .ForMember(dest => dest.AllowTakeAction, opt => opt.MapFrom(src => src.AllowTakeAction))
            .ForMember(dest => dest.AllowNewIncident, opt => opt.MapFrom(src => src.AllowNewIncident))
            .ForMember(dest => dest.SendEmail, opt => opt.MapFrom(src => src.SendEmail))
            .ForMember(dest => dest.SendSMS, opt => opt.MapFrom(src => src.SendSMS))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.ReportPermissionID, opt => opt.MapFrom(src => src.ReportPermissionID))
            .ForMember(dest => dest.IsPasswordChanged, opt => opt.MapFrom(src => src.IsPasswordChanged))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(_ => DateTime.Now))
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()) // Set in controller
            .ForMember(dest => dest.ReplID, opt => opt.Ignore()) // Preserve existing value
            .ReverseMap();
        // Response to Update Request (for editing scenarios)
        CreateMap<ContactResponse, UpdateContactRequest>();
    }
}
