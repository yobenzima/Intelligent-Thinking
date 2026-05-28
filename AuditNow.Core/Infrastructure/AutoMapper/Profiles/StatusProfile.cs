using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Statuses;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class StatusProfile : Profile
{
    public StatusProfile()
    {
        CreateMap<Status, StatusResponse>().ReverseMap();

        CreateMap<CreateStatusRequest, Status>()
            .ForMember(dest => dest.StatusID, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Active, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<UpdateStatusRequest, Status>()
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ReverseMap();
    }
}
