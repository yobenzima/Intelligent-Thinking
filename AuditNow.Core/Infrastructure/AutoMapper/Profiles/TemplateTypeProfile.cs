using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.MergeFields;
using AuditNow.Core.Models.ViewModels.TemplateTypes;

using System;
using System.Collections.Generic;
using System.Text;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class TemplateTypeProfile : Profile
{
    public TemplateTypeProfile()
    {
        CreateMap<TemplateType, TemplateTypeResponse>()
            .ForMember(dest => dest.TemplateTypeID, opt => opt.MapFrom(src => src.TemplateTypeID))
            .ForMember(dest => dest.TemplateTypeName, opt => opt.MapFrom(src => src.TemplateTypeName ?? string.Empty))
            // The boolean properties are not nullable so we can map them directly without null checks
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
            .ForMember(dest => dest.IsEscalation, opt => opt.MapFrom(src => src.IsEscalation))
            .ForMember(dest => dest.IsIncompleteAuditNotification, opt => opt.MapFrom(src => src.IsIncompleteAuditNotification))
            .ForMember(dest => dest.IsScheduledSurvey, opt => opt.MapFrom(src => src.IsScheduledSurvey))
            .ForMember(dest => dest.IsCompletedSurvey, opt => opt.MapFrom(src => src.IsCompletedSurvey))
            .ForMember(dest => dest.IsReminderSurvey, opt => opt.MapFrom(src => src.IsReminderSurvey))
            .ReverseMap();


        CreateMap<TemplateType, CreateTemplateTypeRequest>()
            .ForMember(dest => dest.TemplateTypeName, opt => opt.MapFrom(src => src.TemplateTypeName ?? string.Empty))
            // The boolean properties are not nullable so we can map them directly without null checks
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
            .ForMember(dest => dest.IsEscalation, opt => opt.MapFrom(src => src.IsEscalation))
            .ForMember(dest => dest.IsIncompleteAuditNotification, opt => opt.MapFrom(src => src.IsIncompleteAuditNotification))
            .ForMember(dest => dest.IsScheduledSurvey, opt => opt.MapFrom(src => src.IsScheduledSurvey))
            .ForMember(dest => dest.IsCompletedSurvey, opt => opt.MapFrom(src => src.IsCompletedSurvey))
            .ForMember(dest => dest.IsReminderSurvey, opt => opt.MapFrom(src => src.IsReminderSurvey))
            .ReverseMap();

        CreateMap<TemplateType, UpdateTemplateTypeRequest>()
            .ForMember(dest => dest.TemplateTypeID, opt => opt.MapFrom(src => src.TemplateTypeID))
            .ForMember(dest => dest.TemplateTypeName, opt => opt.MapFrom(src => src.TemplateTypeName ?? string.Empty))
            // The boolean properties are not nullable so we can map them directly without null checks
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
            .ForMember(dest => dest.IsEscalation, opt => opt.MapFrom(src => src.IsEscalation))
            .ForMember(dest => dest.IsIncompleteAuditNotification, opt => opt.MapFrom(src => src.IsIncompleteAuditNotification))
            .ForMember(dest => dest.IsScheduledSurvey, opt => opt.MapFrom(src => src.IsScheduledSurvey))
            .ForMember(dest => dest.IsCompletedSurvey, opt => opt.MapFrom(src => src.IsCompletedSurvey))
            .ForMember(dest => dest.IsReminderSurvey, opt => opt.MapFrom(src => src.IsReminderSurvey))
            .ReverseMap();
    }
}
