using System;
using System.Collections.Generic;
using System.Text;

using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.AffectedParties;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class AffectedPartyProfile : Profile
{
    public AffectedPartyProfile()
    {
        // Entity to Response (for queries)
        CreateMap<AffectedParty, AffectedPartyResponse>()
            .ForMember(dest => dest.AffectedPartyID, opt => opt.MapFrom(src => src.AffectedPartyID))
            .ForMember(dest => dest.AffectedPartyName, opt => opt.MapFrom(src => src.AffectedPartyName))
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ReverseMap(); // Allow mapping back from Response to Entity if needed

        // Create Request to Entity
        CreateMap<CreateAffectedPartyRequest, AffectedParty>()
            .ForMember(dest => dest.AffectedPartyID, opt => opt.Ignore())
            .ForMember(dest => dest.AffectedPartyName, opt => opt.MapFrom(src => src.AffectedPartyName))
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments))
            .ReverseMap(); // Allow mapping back from Entity to Create Request if needed

        // Update Request to Entity
        CreateMap<UpdateAffectedPartyRequest, AffectedParty>()
            .ForMember(dest => dest.AffectedPartyID, opt => opt.MapFrom(src => src.AffectedPartyID))
            .ForMember(dest => dest.AffectedPartyName, opt => opt.MapFrom(src => src.AffectedPartyName))
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ReverseMap(); // Allow mapping back from Entity to Create Request if needed
    }
}
