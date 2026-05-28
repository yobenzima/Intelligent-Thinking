using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Audits;
using AuditNow.Core.Models.ViewModels.Questions;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class QuestionsProfile : Profile
{
    public QuestionsProfile()
    {
        CreateMap<Question, QuestionViewModel>()
            .ForMember(dest => dest.QuestionID, opt => opt.MapFrom(src => src.QuestionID))
            .ForMember(dest => dest.ParentQuestionID, opt => opt.MapFrom(src => src.ParentQuestionID))
            .ForMember(dest => dest.LinkedQuestionID, opt => opt.MapFrom(src => src.LinkedQuestionID))
            .ForMember(dest => dest.ParentQuestionOptionID, opt => opt.MapFrom(src => src.ParentQuestionOptionID))
            .ForMember(dest => dest.SectionID, opt => opt.MapFrom(src => src.SectionID))
            .ForMember(dest => dest.SubSectionID, opt => opt.MapFrom(src => src.SubSectionID))
            .ForMember(dest => dest.ClauseID, opt => opt.MapFrom(src => src.ClauseID))
            .ForMember(dest => dest.SubClauseID, opt => opt.MapFrom(src => src.SubClauseID))
            .ForMember(dest => dest.Question, opt => opt.MapFrom(src => src.QuestionName))
            .ForMember(dest => dest.QuestionNumber, opt => opt.MapFrom(src => src.QuestionNumber))
            .ForMember(dest => dest.QuestionStandard, opt => opt.MapFrom(src => src.QuestionStandard))
            .ForMember(dest => dest.OriginalQuestionID, opt => opt.MapFrom(src => src.OriginalQuestionID))
            .ForMember(dest => dest.QuestionOrder, opt => opt.MapFrom(src => src.QuestionOrder))
            .ForMember(dest => dest.QuestionTotalScore, opt => opt.MapFrom(src => src.QuestionTotalScore))
            .ForMember(dest => dest.QuestionTypeID, opt => opt.MapFrom(src => src.QuestionTypeID))            
            .ForMember(dest => dest.QuestionCategoryID, opt => opt.MapFrom(src => src.QuestionCategoryID))
            .ForMember(dest => dest.UnitTypeID, opt => opt.MapFrom(src => src.UnitTypeID))
            .ForMember(dest => dest.ShowSelectedReccommendations, opt => opt.MapFrom(src => src.ShowSelectedReccommendations))
            .ForMember(dest => dest.IsMultiResult, opt => opt.MapFrom(src => src.IsMultiResult))
            .ForMember(dest => dest.IsMultiComment, opt => opt.MapFrom(src => src.IsMultiComment))
            .ForMember(dest => dest.AlowComments, opt => opt.MapFrom(src => src.AlowComments))
            .ForMember(dest => dest.IsOptional, opt => opt.MapFrom(src => src.IsOptional))
            .ForMember(dest => dest.OptionalCommentsMandatory, opt => opt.MapFrom(src => src.OptionalCommentsMandatory))
            .ForMember(dest => dest.TakePhotoGraph, opt => opt.MapFrom(src => src.TakePhotoGraph))
            .ForMember(dest => dest.RecordNotes, opt => opt.MapFrom(src => src.RecordNotes))
            .ForMember(dest => dest.AllowActions, opt => opt.MapFrom(src => src.AllowActions))
            .ForMember(dest => dest.IsAutomated, opt => opt.MapFrom(src => src.IsAutomated))
            .ForMember(dest => dest.IsConsequential, opt => opt.MapFrom(src => src.IsConsequential))
            .ForMember(dest => dest.AuditNotes, opt => opt.MapFrom(src => src.AuditNotes))
            .ForMember(dest => dest.Approved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ApprovedID, opt => opt.MapFrom(src => src.ApprovedID))
            .ForMember(dest => dest.DateApproved, opt => opt.MapFrom(src => src.DateApproved))
            .ForMember(dest => dest.RiskPriorityTypeID, opt => opt.MapFrom(src => src.RiskPriorityTypeID))
            .ForMember(dest => dest.RiskID, opt => opt.MapFrom(src => src.RiskID))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
            .ForMember(dest => dest.ImpactLevel, opt => opt.MapFrom(src => src.ImpactLevel))
            .ForMember(dest => dest.UserInputGPS, opt => opt.MapFrom(src => src.UserInputGPS))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.AlwaysPromptLocations, opt => opt.MapFrom(src => src.AlwaysPromptLocations))
            .ForMember(dest => dest.SetGps, opt => opt.MapFrom(src => src.SetGps))
            .ForMember(dest => dest.ReplID, opt => opt.MapFrom(src => src.ReplID))

            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}

public class QuestionTreeProfile : Profile
{
    public QuestionTreeProfile()
    {
        CreateMap<Question, QuestionTreeDto>()
            .ForMember(dest => dest.QuestionID, opt => opt.MapFrom(src => src.QuestionID))
            .ForMember(dest => dest.ParentQuestionID, opt => opt.MapFrom(src => src.ParentQuestionID))
            .ForMember(dest => dest.LinkedQuestionID, opt => opt.MapFrom(src => src.LinkedQuestionID))
            .ForMember(dest => dest.ParentQuestionOptionID, opt => opt.MapFrom(src => src.ParentQuestionOptionID))
            .ForMember(dest => dest.SectionID, opt => opt.MapFrom(src => src.SectionID))
            .ForMember(dest => dest.SubSectionID, opt => opt.MapFrom(src => src.SubSectionID))
            .ForMember(dest => dest.ClauseID, opt => opt.MapFrom(src => src.ClauseID))
            .ForMember(dest => dest.SubClauseID, opt => opt.MapFrom(src => src.SubClauseID))
            .ForMember(dest => dest.Question, opt => opt.MapFrom(src => src.QuestionName))
            .ForMember(dest => dest.QuestionNumber, opt => opt.MapFrom(src => src.QuestionNumber))
            .ForMember(dest => dest.QuestionStandard, opt => opt.MapFrom(src => src.QuestionStandard))
            .ForMember(dest => dest.OriginalQuestionID, opt => opt.MapFrom(src => src.OriginalQuestionID))
            .ForMember(dest => dest.QuestionOrder, opt => opt.MapFrom(src => src.QuestionOrder))
            .ForMember(dest => dest.QuestionTotalScore, opt => opt.MapFrom(src => src.QuestionTotalScore))
            .ForMember(dest => dest.QuestionTypeID, opt => opt.MapFrom(src => src.QuestionTypeID))
            .ForMember(dest => dest.QuestionCategoryID, opt => opt.MapFrom(src => src.QuestionCategoryID))
            .ForMember(dest => dest.UnitTypeID, opt => opt.MapFrom(src => src.UnitTypeID))
            .ForMember(dest => dest.ShowSelectedReccommendations, opt => opt.MapFrom(src => src.ShowSelectedReccommendations))
            .ForMember(dest => dest.IsMultiResult, opt => opt.MapFrom(src => src.IsMultiResult))
            .ForMember(dest => dest.IsMultiComment, opt => opt.MapFrom(src => src.IsMultiComment))
            .ForMember(dest => dest.AlowComments, opt => opt.MapFrom(src => src.AlowComments))
            .ForMember(dest => dest.IsOptional, opt => opt.MapFrom(src => src.IsOptional))
            .ForMember(dest => dest.OptionalCommentsMandatory, opt => opt.MapFrom(src => src.OptionalCommentsMandatory))
            .ForMember(dest => dest.TakePhotoGraph, opt => opt.MapFrom(src => src.TakePhotoGraph))
            .ForMember(dest => dest.RecordNotes, opt => opt.MapFrom(src => src.RecordNotes))
            .ForMember(dest => dest.AllowActions, opt => opt.MapFrom(src => src.AllowActions))
            .ForMember(dest => dest.IsAutomated, opt => opt.MapFrom(src => src.IsAutomated))
            .ForMember(dest => dest.IsConsequential, opt => opt.MapFrom(src => src.IsConsequential))
            .ForMember(dest => dest.AuditNotes, opt => opt.MapFrom(src => src.AuditNotes))
            .ForMember(dest => dest.Approved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ApprovedID, opt => opt.MapFrom(src => src.ApprovedID))
            .ForMember(dest => dest.DateApproved, opt => opt.MapFrom(src => src.DateApproved))
            .ForMember(dest => dest.RiskPriorityTypeID, opt => opt.MapFrom(src => src.RiskPriorityTypeID))
            .ForMember(dest => dest.RiskID, opt => opt.MapFrom(src => src.RiskID))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
            .ForMember(dest => dest.ImpactLevel, opt => opt.MapFrom(src => src.ImpactLevel))
            .ForMember(dest => dest.UserInputGPS, opt => opt.MapFrom(src => src.UserInputGPS))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.AlwaysPromptLocations, opt => opt.MapFrom(src => src.AlwaysPromptLocations))
            .ForMember(dest => dest.SetGps, opt => opt.MapFrom(src => src.SetGps))
            .ForMember(dest => dest.ReplID, opt => opt.MapFrom(src => src.ReplID))

            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}
