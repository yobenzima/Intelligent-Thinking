using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.ReportProfiles;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class ReportProfileProfile : Profile
{
    public ReportProfileProfile()
    {
        CreateMap<ReportProfile, Models.ViewModels.ReportProfileViewModel>()
            // Ensure non-null required DB fields get sensible values when VM has nulls.
            .ForMember(dest => dest.ReportProfileID,
                       opt => opt.MapFrom(src => (src.ReportProfileID)))
            .ForMember(dest => dest.ReportProfile,
                       opt => opt.MapFrom(src => (src.ReportProfileName ?? string.Empty).Trim()))
            .ForMember(dest => dest.Description,
                       opt => opt.MapFrom(src => src.Description == null ? null : src.Description.Trim()))
            // If LastUpdated is default(DateTime) treat it as now (or remove this if you want to preserve default)
            .ForMember(dest => dest.LastUpdated,
                       opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy,
                       opt => opt.MapFrom(src => src.UpdatedBy == null ? null : src.UpdatedBy.Trim()))
            .ForMember(dest => dest.Active,
                       opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        CreateMap<ReportProfile, ReportProfileResponse>()
            // Ensure non-null required DB fields get sensible values when VM has nulls.
            .ForMember(dest => dest.ReportProfileID,
                       opt => opt.MapFrom(src => (src.ReportProfileID)))
            .ForMember(dest => dest.ReportProfileName,
                       opt => opt.MapFrom(src => (src.ReportProfileName ?? string.Empty).Trim()))
            .ForMember(dest => dest.Description,
                       opt => opt.MapFrom(src => src.Description == null ? null : src.Description.Trim()))
            // If LastUpdated is default(DateTime) treat it as now (or remove this if you want to preserve default)
            .ForMember(dest => dest.LastUpdated,
                       opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy,
                       opt => opt.MapFrom(src => src.UpdatedBy == null ? null : src.UpdatedBy.Trim()))
            .ForMember(dest => dest.Active,
                       opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        CreateMap<ReportProfile, CreateReportProfileRequest>()
            // Ensure non-null required DB fields get sensible values when VM has nulls.
            .ForMember(dest => dest.ReportProfileName,
                       opt => opt.MapFrom(src => (src.ReportProfileName ?? string.Empty).Trim()))
            .ForMember(dest => dest.Description,
                       opt => opt.MapFrom(src => src.Description == null ? null : src.Description.Trim()))
            // If LastUpdated is default(DateTime) treat it as now (or remove this if you want to preserve default)
            .ForMember(dest => dest.LastUpdated,
                       opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy,
                       opt => opt.MapFrom(src => src.UpdatedBy == null ? null : src.UpdatedBy.Trim()))
            .ForMember(dest => dest.Active,
                       opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();

        CreateMap<ReportProfile, UpdateReportProfileRequest>()
            // Ensure non-null required DB fields get sensible values when VM has nulls.
            .ForMember(dest => dest.ReportProfileID,
                       opt => opt.MapFrom(src => (src.ReportProfileID)))
            // Ensure non-null required DB fields get sensible values when VM has nulls.
            .ForMember(dest => dest.ReportProfileName,
                       opt => opt.MapFrom(src => (src.ReportProfileName ?? string.Empty).Trim()))
            .ForMember(dest => dest.Description,
                       opt => opt.MapFrom(src => src.Description == null ? null : src.Description.Trim()))
            // If LastUpdated is default(DateTime) treat it as now (or remove this if you want to preserve default)
            .ForMember(dest => dest.LastUpdated,
                       opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy,
                       opt => opt.MapFrom(src => src.UpdatedBy == null ? null : src.UpdatedBy.Trim()))
            .ForMember(dest => dest.Active,
                       opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}
