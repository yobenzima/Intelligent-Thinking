using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.RootCauses;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class RootCauseProfile : Profile
{
    public RootCauseProfile()
    {
        CreateMap<RootCause, RootCauseResponse>()
            .ForMember(dest => dest.RootCauseID, opt => opt.MapFrom(src => src.RootCauseID))
            .ForMember(dest => dest.RootCauseName, opt => opt.MapFrom(src => (src.RootCauseName ?? string.Empty).Trim()))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description == null ? null : src.Description.Trim()))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy == null ? null : src.UpdatedBy.Trim()))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ReverseMap();

        CreateMap<CreateRootCauseRequest, RootCause>()
            .ForMember(dest => dest.RootCauseID, opt => opt.Ignore())
            .ForMember(dest => dest.RootCauseName, opt => opt.MapFrom(src => src.RootCauseName))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Active, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<UpdateRootCauseRequest, RootCause>()
            .ForMember(dest => dest.RootCauseID, opt => opt.MapFrom(src => src.RootCauseID))
            .ForMember(dest => dest.RootCauseName, opt => opt.MapFrom(src => src.RootCauseName))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ReverseMap();
    }
}