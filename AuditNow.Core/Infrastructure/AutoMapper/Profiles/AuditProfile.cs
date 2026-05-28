using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Audits;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class AuditProfile : Profile
{
    public AuditProfile()
    {
        CreateMap<Audit, AuditViewModel>()
            .ForMember(dest => dest.FontSize, opt => opt.MapFrom(src => src.FontSize ?? 0))
            .ForMember(dest => dest.FontBold, opt => opt.MapFrom(src => src.FontBold ?? false))
            .ForMember(dest => dest.FontItalic, opt => opt.MapFrom(src => src.FontItalic ?? false))
            .ForMember(dest => dest.FontUnderline, opt => opt.MapFrom(src => src.FontUnderline ?? false))
            .ForMember(dest => dest.FontColour, opt => opt.MapFrom(src => src.FontColour ?? 0))
            .ForMember(dest => dest.AuditRepresentativeRequired, opt => opt.MapFrom(src => src.AuditRepresentativeRequired ?? false))
            .ForMember(dest => dest.AuditSignOffRequired, opt => opt.MapFrom(src => src.AuditSignOffRequired ?? false))
            .ForMember(dest => dest.UserSignsOffAudit, opt => opt.MapFrom(src => src.UserSignsOffAudit ?? false))
            .ForMember(dest => dest.RepresentativeIsContact, opt => opt.MapFrom(src => src.RepresentativeIsContact ?? false))
            .ForMember(dest => dest.SignOffIsContact, opt => opt.MapFrom(src => src.SignOffIsContact ?? false))
            .ForMember(dest => dest.ExpectedDuration, opt => opt.MapFrom(src => src.ExpectedDuration ?? 0))
            .ForMember(dest => dest.IsPassMarkPercent, opt => opt.MapFrom(src => src.IsPassMarkPercent ?? false))
            .ForMember(dest => dest.IsAllowAutoApprove, opt => opt.MapFrom(src => src.IsAllowAutoApprove ?? false))
            .ForMember(dest => dest.IsAllowApproveNoSampling, opt => opt.MapFrom(src => src.IsAllowApproveNoSampling ?? false))
            .ForMember(dest => dest.UseSectionWeights, opt => opt.MapFrom(src => src.UseSectionWeights ?? false))
            .ForMember(dest => dest.UseImage, opt => opt.MapFrom(src => src.UseImage ?? false))
            .ForMember(dest => dest.AutoComplete, opt => opt.MapFrom(src => src.AutoComplete ?? false))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated ?? DateTime.Now))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.Sections, opt => opt.MapFrom(src => src.Sections))

            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap(); 
    }
}

public class AuditTreeProfile : Profile
{
    public AuditTreeProfile()
    {
        CreateMap<Audit, AuditTreeDto>()
            .ForMember(dest => dest.FontSize, opt => opt.MapFrom(src => src.FontSize ?? 0))
            .ForMember(dest => dest.FontBold, opt => opt.MapFrom(src => src.FontBold ?? false))
            .ForMember(dest => dest.FontItalic, opt => opt.MapFrom(src => src.FontItalic ?? false))
            .ForMember(dest => dest.FontUnderline, opt => opt.MapFrom(src => src.FontUnderline ?? false))
            .ForMember(dest => dest.FontColour, opt => opt.MapFrom(src => src.FontColour ?? 0))
            .ForMember(dest => dest.AuditRepresentativeRequired, opt => opt.MapFrom(src => src.AuditRepresentativeRequired ?? false))
            .ForMember(dest => dest.AuditSignOffRequired, opt => opt.MapFrom(src => src.AuditSignOffRequired ?? false))
            .ForMember(dest => dest.UserSignsOffAudit, opt => opt.MapFrom(src => src.UserSignsOffAudit ?? false))
            .ForMember(dest => dest.RepresentativeIsContact, opt => opt.MapFrom(src => src.RepresentativeIsContact ?? false))
            .ForMember(dest => dest.SignOffIsContact, opt => opt.MapFrom(src => src.SignOffIsContact ?? false))
            .ForMember(dest => dest.ExpectedDuration, opt => opt.MapFrom(src => src.ExpectedDuration ?? 0))
            .ForMember(dest => dest.IsPassMarkPercent, opt => opt.MapFrom(src => src.IsPassMarkPercent ?? false))
            .ForMember(dest => dest.IsAllowAutoApprove, opt => opt.MapFrom(src => src.IsAllowAutoApprove ?? false))
            .ForMember(dest => dest.IsAllowApproveNoSampling, opt => opt.MapFrom(src => src.IsAllowApproveNoSampling ?? false))
            .ForMember(dest => dest.UseSectionWeights, opt => opt.MapFrom(src => src.UseSectionWeights ?? false))
            .ForMember(dest => dest.UseImage, opt => opt.MapFrom(src => src.UseImage ?? false))
            .ForMember(dest => dest.AutoComplete, opt => opt.MapFrom(src => src.AutoComplete ?? false))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated ?? DateTime.Now))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.Sections, opt => opt.MapFrom(src => src.Sections))

            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}
