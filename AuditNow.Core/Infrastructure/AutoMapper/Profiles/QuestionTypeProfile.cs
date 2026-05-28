using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.QuestionTypes;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class QuestionTypeProfile : Profile
{
    public QuestionTypeProfile()
    {
        CreateMap<QuestionType, QuestionTypeResponse>().ReverseMap();

        CreateMap<CreateQuestionTypeRequest, QuestionType>()
            .ForMember(dest => dest.QuestionTypeID, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Active, opt => opt.Ignore())
            .ForMember(dest => dest.ReplID, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<UpdateQuestionTypeRequest, QuestionType>()
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.ReplID, opt => opt.Ignore())
            .ReverseMap();
    }
}
