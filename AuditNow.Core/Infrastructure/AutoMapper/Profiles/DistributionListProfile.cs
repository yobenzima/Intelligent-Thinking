using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.AuditGroup;
using AuditNow.Core.Models.ViewModels.DistributionLists;

using System;
using System.Collections.Generic;
using System.Text;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class DistributionListProfile : Profile
{
    public DistributionListProfile()
    {
        CreateMap<DistributionList, DistributionListResponse>()
             .ForMember(dest => dest.DistributionListID, opt => opt.MapFrom(src => src.DistributionListID))
             .ForMember(dest => dest.DistributionListName, opt => opt.MapFrom(src => src.DistributionListName == null ? string.Empty : src.DistributionListName.Trim()))
             .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description == null ? null : src.Description.Trim()))
             .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated == default ? DateTime.Now : src.LastUpdated))
             .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy == null ? string.Empty : src.UpdatedBy.Trim()))
             .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
             // ReverseMap so mapping goes both ways (entity -> view model too)
             .ReverseMap();

        // Create Request to Entity
        CreateMap<CreateDistributionListRequest, DistributionList>()
            .ForMember(dest => dest.DistributionListID, opt => opt.Ignore())
            .ForMember(dest => dest.DistributionListName, opt => opt.MapFrom(src => src.DistributionListName))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(_ => true))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(_ => DateTime.Now))
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set in controller

        // Update Request to Entity
        CreateMap<UpdateDistributionListRequest, DistributionList>()
            .ForMember(dest => dest.DistributionListName, opt => opt.MapFrom(src => src.DistributionListName))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(_ => true))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(_ => DateTime.Now))
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set in controller
    }
}
