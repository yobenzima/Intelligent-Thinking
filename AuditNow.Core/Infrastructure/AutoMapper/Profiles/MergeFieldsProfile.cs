using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.MergeFields;

using System;
using System.Collections.Generic;
using System.Text;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class MergeFieldsProfile : Profile
{
    public MergeFieldsProfile()
    {
            CreateMap<MergeField, MergeFieldResponse>()
                .ForMember(dest => dest.MergeFieldID, opt => opt.MapFrom(src => src.MergeFieldID))
                .ForMember(dest => dest.MergeFieldName, opt => opt.MapFrom(src => src.MergeFieldName ?? string.Empty))
                .ForMember(dest => dest.Table, opt => opt.MapFrom(src => src.Table ?? string.Empty))
                .ForMember(dest => dest.Field, opt => opt.MapFrom(src => src.Field ?? string.Empty))
                .ForMember(dest => dest.Query, opt => opt.MapFrom(src => src.Query))
                .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated ?? DateTime.Now))
                .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
                // ReverseMap so mapping goes both ways (entity -> view model too)
                .ReverseMap();

            CreateMap<CreateMergeFieldRequest, MergeField>()
                .ForMember(dest => dest.MergeFieldName, opt => opt.MapFrom(src => src.MergeFieldName ?? string.Empty))
                .ForMember(dest => dest.Table, opt => opt.MapFrom(src => src.Table ?? string.Empty))
                .ForMember(dest => dest.Field, opt => opt.MapFrom(src => src.Field ?? string.Empty))
                .ForMember(dest => dest.Query, opt => opt.MapFrom(src => src.Query))
                // ReverseMap so mapping goes both ways (entity -> view model too)
                .ReverseMap();

            CreateMap<UpdateMergeFieldRequest, MergeField>()
                .ForMember(dest => dest.MergeFieldID, opt => opt.MapFrom(src => src.MergeFieldID))
                .ForMember(dest => dest.MergeFieldName, opt => opt.MapFrom(src => src.MergeFieldName ?? string.Empty))
                .ForMember(dest => dest.Table, opt => opt.MapFrom(src => src.Table ?? string.Empty))
                .ForMember(dest => dest.Field, opt => opt.MapFrom(src => src.Field ?? string.Empty))
                .ForMember(dest => dest.Query, opt => opt.MapFrom(src => src.Query))
                .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
                // ReverseMap so mapping goes both ways (entity -> view model too)
                .ReverseMap();
    }
}
