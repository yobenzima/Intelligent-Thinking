using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.ProductGroups;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class ProductGroupProfile : Profile
{
    public ProductGroupProfile()
    {
        CreateMap<ProductGroup, ProductGroupResponse>().ReverseMap();

        CreateMap<CreateProductGroupRequest, ProductGroup>()
            .ForMember(dest => dest.ProductGroupID, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Active, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<UpdateProductGroupRequest, ProductGroup>()
            .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ReverseMap();
    }
}
