using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.EmailTemplates;

using System;
using System.Collections.Generic;
using System.Text;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class EmailTemplateProfile : Profile 
{
    public EmailTemplateProfile()
    {
        CreateMap<EmailTemplate, EmailTemplateResponse>()
            .ForMember(dest => dest.EmailTemplateID, opt => opt.MapFrom(src => src.EmailTemplateID))
            .ForMember(dest => dest.EmailTemplateName, opt => opt.MapFrom(src => src.EmailTemplateName))
            .ForMember(dest => dest.EmailTemplateSubject, opt => opt.MapFrom(src => src.EmailTemplateSubject))
            .ForMember(dest => dest.EmailTemplateText, opt => opt.MapFrom(src => src.EmailTemplateText))
            .ForMember(dest => dest.TemplateTypeID, opt => opt.MapFrom(src => src.TemplateTypeID))
            .ForMember(dest => dest.IsScheduledAuditor, opt => opt.MapFrom(src => src.IsScheduledAuditor))
            .ForMember(dest => dest.IsScheduledSite, opt => opt.MapFrom(src => src.IsScheduledSite))
            .ForMember(dest => dest.IsReScheduledSite, opt => opt.MapFrom(src => src.IsReScheduledSite))
            .ForMember(dest => dest.IsNotification, opt => opt.MapFrom(src => src.IsNotification))
            .ForMember(dest => dest.IsAuditReport, opt => opt.MapFrom(src => src.IsAuditReport))
            .ForMember(dest => dest.IsScheduledSamples, opt => opt.MapFrom(src => src.IsScheduledSamples))
            .ForMember(dest => dest.IsForgotPassword, opt => opt.MapFrom(src => src.IsForgotPassword))
            .ForMember(dest => dest.IsNewIncident, opt => opt.MapFrom(src => src.IsNewIncident))
            .ForMember(dest => dest.IsUpdateIncident, opt => opt.MapFrom(src => src.IsUpdateIncident))
            .ForMember(dest => dest.IsDeleteIncident, opt => opt.MapFrom(src => src.IsDeleteIncident))
            .ForMember(dest => dest.IsReassignedIncident, opt => opt.MapFrom(src => src.IsReassignedIncident))
            .ForMember(dest => dest.IsReactivatedIncident, opt => opt.MapFrom(src => src.IsReactivatedIncident))
            .ForMember(dest => dest.IsNewAction, opt => opt.MapFrom(src => src.IsNewAction))
            .ForMember(dest => dest.IsUpdateAction, opt => opt.MapFrom(src => src.IsUpdateAction))
            .ForMember(dest => dest.IsDeleteAction, opt => opt.MapFrom(src => src.IsDeleteAction))
            .ForMember(dest=>dest.IsIncidentStatusNotification,opt=>opt.MapFrom(src =>src.IsIncidentStatusNotification))
            .ReverseMap();

        CreateMap<EmailTemplate, CreateEmailTemplateRequest>()
            .ForMember(dest => dest.EmailTemplateName, opt => opt.MapFrom(src => src.EmailTemplateName))
            .ForMember(dest => dest.EmailTemplateSubject, opt => opt.MapFrom(src => src.EmailTemplateSubject))
            .ForMember(dest => dest.EmailTemplateText, opt => opt.MapFrom(src => src.EmailTemplateText))
            .ForMember(dest => dest.TemplateTypeID, opt => opt.MapFrom(src => src.TemplateTypeID))
            .ForMember(dest => dest.IsScheduledAuditor, opt => opt.MapFrom(src => src.IsScheduledAuditor))
            .ForMember(dest => dest.IsScheduledSite, opt => opt.MapFrom(src => src.IsScheduledSite))
            .ForMember(dest => dest.IsReScheduledSite, opt => opt.MapFrom(src => src.IsReScheduledSite))
            .ForMember(dest => dest.IsNotification, opt => opt.MapFrom(src => src.IsNotification))
            .ForMember(dest => dest.IsAuditReport, opt => opt.MapFrom(src => src.IsAuditReport))
            .ForMember(dest => dest.IsScheduledSamples, opt => opt.MapFrom(src => src.IsScheduledSamples))
            .ForMember(dest => dest.IsForgotPassword, opt => opt.MapFrom(src => src.IsForgotPassword))
            .ForMember(dest => dest.IsNewIncident, opt => opt.MapFrom(src => src.IsNewIncident))
            .ForMember(dest => dest.IsUpdateIncident, opt => opt.MapFrom(src => src.IsUpdateIncident))
            .ForMember(dest => dest.IsDeleteIncident, opt => opt.MapFrom(src => src.IsDeleteIncident))
            .ForMember(dest => dest.IsReassignedIncident, opt => opt.MapFrom(src => src.IsReassignedIncident))
            .ForMember(dest => dest.IsReactivatedIncident, opt => opt.MapFrom(src => src.IsReactivatedIncident))
            .ForMember(dest => dest.IsNewAction, opt => opt.MapFrom(src => src.IsNewAction))
            .ForMember(dest => dest.IsUpdateAction, opt => opt.MapFrom(src => src.IsUpdateAction))
            .ForMember(dest => dest.IsDeleteAction, opt => opt.MapFrom(src => src.IsDeleteAction))
            .ForMember(dest => dest.IsIncidentStatusNotification, opt => opt.MapFrom(src => src.IsIncidentStatusNotification))
            .ReverseMap();

        CreateMap<EmailTemplate, UpdateEmailTemplateRequest>()
            .ForMember(dest => dest.EmailTemplateID, opt => opt.MapFrom(src => src.EmailTemplateID))
            .ForMember(dest => dest.EmailTemplateName, opt => opt.MapFrom(src => src.EmailTemplateName))
            .ForMember(dest => dest.EmailTemplateSubject, opt => opt.MapFrom(src => src.EmailTemplateSubject))
            .ForMember(dest => dest.EmailTemplateText, opt => opt.MapFrom(src => src.EmailTemplateText))
            .ForMember(dest => dest.TemplateTypeID, opt => opt.MapFrom(src => src.TemplateTypeID))
            .ForMember(dest => dest.IsScheduledAuditor, opt => opt.MapFrom(src => src.IsScheduledAuditor))
            .ForMember(dest => dest.IsScheduledSite, opt => opt.MapFrom(src => src.IsScheduledSite))
            .ForMember(dest => dest.IsReScheduledSite, opt => opt.MapFrom(src => src.IsReScheduledSite))
            .ForMember(dest => dest.IsNotification, opt => opt.MapFrom(src => src.IsNotification))
            .ForMember(dest => dest.IsAuditReport, opt => opt.MapFrom(src => src.IsAuditReport))
            .ForMember(dest => dest.IsScheduledSamples, opt => opt.MapFrom(src => src.IsScheduledSamples))
            .ForMember(dest => dest.IsForgotPassword, opt => opt.MapFrom(src => src.IsForgotPassword))
            .ForMember(dest => dest.IsNewIncident, opt => opt.MapFrom(src => src.IsNewIncident))
            .ForMember(dest => dest.IsUpdateIncident, opt => opt.MapFrom(src => src.IsUpdateIncident))
            .ForMember(dest => dest.IsDeleteIncident, opt => opt.MapFrom(src => src.IsDeleteIncident))
            .ForMember(dest => dest.IsReassignedIncident, opt => opt.MapFrom(src => src.IsReassignedIncident))
            .ForMember(dest => dest.IsReactivatedIncident, opt => opt.MapFrom(src => src.IsReactivatedIncident))
            .ForMember(dest => dest.IsNewAction, opt => opt.MapFrom(src => src.IsNewAction))
            .ForMember(dest => dest.IsUpdateAction, opt => opt.MapFrom(src => src.IsUpdateAction))
            .ForMember(dest => dest.IsDeleteAction, opt => opt.MapFrom(src => src.IsDeleteAction))
            .ForMember(dest => dest.IsIncidentStatusNotification, opt => opt.MapFrom(src => src.IsIncidentStatusNotification))
            .ReverseMap();
    }
}
