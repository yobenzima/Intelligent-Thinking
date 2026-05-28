using System;
using System.Collections.Generic;
using System.Text;

using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.BusinessTypes;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class BusinessTypeProfile : Profile
{
    public BusinessTypeProfile()
    {
        CreateMap<BusinessType, BusinessTypeResponse>()
            .ForMember(dest => dest.BusinessTypeID, opt => opt.MapFrom(src => src.BusinessTypeID))
            .ForMember(dest => dest.ParentBusinessTypeID, opt => opt.MapFrom(src => src.ParentBusinessTypeID))
            .ForMember(dest => dest.BusinessTypeName, opt => opt.MapFrom(src => src.BusinessTypeName))
            .ForMember(dest => dest.LogIncidents, opt => opt.MapFrom(src => src.LogIncidents))
            .ForMember(dest => dest.LogIncidentsClosed, opt => opt.MapFrom(src => src.LogIncidentsClosed))
            .ForMember(dest => dest.LogIncidentsByDepartment, opt => opt.MapFrom(src => src.LogIncidentsByDepartment))
            .ForMember(dest => dest.AutoApprove, opt => opt.MapFrom(src => src.AutoApprove))
            .ForMember(dest => dest.AutoMailAuditor, opt => opt.MapFrom(src => src.AutoMailAuditor))
            .ForMember(dest => dest.AutoMailAccountMain, opt => opt.MapFrom(src => src.AutoMailAccountMain))
            .ForMember(dest => dest.AutoMailSiteMain, opt => opt.MapFrom(src => src.AutoMailSiteMain))
            .ForMember(dest => dest.AutoMailSiteList, opt => opt.MapFrom(src => src.AutoMailSiteList))
            .ForMember(dest => dest.SiteScheduledNotification, opt => opt.MapFrom(src => src.SiteScheduledNotification))
            .ForMember(dest => dest.AuditIncompleteNotification, opt => opt.MapFrom(src => src.AuditIncompleteNotification))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ReverseMap(); // Allow mapping back from Response to Entity if needed

        CreateMap<CreateBusinessTypeRequest, BusinessType>()
            .ForMember(dest => dest.BusinessTypeID, opt => opt.Ignore())
            .ForMember(dest => dest.ParentBusinessTypeID, opt => opt.MapFrom(src => src.ParentBusinessTypeID))
            .ForMember(dest => dest.ParentBusinessTypeID, opt => opt.NullSubstitute(0)) // 0 or any default
            .ForMember(dest => dest.BusinessTypeName, opt => opt.MapFrom(src => src.BusinessTypeName))
            .ForMember(dest => dest.LogIncidents, opt => opt.MapFrom(src => src.LogIncidents))
            .ForMember(dest => dest.LogIncidentsClosed, opt => opt.MapFrom(src => src.LogIncidentsClosed))
            .ForMember(dest => dest.LogIncidentsByDepartment, opt => opt.MapFrom(src => src.LogIncidentsByDepartment))
            .ForMember(dest => dest.AutoApprove, opt => opt.MapFrom(src => src.AutoApprove))
            .ForMember(dest => dest.AutoMailAuditor, opt => opt.MapFrom(src => src.AutoMailAuditor))
            .ForMember(dest => dest.AutoMailAccountMain, opt => opt.MapFrom(src => src.AutoMailAccountMain))
            .ForMember(dest => dest.AutoMailSiteMain, opt => opt.MapFrom(src => src.AutoMailSiteMain))
            .ForMember(dest => dest.AutoMailSiteList, opt => opt.MapFrom(src => src.AutoMailSiteList))
            .ForMember(dest => dest.SiteScheduledNotification, opt => opt.MapFrom(src => src.SiteScheduledNotification))
            .ForMember(dest => dest.AuditIncompleteNotification, opt => opt.MapFrom(src => src.AuditIncompleteNotification))
            .ReverseMap(); // Allow mapping back from Entity to Create Request if needed

        CreateMap<UpdateBusinessTypeRequest, BusinessType>()
            .ForMember(dest => dest.BusinessTypeID, opt => opt.MapFrom(src => src.BusinessTypeID))
            .ForMember(dest => dest.ParentBusinessTypeID, opt => opt.MapFrom(src => src.ParentBusinessTypeID))
            .ForMember(dest => dest.ParentBusinessTypeID, opt => opt.NullSubstitute(0)) // 0 or any default
            .ForMember(dest => dest.BusinessTypeName, opt => opt.MapFrom(src => src.BusinessTypeName))
            .ForMember(dest => dest.LogIncidents, opt => opt.MapFrom(src => src.LogIncidents))
            .ForMember(dest => dest.LogIncidentsClosed, opt => opt.MapFrom(src => src.LogIncidentsClosed))
            .ForMember(dest => dest.LogIncidentsByDepartment, opt => opt.MapFrom(src => src.LogIncidentsByDepartment))
            .ForMember(dest => dest.AutoApprove, opt => opt.MapFrom(src => src.AutoApprove))
            .ForMember(dest => dest.AutoMailAuditor, opt => opt.MapFrom(src => src.AutoMailAuditor))
            .ForMember(dest => dest.AutoMailAccountMain, opt => opt.MapFrom(src => src.AutoMailAccountMain))
            .ForMember(dest => dest.AutoMailSiteMain, opt => opt.MapFrom(src => src.AutoMailSiteMain))
            .ForMember(dest => dest.AutoMailSiteList, opt => opt.MapFrom(src => src.AutoMailSiteList))
            .ForMember(dest => dest.SiteScheduledNotification, opt => opt.MapFrom(src => src.SiteScheduledNotification))
            .ForMember(dest => dest.AuditIncompleteNotification, opt => opt.MapFrom(src => src.AuditIncompleteNotification))
            .ReverseMap(); // Allow mapping back from Entity to Update Request if needed

        CreateMap<BusinessTypeResponse, BusinessType>()
            .ForMember(dest => dest.BusinessTypeID, opt => opt.MapFrom(src => src.BusinessTypeID))
            .ForMember(dest => dest.ParentBusinessTypeID, opt => opt.MapFrom(src => src.ParentBusinessTypeID))
            .ForMember(dest => dest.ParentBusinessTypeID, opt => opt.NullSubstitute(0)) // 0 or any default
            .ForMember(dest => dest.BusinessTypeName, opt => opt.MapFrom(src => src.BusinessTypeName))
            .ForMember(dest => dest.LogIncidents, opt => opt.MapFrom(src => src.LogIncidents))
            .ForMember(dest => dest.LogIncidentsClosed, opt => opt.MapFrom(src => src.LogIncidentsClosed))
            .ForMember(dest => dest.LogIncidentsByDepartment, opt => opt.MapFrom(src => src.LogIncidentsByDepartment))
            .ForMember(dest => dest.AutoApprove, opt => opt.MapFrom(src => src.AutoApprove))
            .ForMember(dest => dest.AutoMailAuditor, opt => opt.MapFrom(src => src.AutoMailAuditor))
            .ForMember(dest => dest.AutoMailAccountMain, opt => opt.MapFrom(src => src.AutoMailAccountMain))
            .ForMember(dest => dest.AutoMailSiteMain, opt => opt.MapFrom(src => src.AutoMailSiteMain))
            .ForMember(dest => dest.AutoMailSiteList, opt => opt.MapFrom(src => src.AutoMailSiteList))
            .ForMember(dest => dest.SiteScheduledNotification, opt => opt.MapFrom(src => src.SiteScheduledNotification))
            .ForMember(dest => dest.AuditIncompleteNotification, opt => opt.MapFrom(src => src.AuditIncompleteNotification))
            .ReverseMap(); // Allow mapping back from Entity to Update View if needed
    }
}
