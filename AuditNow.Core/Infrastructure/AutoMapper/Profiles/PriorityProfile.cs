using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;
using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class PriorityProfile : Profile
{
    public PriorityProfile()
    {
        CreateMap<Priority, PriorityViewModel>()
             .ForMember(dest => dest.PriorityID, opt => opt.MapFrom(src => src.PriorityID))
             .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => (src.PriorityName ?? string.Empty).Trim()))
             .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description == null ? null : src.Description.Trim()))
             .ForMember(dest => dest.TimeToEscalate, opt => opt.MapFrom(src => src.TimeToEscalate))
             .ForMember(dest => dest.RiskPriorityTypeID, opt => opt.MapFrom(src => src.RiskPriorityTypeID))
             .ForMember(dest => dest.OrderBy, opt => opt.MapFrom(src => src.OrderBy))
             .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy == null ? null : src.UpdatedBy.Trim()))
             .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
             .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
             // ReverseMap so mapping goes both ways (entity -> view model too)
             .ReverseMap();
    }
}
