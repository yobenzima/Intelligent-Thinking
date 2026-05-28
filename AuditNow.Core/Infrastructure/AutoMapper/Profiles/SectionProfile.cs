using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Audits;
using AuditNow.Core.Models.ViewModels.Sections;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class SectionProfile : Profile
{
    public SectionProfile()
    {
        CreateMap<Section, SectionViewModel>()
            .ForMember(dest => dest.SectionID, opt => opt.MapFrom(src => src.SectionID))
            .ForMember(dest => dest.AuditID, opt => opt.MapFrom(src => src.AuditID))
            .ForMember(dest => dest.SectionNumber, opt => opt.MapFrom(src => src.SectionNumber))
            .ForMember(dest => dest.SectionTitle, opt => opt.MapFrom(src => src.SectionTitle))
            .ForMember(dest => dest.Font, opt => opt.MapFrom(src => src.Font))
            .ForMember(dest => dest.FontSize, opt => opt.MapFrom(src => src.FontSize))
            .ForMember(dest => dest.FontBold, opt => opt.MapFrom(src => src.FontBold))
            .ForMember(dest => dest.FontItalic, opt => opt.MapFrom(src => src.FontItalic))
            .ForMember(dest => dest.FontUnderline, opt => opt.MapFrom(src => src.FontUnderline))
            .ForMember(dest => dest.FontColour, opt => opt.MapFrom(src => src.FontColour))
            .ForMember(dest => dest.TextAlignment, opt => opt.MapFrom(src => src.TextAlignment))
            .ForMember(dest => dest.TotalSectionScore, opt => opt.MapFrom(src => src.TotalSectionScore))
            .ForMember(dest => dest.TotalNoQuestions, opt => opt.MapFrom(src => src.TotalNoQuestions))
            .ForMember(dest => dest.ExpectedDuration, opt => opt.MapFrom(src => src.ExpectedDuration))
            .ForMember(dest => dest.OrderWithinAudit, opt => opt.MapFrom(src => src.OrderWithinAudit))
            .ForMember(dest => dest.Passmark, opt => opt.MapFrom(src => src.Passmark))
            .ForMember(dest => dest.IsPassMarkPercent, opt => opt.MapFrom(src => src.IsPassMarkPercent))
            .ForMember(dest => dest.IsPassCritical, opt => opt.MapFrom(src => src.IsPassCritical))
            .ForMember(dest => dest.IsOptional, opt => opt.MapFrom(src => src.IsOptional))
            .ForMember(dest => dest.IsExcludeFromScoring, opt => opt.MapFrom(src => src.IsExcludeFromScoring))
            .ForMember(dest => dest.OptionalCommentsMandatory, opt => opt.MapFrom(src => src.OptionalCommentsMandatory))
            .ForMember(dest => dest.SectionWeight, opt => opt.MapFrom(src => src.SectionWeight))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.Approved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ApprovedID, opt => opt.MapFrom(src => src.ApprovedID))
            .ForMember(dest => dest.AuditImageID, opt => opt.MapFrom(src => src.AuditImageID))
            .ForMember(dest => dest.Plotting, opt => opt.MapFrom(src => src.Plotting))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.SubSections, opt => opt.MapFrom(src => src.SubSections))

            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}

public class SectionTreeProfile : Profile
{
    public SectionTreeProfile()
    {
        CreateMap<Section, SectionTreeDto>()
            .ForMember(dest => dest.SectionID, opt => opt.MapFrom(src => src.SectionID))
            .ForMember(dest => dest.AuditID, opt => opt.MapFrom(src => src.AuditID))
            .ForMember(dest => dest.SectionNumber, opt => opt.MapFrom(src => src.SectionNumber))
            .ForMember(dest => dest.SectionTitle, opt => opt.MapFrom(src => src.SectionTitle))
            .ForMember(dest => dest.Font, opt => opt.MapFrom(src => src.Font))
            .ForMember(dest => dest.FontSize, opt => opt.MapFrom(src => src.FontSize))
            .ForMember(dest => dest.FontBold, opt => opt.MapFrom(src => src.FontBold))
            .ForMember(dest => dest.FontItalic, opt => opt.MapFrom(src => src.FontItalic))
            .ForMember(dest => dest.FontUnderline, opt => opt.MapFrom(src => src.FontUnderline))
            .ForMember(dest => dest.FontColour, opt => opt.MapFrom(src => src.FontColour))
            .ForMember(dest => dest.TextAlignment, opt => opt.MapFrom(src => src.TextAlignment))
            .ForMember(dest => dest.TotalSectionScore, opt => opt.MapFrom(src => src.TotalSectionScore))
            .ForMember(dest => dest.TotalNoQuestions, opt => opt.MapFrom(src => src.TotalNoQuestions))
            .ForMember(dest => dest.ExpectedDuration, opt => opt.MapFrom(src => src.ExpectedDuration))
            .ForMember(dest => dest.OrderWithinAudit, opt => opt.MapFrom(src => src.OrderWithinAudit))
            .ForMember(dest => dest.Passmark, opt => opt.MapFrom(src => src.Passmark))
            .ForMember(dest => dest.IsPassMarkPercent, opt => opt.MapFrom(src => src.IsPassMarkPercent))
            .ForMember(dest => dest.IsPassCritical, opt => opt.MapFrom(src => src.IsPassCritical))
            .ForMember(dest => dest.IsOptional, opt => opt.MapFrom(src => src.IsOptional))
            .ForMember(dest => dest.IsExcludeFromScoring, opt => opt.MapFrom(src => src.IsExcludeFromScoring))
            .ForMember(dest => dest.OptionalCommentsMandatory, opt => opt.MapFrom(src => src.OptionalCommentsMandatory))
            .ForMember(dest => dest.SectionWeight, opt => opt.MapFrom(src => src.SectionWeight))
             .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.Approved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ApprovedID, opt => opt.MapFrom(src => src.ApprovedID))
            .ForMember(dest => dest.AuditImageID, opt => opt.MapFrom(src => src.AuditImageID))
            .ForMember(dest => dest.Plotting, opt => opt.MapFrom(src => src.Plotting))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.SubSections, opt => opt.MapFrom(src => src.SubSections));
    }
}

