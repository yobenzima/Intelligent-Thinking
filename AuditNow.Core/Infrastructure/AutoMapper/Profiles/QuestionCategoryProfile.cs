using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;

using Profile = AutoMapper.Profile;


namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class QuestionCategoryProfile : Profile
{
    public QuestionCategoryProfile()
    {
        CreateMap<QuestionCategory, QuestionCategoryViewModel>()
            .ForMember(dest => dest.QuestionCategoryID, opt => opt.MapFrom(src => src.QuestionCategoryID))
            .ForMember(dest => dest.QuestionCategory, opt => opt.MapFrom(src => (src.QuestionCategoryName ?? string.Empty).Trim()))
            .ForMember(dest => dest.ParentCategoryID, opt => opt.MapFrom(src => src.ParentCategoryID))
            .ForMember(dest => dest.Passmark, opt => opt.MapFrom(src => src.Passmark))
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => (src.Comments ?? string.Empty).Trim()))
            .ForMember(dest => dest.RiskPriorityTypeID, opt => opt.MapFrom(src => src.RiskPriorityTypeID))
            .ForMember(dest => dest.RiskID, opt => opt.MapFrom(src => src.RiskID))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
            .ForMember(dest => dest.ImpactLevel, opt => opt.MapFrom(src => src.ImpactLevel))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => (src.UpdatedBy ?? string.Empty).Trim()))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ReverseMap();
    }
}
