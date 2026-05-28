using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.GeoLocations;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class GeoLocationProfile : Profile
{
    public GeoLocationProfile()
    {
        CreateMap<GeoLocation, GeoLocationResponse>().ReverseMap();

        CreateMap<CreateGeoLocationRequest, GeoLocation>()
            .ForMember(dest => dest.LocationID, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Active, opt => opt.Ignore())
            .ForMember(dest => dest.ReplID, opt => opt.Ignore());

        CreateMap<UpdateGeoLocationRequest, GeoLocation>()
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.ReplID, opt => opt.Ignore());
    }
}
