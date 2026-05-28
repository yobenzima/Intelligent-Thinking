using AuditNow.Core.Models.ViewModels.Profiles;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class ProfilesProfile : Profile
{
    public ProfilesProfile()
    {
        CreateMap<Models.Profile, ProfileResponse>()
             .ForMember(dest => dest.ProfileID, opt => opt.MapFrom(src => src.ProfileID))
             .ForMember(dest => dest.ProfileName, opt => opt.MapFrom(src => (src.ProfileName ?? string.Empty).Trim()))
             .ForMember(dest => dest.ProfileComments, opt => opt.MapFrom(src => src.ProfileComments == null ? null : src.ProfileComments.Trim()))
             .ForMember(dest => dest.ProfileDate, opt => opt.MapFrom(src => src.ProfileDate == default ? DateTime.Now : src.ProfileDate))
             .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => (src.UpdatedBy ?? string.Empty).Trim()))
             // If LastUpdated is default(DateTime) treat it as now (or remove this if you want to preserve default)
             .ReverseMap();

        CreateMap<CreateProfileRequest, Models.Profile>()
             .ForMember(dest => dest.ProfileName, opt => opt.MapFrom(src => (src.ProfileName ?? string.Empty).Trim()))
             .ForMember(dest => dest.ProfileComments, opt => opt.MapFrom(src => src.ProfileComments == null ? null : src.ProfileComments.Trim()))
             .ForMember(dest => dest.ProfileDate, opt => opt.MapFrom(src => src.ProfileDate == default ? DateTime.Now : src.ProfileDate))
             .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => (src.UpdatedBy ?? string.Empty).Trim()))
             .ReverseMap();

        CreateMap<UpdateProfileRequest, Models.Profile>()
             .ForMember(dest => dest.ProfileID, opt => opt.MapFrom(src => src.ProfileID))
             .ForMember(dest => dest.ProfileName, opt => opt.MapFrom(src => (src.ProfileName ?? string.Empty).Trim()))
             .ForMember(dest => dest.ProfileDate, opt => opt.MapFrom(src => src.ProfileDate == default ? DateTime.Now : src.ProfileDate))
             .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => (src.UpdatedBy ?? string.Empty).Trim()))
             .ReverseMap();
    }
}
