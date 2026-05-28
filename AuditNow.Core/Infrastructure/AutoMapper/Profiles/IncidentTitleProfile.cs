using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.IncidentTitles;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class IncidentTitleProfile : Profile
{
    public IncidentTitleProfile()
    {
        CreateMap<IncidentTitle, IncidentTitleResponse>().ReverseMap();

        CreateMap<CreateIncidentTitleRequest, IncidentTitle>()
            .ForMember(dest => dest.IncidentTitleID, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Active, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<UpdateIncidentTitleRequest, IncidentTitle>()
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ReverseMap();
    }
}
