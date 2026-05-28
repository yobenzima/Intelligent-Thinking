using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Actions;

using Humanizer;

using Microsoft.AspNetCore.Http.HttpResults;

using System;
using System.Collections.Generic;
using System.Text;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class ActionsProfile : Profile
{
    public ActionsProfile()
    {
        // Entity to Response (for queries)
        CreateMap<Actions, ActionsResponse>()
            .ForMember(dest => dest.ActionsID, opt => opt.MapFrom(src => src.ActionsID))
            .ForMember(dest => dest.ActionsName, opt => opt.MapFrom(src => src.ActionsName))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.IsActionEscalation, opt => opt.MapFrom(src => src.IsActionEscalation))
            .ForMember(dest => dest.IsActionDelayEscalation, opt => opt.MapFrom(src => src.IsActionDelayEscalation))
            .ForMember(dest => dest.IsRootCause, opt => opt.MapFrom(src => src.IsRootCause))
            .ForMember(dest => dest.IsStatusAction, opt => opt.MapFrom(src => src.IsStatusAction))
            .ForMember(dest => dest.IsFeedbackAction, opt => opt.MapFrom(src => src.IsFeedbackAction))
            .ForMember(dest => dest.IsActionReassignment, opt => opt.MapFrom(src => src.IsActionReassignment))
            .ForMember(dest => dest.IsActionReactivation, opt => opt.MapFrom(src => src.IsActionReactivation))
            .ForMember(dest => dest.IsGlobal, opt => opt.MapFrom(src => src.IsGlobal))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ReverseMap(); // Allow mapping back from Response to Entity if needed

        // Create Request to Entity
        CreateMap<CreateActionsRequest, Actions>()
            .ForMember(dest => dest.ActionsID, opt => opt.Ignore())
            .ForMember(dest => dest.ActionsName, opt => opt.MapFrom(src => src.ActionsName))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.IsActionEscalation, opt => opt.MapFrom(src => src.IsActionEscalation))
            .ForMember(dest => dest.IsActionDelayEscalation, opt => opt.MapFrom(src => src.IsActionDelayEscalation))
            .ForMember(dest => dest.IsRootCause, opt => opt.MapFrom(src => src.IsRootCause))
            .ForMember(dest => dest.IsStatusAction, opt => opt.MapFrom(src => src.IsStatusAction))
            .ForMember(dest => dest.IsFeedbackAction, opt => opt.MapFrom(src => src.IsFeedbackAction))
            .ForMember(dest => dest.IsActionReassignment, opt => opt.MapFrom(src => src.IsActionReassignment))
            .ForMember(dest => dest.IsActionReactivation, opt => opt.MapFrom(src => src.IsActionReactivation))
            .ForMember(dest => dest.IsGlobal, opt => opt.MapFrom(src => src.IsGlobal))
            .ReverseMap(); // Allow mapping back from Entity to Create Request if needed

        // Update Request to Entity
        CreateMap<UpdateActionsRequest, Actions>()
            .ForMember(dest => dest.ActionsID, opt => opt.MapFrom(src => src.ActionsID))
            .ForMember(dest => dest.ActionsName, opt => opt.MapFrom(src => src.ActionsName))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.IsActionEscalation, opt => opt.MapFrom(src => src.IsActionEscalation))
            .ForMember(dest => dest.IsActionDelayEscalation, opt => opt.MapFrom(src => src.IsActionDelayEscalation))
            .ForMember(dest => dest.IsRootCause, opt => opt.MapFrom(src => src.IsRootCause))
            .ForMember(dest => dest.IsStatusAction, opt => opt.MapFrom(src => src.IsStatusAction))
            .ForMember(dest => dest.IsFeedbackAction, opt => opt.MapFrom(src => src.IsFeedbackAction))
            .ForMember(dest => dest.IsActionReassignment, opt => opt.MapFrom(src => src.IsActionReassignment))
            .ForMember(dest => dest.IsActionReactivation, opt => opt.MapFrom(src => src.IsActionReactivation))
            .ForMember(dest => dest.IsGlobal, opt => opt.MapFrom(src => src.IsGlobal))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => DateTime.Now)) // Set to now for updates
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ReverseMap(); // Allow mapping back from Entity to Update Request if needed
    }
}
