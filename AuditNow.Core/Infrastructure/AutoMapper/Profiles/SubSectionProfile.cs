using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Audits;
using AuditNow.Core.Models.ViewModels.SubSections;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class SubSectionProfile : Profile
{
    public SubSectionProfile()
    {
        CreateMap<SubSection, SubSectionViewModel>()
            .ForMember(dest => dest.SubSectionID, opt => opt.MapFrom(src => src.SubSectionID))
            .ForMember(dest => dest.SectionID, opt => opt.MapFrom(src => src.SectionID))
            .ForMember(dest => dest.SubSectionNumber, opt => opt.MapFrom(src => src.SubSectionNumber))
            .ForMember(dest => dest.SubSectionTitle, opt => opt.MapFrom(src => src.SubSectionTitle))
            .ForMember(dest => dest.Font, opt => opt.MapFrom(src => src.Font))
            .ForMember(dest => dest.FontSize, opt => opt.MapFrom(src => src.FontSize))
            .ForMember(dest => dest.FontBold, opt => opt.MapFrom(src => src.FontBold))
            .ForMember(dest => dest.FontItalic, opt => opt.MapFrom(src => src.FontItalic))
            .ForMember(dest => dest.FontUnderline, opt => opt.MapFrom(src => src.FontUnderline))
            .ForMember(dest => dest.FontColour, opt => opt.MapFrom(src => src.FontColour))
            .ForMember(dest => dest.TextAlignment, opt => opt.MapFrom(src => src.TextAlignment))
            .ForMember(dest => dest.TotalSubSectionScore, opt => opt.MapFrom(src => src.TotalSubSectionScore))
            .ForMember(dest => dest.TotalNoQuestions, opt => opt.MapFrom(src => src.TotalNoQuestions))
            .ForMember(dest => dest.ExpectedDuration, opt => opt.MapFrom(src => src.ExpectedDuration))
            .ForMember(dest => dest.OrderWithinSection, opt => opt.MapFrom(src => src.OrderWithinSection))
            .ForMember(dest => dest.Passmark, opt => opt.MapFrom(src => src.Passmark))
            .ForMember(dest => dest.IsPassMarkPercent, opt => opt.MapFrom(src => src.IsPassMarkPercent))
            .ForMember(dest => dest.IsPassCritical, opt => opt.MapFrom(src => src.IsPassCritical))  
            .ForMember(dest => dest.IsOptional, opt => opt.MapFrom(src => src.IsOptional))
            .ForMember(dest => dest.IsExcludeFromScoring, opt => opt.MapFrom(src => src.IsExcludeFromScoring))
            .ForMember(dest => dest.OptionalCommentsMandatory, opt => opt.MapFrom(src => src.OptionalCommentsMandatory))
            .ForMember(dest => dest.AuditImageID, opt => opt.MapFrom(src => src.AuditImageID))
            .ForMember(dest => dest.Plotting, opt => opt.MapFrom(src => src.Plotting))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.Approved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ApprovedID, opt => opt.MapFrom(src => src.ApprovedID))
            .ForMember(dest => dest.DateApproved, opt => opt.MapFrom(src => src.DateApproved))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.ReplID, opt => opt.MapFrom(src => src.ReplID))
            .ForMember(dest => dest.Paragraphs, opt => opt.MapFrom(src => src.Paragraphs))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}

public class SubSectionTreeProfile : Profile
{
    public SubSectionTreeProfile()
    {
        CreateMap<SubSection, SubSectionTreeDto>()
            .ForMember(dest => dest.SubSectionID, opt => opt.MapFrom(src => src.SubSectionID))
            .ForMember(dest => dest.SectionID, opt => opt.MapFrom(src => src.SectionID))
            .ForMember(dest => dest.SubSectionNumber, opt => opt.MapFrom(src => src.SubSectionNumber))
            .ForMember(dest => dest.SubSectionTitle, opt => opt.MapFrom(src => src.SubSectionTitle))
            .ForMember(dest => dest.Font, opt => opt.MapFrom(src => src.Font))
            .ForMember(dest => dest.FontSize, opt => opt.MapFrom(src => src.FontSize))
            .ForMember(dest => dest.FontBold, opt => opt.MapFrom(src => src.FontBold))
            .ForMember(dest => dest.FontItalic, opt => opt.MapFrom(src => src.FontItalic))
            .ForMember(dest => dest.FontUnderline, opt => opt.MapFrom(src => src.FontUnderline))
            .ForMember(dest => dest.FontColour, opt => opt.MapFrom(src => src.FontColour))
            .ForMember(dest => dest.TextAlignment, opt => opt.MapFrom(src => src.TextAlignment))
            .ForMember(dest => dest.TotalSubSectionScore, opt => opt.MapFrom(src => src.TotalSubSectionScore))
            .ForMember(dest => dest.TotalNoQuestions, opt => opt.MapFrom(src => src.TotalNoQuestions))
            .ForMember(dest => dest.ExpectedDuration, opt => opt.MapFrom(src => src.ExpectedDuration))
            .ForMember(dest => dest.OrderWithinSection, opt => opt.MapFrom(src => src.OrderWithinSection))
            .ForMember(dest => dest.Passmark, opt => opt.MapFrom(src => src.Passmark))
            .ForMember(dest => dest.IsPassMarkPercent, opt => opt.MapFrom(src => src.IsPassMarkPercent))
            .ForMember(dest => dest.IsPassCritical, opt => opt.MapFrom(src => src.IsPassCritical))
            .ForMember(dest => dest.IsOptional, opt => opt.MapFrom(src => src.IsOptional))
            .ForMember(dest => dest.IsExcludeFromScoring, opt => opt.MapFrom(src => src.IsExcludeFromScoring))
            .ForMember(dest => dest.OptionalCommentsMandatory, opt => opt.MapFrom(src => src.OptionalCommentsMandatory))
            .ForMember(dest => dest.AuditImageID, opt => opt.MapFrom(src => src.AuditImageID))
            .ForMember(dest => dest.Plotting, opt => opt.MapFrom(src => src.Plotting))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.Approved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ApprovedID, opt => opt.MapFrom(src => src.ApprovedID))
            .ForMember(dest => dest.DateApproved, opt => opt.MapFrom(src => src.DateApproved))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.Paragraphs, opt => opt.MapFrom(src => src.Paragraphs))
            .ForMember(dest => dest.ReplID, opt => opt.MapFrom(src => src.ReplID))

            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    } 
}