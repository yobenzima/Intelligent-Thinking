using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Audits;
using AuditNow.Core.Models.ViewModels.Paragraphs;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class ParagraphsProfile: Profile
{
    public ParagraphsProfile()
    {
        CreateMap<Paragraph, ParagraphViewModel>()
            .ForMember(dest => dest.ParagraphID, opt => opt.MapFrom(src => src.ParagraphID))
            .ForMember(dest => dest.SubSectionID, opt => opt.MapFrom(src => src.SubSectionID))
            .ForMember(dest => dest.ParagraphNumber, opt => opt.MapFrom(src => src.ParagraphNumber))
            .ForMember(dest => dest.ParagraphTitle, opt => opt.MapFrom(src => src.ParagraphTitle))
            .ForMember(dest => dest.ParagraphName, opt => opt.MapFrom(src => src.ParagraphName))
            .ForMember(dest => dest.TitleFont, opt => opt.MapFrom(src => src.TitleFont))
            .ForMember(dest => dest.TitleFontSize, opt => opt.MapFrom(src => src.TitleFontSize))
            .ForMember(dest => dest.TitleFontBold, opt => opt.MapFrom(src => src.TitleFontBold))
            .ForMember(dest => dest.TitleFontItalic, opt => opt.MapFrom(src => src.TitleFontItalic))
            .ForMember(dest => dest.TitleFontUnderlined, opt => opt.MapFrom(src => src.TitleFontUnderlined))
            .ForMember(dest => dest.TotalParagraphScore, opt => opt.MapFrom(src => src.TotalParagraphScore))
            .ForMember(dest => dest.OrderWithinSubSection, opt => opt.MapFrom(src => src.OrderWithinSubSection))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.Approved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ApprovedID, opt => opt.MapFrom(src => src.ApprovedID))
            .ForMember(dest => dest.DateApproved, opt => opt.MapFrom(src => src.DateApproved))

            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}

public class ParagraphTreeProfile : Profile
{
    public ParagraphTreeProfile()
    {
        CreateMap<Paragraph, ParagraphTreeDto>()
            .ForMember(dest => dest.ParagraphID, opt => opt.MapFrom(src => src.ParagraphID))
            .ForMember(dest => dest.SubSectionID, opt => opt.MapFrom(src => src.SubSectionID))
            .ForMember(dest => dest.ParagraphNumber, opt => opt.MapFrom(src => src.ParagraphNumber))
            .ForMember(dest => dest.ParagraphTitle, opt => opt.MapFrom(src => src.ParagraphTitle))
            .ForMember(dest => dest.ParagraphName, opt => opt.MapFrom(src => src.ParagraphName))
            .ForMember(dest => dest.TitleFont, opt => opt.MapFrom(src => src.TitleFont))
            .ForMember(dest => dest.TitleFontSize, opt => opt.MapFrom(src => src.TitleFontSize))
            .ForMember(dest => dest.TitleFontBold, opt => opt.MapFrom(src => src.TitleFontBold))
            .ForMember(dest => dest.TitleFontItalic, opt => opt.MapFrom(src => src.TitleFontItalic))
            .ForMember(dest => dest.TitleFontUnderlined, opt => opt.MapFrom(src => src.TitleFontUnderlined))
            .ForMember(dest => dest.TotalParagraphScore, opt => opt.MapFrom(src => src.TotalParagraphScore))
            .ForMember(dest => dest.OrderWithinSubSection, opt => opt.MapFrom(src => src.OrderWithinSubSection))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.Approved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ApprovedID, opt => opt.MapFrom(src => src.ApprovedID))
            .ForMember(dest => dest.DateApproved, opt => opt.MapFrom(src => src.DateApproved))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.Clauses, opt => opt.MapFrom(src => src.Clauses))

            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}
