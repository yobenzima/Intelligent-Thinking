using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class AccountGroupProfile : Profile
{
    public AccountGroupProfile()
    {
        // CreateMap<Source, Destination>();
        CreateMap<AccountGroup, AccountGroupViewModel>()
                .ForMember(dest => dest.AccountGroupID, opt => opt.MapFrom(src => src.AccountGroupID))
                // Ensure non-null required DB fields get sensible values when VM has nulls.
                .ForMember(dest => dest.AccountGroup,
                            opt => opt.MapFrom(src => (src.AccountGroupName ?? string.Empty).Trim()))
                .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments == null ? null : src.Comments.Trim()))
                .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
                .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => (src.UpdatedBy ?? string.Empty).Trim()))
                // If LastUpdated is default(DateTime) treat it as now (or remove this if you want to preserve default)
                .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
                // ReverseMap so mapping goes both ways (entity -> view model too)
                .ReverseMap();
    }
}
