using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Dropdowns;
using AuditNow.Core.Models.ViewModels.Handhelds;

using System;
using System.Collections.Generic;
using System.Text;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class HandheldsProfile : Profile
{
    public HandheldsProfile()
    {
        // CreateMap for Handheld and HandheldResponse
        CreateMap<Handheld, HandheldResponse>()
            .ForMember(dest => dest.HandheldID, opt => opt.MapFrom(src => src.HandheldID))
            .ForMember(dest => dest.HandheldName, opt => opt.MapFrom(src => src.HandheldName))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ReverseMap();

        // CreateMap for CreateHandheldRequest to Handheld
        CreateMap<CreateHandheldRequest, Handheld>()
        .ForMember(dest => dest.HandheldName, opt => opt.MapFrom(src => src.HandheldName))
        .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
        .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
        .ReverseMap();

        // CreateMap for UpdateHandheldRequest to Handheld
        CreateMap<UpdateHandheldRequest, Handheld>()
            .ForMember(dest => dest.HandheldID, opt => opt.MapFrom(src => src.HandheldID))
            .ForMember(dest => dest.HandheldName, opt => opt.MapFrom(src => src.HandheldName))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ReverseMap();

        // CreateMap for Handheld and HandheldViewModel
        CreateMap<Handheld, HandheldViewModel>()
            .ForMember(dest => dest.HandheldID, opt => opt.MapFrom(src => src.HandheldID))
            .ForMember(dest => dest.HandheldName, opt => opt.MapFrom(src => src.HandheldName))
            .ReverseMap();
    }
}
