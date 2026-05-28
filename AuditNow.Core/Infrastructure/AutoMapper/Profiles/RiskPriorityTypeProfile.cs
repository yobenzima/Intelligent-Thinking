using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;
using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class RiskPriorityTypeProfile : Profile
{
    public RiskPriorityTypeProfile()
    {
        CreateMap<RiskPriorityType, RiskPriorityTypeViewModel>()
             .ForMember(dest => dest.RiskPriorityTypeID, opt => opt.MapFrom(src => src.RiskPriorityTypeID))
             .ForMember(dest => dest.RiskPriority, opt => opt.MapFrom(src => (src.RiskPriority ?? string.Empty).Trim()))
             .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description == null ? null : src.Description.Trim()))
             .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy == null ? null : src.UpdatedBy.Trim()))
             .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
             .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
             // ReverseMap so mapping goes both ways (entity -> view model too)
             .ReverseMap();
    }
}
