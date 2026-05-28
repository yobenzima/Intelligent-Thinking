using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.UserProfiles;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class UserProfilesProfile : Profile
{
    public UserProfilesProfile()
    {
        CreateMap<UserProfile, UserProfileViewModel>()
            .ForMember(dest => dest.UserProfileID, opt => opt.MapFrom(src => src.UserProfileID))
            .ForMember(dest => dest.UserProfile, opt => opt.MapFrom(src => src.UserProfileName ?? string.Empty))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description ?? string.Empty))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        CreateMap<UserProfile, CreateUserProfileRequest>()
            .ForMember(dest => dest.UserProfile, opt => opt.MapFrom(src => src.UserProfileName ?? string.Empty))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description ?? string.Empty))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        CreateMap<UserProfile, UpdateUserProfileRequest>()
            .ForMember(dest => dest.UserProfileID, opt => opt.MapFrom(src => src.UserProfileID))
            .ForMember(dest => dest.UserProfile, opt => opt.MapFrom(src => src.UserProfileName ?? string.Empty))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description ?? string.Empty))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        CreateMap<UserProfile, UserProfileResponse>()
            .ForMember(dest => dest.UserProfileID, opt => opt.MapFrom(src => src.UserProfileID))
            .ForMember(dest => dest.UserProfile, opt => opt.MapFrom(src => src.UserProfileName ?? string.Empty))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description ?? string.Empty))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}
