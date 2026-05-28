using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.CoverLetters;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class CoverLetterProfile : Profile
{
    public CoverLetterProfile()
    {
        CreateMap<CoverLetter, CoverLetterViewModel>()
            .ForMember(dest => dest.CoverLetterID, opt => opt.MapFrom(src => src.CoverLetterID))
            .ForMember(dest => dest.CoverLetterName, opt => opt.MapFrom(src => src.CoverLetterName ?? string.Empty))
            .ForMember(dest => dest.CoverLetterText, opt => opt.MapFrom(src => src.CoverLetterText ?? string.Empty))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated ?? DateTime.MinValue))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        CreateMap<CoverLetter, CoverLetterResponse>()
            .ForMember(dest => dest.CoverLetterID, opt => opt.MapFrom(src => src.CoverLetterID))
            .ForMember(dest => dest.CoverLetterName, opt => opt.MapFrom(src => src.CoverLetterName ?? string.Empty))
            .ForMember(dest => dest.CoverLetterText, opt => opt.MapFrom(src => src.CoverLetterText ?? string.Empty))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated ?? DateTime.Now))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        CreateMap<CreateCoverLetterRequest, CoverLetter>()
            .ForMember(dest => dest.CoverLetterName, opt => opt.MapFrom(src => src.CoverLetterName ?? string.Empty))
            .ForMember(dest => dest.CoverLetterText, opt => opt.MapFrom(src => src.CoverLetterText ?? string.Empty))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy ?? string.Empty))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        CreateMap<UpdateCoverLetterRequest, CoverLetter>()
           .ForMember(dest => dest.CoverLetterID, opt => opt.MapFrom(src => src.CoverLetterID))
           .ForMember(dest => dest.CoverLetterName, opt => opt.MapFrom(src => src.CoverLetterName ?? string.Empty))
           .ForMember(dest => dest.CoverLetterText, opt => opt.MapFrom(src => src.CoverLetterText ?? string.Empty))
           // ReverseMap so mapping goes both ways (entity -> view model too)
           .ReverseMap();
    }
}
