using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.AuditGroup;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class AuditGroupProfile : Profile
{
    public AuditGroupProfile()
    {
        // Entity to Response (for queries)
        // NEW: Add mapping to AuditGroupResponse
        CreateMap<AuditGroup, AuditGroupResponse>()
            .ForMember(dest => dest.AuditGroupName, opt => opt.MapFrom(src => src.AuditGroupName))
            .ForMember(dest => dest.AuditGroupID, opt => opt.MapFrom(src => src.AuditGroupID))
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy));

        // Create Request to Entity
        CreateMap<CreateAuditGroupRequest, AuditGroup>()
            .ForMember(dest => dest.AuditGroupID, opt => opt.Ignore())
            .ForMember(dest => dest.AuditGroupName, opt => opt.MapFrom(src => src.AuditGroupName))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(_ => true))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(_ => DateTime.Now))
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set in controller

        // Update Request to Entity
        CreateMap<UpdateAuditGroupRequest, AuditGroup>()
            .ForMember(dest => dest.AuditGroupName, opt => opt.MapFrom(src => src.AuditGroupName))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(_ => DateTime.Now))
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set in controller

        // Kept for backwards compatibility and general mapping needs (e.g. if you want to map entity to VM for editing)
        // TODO: Remove after refactoring to use specific request/response mappings and ensure all code uses those instead of this more general mapping.
        CreateMap<AuditGroup, AuditGroupViewModel>()
            // Ensure non-null required DB fields get sensible values when VM has nulls.
            .ForMember(dest => dest.AuditGroup,
                       opt => opt.MapFrom(src => (src.AuditGroupName ?? string.Empty).Trim()))
            .ForMember(dest => dest.UpdatedBy,
                       opt => opt.MapFrom(src => (src.UpdatedBy ?? string.Empty).Trim()))
            // If LastUpdated is default(DateTime) treat it as now (or remove this if you want to preserve default)
            .ForMember(dest => dest.LastUpdated,
                       opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
            .ForMember(dest => dest.Comments,
                       opt => opt.MapFrom(src => src.Comments == null ? null : src.Comments.Trim()))
            .ForMember(dest => dest.Active,
                       opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.AuditGroupID,
                       opt => opt.MapFrom(src => src.AuditGroupID))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}
