using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.NonConformanceTypes;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class NonConformanceTypeProfile : Profile
{
    public NonConformanceTypeProfile()
    {
        CreateMap<NonConformanceType, NonConformanceTypeResponse>().ReverseMap();

        CreateMap<CreateNonConformanceTypeRequest, NonConformanceType>()
            .ForMember(dest => dest.NonConformanceTypeID, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Active, opt => opt.Ignore())
            .ForMember(dest => dest.ReplID, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<UpdateNonConformanceTypeRequest, NonConformanceType>()
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.ReplID, opt => opt.Ignore())
            .ReverseMap();
    }
}
