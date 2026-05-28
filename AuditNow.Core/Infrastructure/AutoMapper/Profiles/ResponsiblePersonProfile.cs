using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.ResponsiblePersons;
using AuditNow.Core.Models.ViewModels.Dropdowns;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class ResponsiblePersonProfile : Profile
{
    public ResponsiblePersonProfile()
    {
        CreateMap<ResponsiblePerson, ResponsiblePersonViewModel>()
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.MapFrom(src => src.ResponsiblePersonID))
            .ForMember(dest => dest.ResponsiblePerson, opt => opt.MapFrom(src => src.ResponsiblePersonName))
            .ReverseMap();

        CreateMap<ResponsiblePerson, ResponsiblePersonResponse>().ReverseMap();

        CreateMap<CreateResponsiblePersonRequest, ResponsiblePerson>()
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Active, opt => opt.Ignore())
            .ForMember(dest => dest.ReplID, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<UpdateResponsiblePersonRequest, ResponsiblePerson>()
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.ReplID, opt => opt.Ignore())
            .ReverseMap();
    }
}
