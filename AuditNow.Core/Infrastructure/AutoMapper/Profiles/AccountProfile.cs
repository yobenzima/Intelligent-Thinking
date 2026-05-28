using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class AccountProfile : Profile
{
    public AccountProfile()
    {
        CreateMap<Account, AccountsViewModel>()
             .ForMember(dest => dest.AccountID, opt => opt.MapFrom(src => src.AccountID))
             .ForMember(dest => dest.AccountGroupID, opt => opt.MapFrom(src => src.AccountGroupID))
            // Ensure non-null required DB fields get sensible values when VM has nulls.
            .ForMember(dest => dest.AccountName,
                       opt => opt.MapFrom(src => (src.AccountName ?? string.Empty).Trim()))
            .ForMember(dest => dest.ParentAccountID, opt => opt.MapFrom(src => src.ParentAccountID))
            .ForMember(dest => dest.Logo, opt => opt.MapFrom(src => src.Logo == null ? null : src.Logo.Trim()))
            .ForMember(dest => dest.LogoPath, opt => opt.MapFrom(src => src.LogoPath == null ? null : src.LogoPath.Trim()))
            .ForMember(dest => dest.Telephone, opt => opt.MapFrom(src => src.Telephone == null ? null : src.Telephone.Trim()))
            .ForMember(dest => dest.Fax, opt => opt.MapFrom(src => src.Fax == null ? null : src.Fax.Trim()))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email == null ? null : src.Email.Trim()))
            .ForMember(dest => dest.Website, opt => opt.MapFrom(src => src.Website == null ? null : src.Website.Trim()))
            .ForMember(dest => dest.Address1, opt => opt.MapFrom(src => (src.Address1 ?? string.Empty).Trim()))
            .ForMember(dest => dest.Address2, opt => opt.MapFrom(src => (src.Address2 ?? string.Empty).Trim()))
            .ForMember(dest => dest.Address3, opt => opt.MapFrom(src => src.Address3 == null ? null : src.Address3.Trim()))
            .ForMember(dest => dest.Address4, opt => opt.MapFrom(src => src.Address4 == null ? null : src.Address4.Trim()))
            .ForMember(dest => dest.PostCode, opt => opt.MapFrom(src => src.PostCode == null ? null : src.PostCode.Trim()))
            .ForMember(dest => dest.LastRefAutoNumber, opt => opt.MapFrom(src => src.LastRefAutoNumber))
            .ForMember(dest => dest.DateRange, opt => opt.MapFrom(src => src.DateRange))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => (src.UpdatedBy ?? string.Empty).Trim()))
            // If LastUpdated is default(DateTime) treat it as now (or remove this if you want to preserve default)
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}
