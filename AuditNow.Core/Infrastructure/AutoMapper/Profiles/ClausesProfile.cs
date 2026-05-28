using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Audits;
using AuditNow.Core.Models.ViewModels.Clauses;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Profile = AutoMapper.Profile;

namespace AuditNow.Core.Infrastructure.AutoMapper.Profiles;

public class ClausesProfile : Profile
{
    public ClausesProfile()
    {
        CreateMap<Clause, ClauseViewModel>()
            .ForMember(dest => dest.ClauseID, opt => opt.MapFrom(src => src.ClauseID))
            .ForMember(dest => dest.ParagraphID, opt => opt.MapFrom(src => src.ParagraphID))
            .ForMember(dest => dest.ClauseNumber, opt => opt.MapFrom(src => src.ClauseNumber))
            .ForMember(dest => dest.ClauseTitle, opt => opt.MapFrom(src => src.ClauseTitle))
            .ForMember(dest => dest.Clause, opt => opt.MapFrom(src => src.ClauseName))
            .ForMember(dest => dest.ClauseReferenceNo, opt => opt.MapFrom(src => src.ClauseReferenceNo))
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.MapFrom(src => src.ResponsiblePersonID))
            .ForMember(dest => dest.OrderWithinParagraph, opt => opt.MapFrom(src => src.OrderWithinParagraph))
            .ForMember(dest => dest.TotalClauseScore, opt => opt.MapFrom(src => src.TotalClauseScore))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.Approved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ApprovedID, opt => opt.MapFrom(src => src.ApprovedID))
            .ForMember(dest => dest.DateApproved, opt => opt.MapFrom(src => src.DateApproved))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.UseMultipleResponsiblePerson, opt => opt.MapFrom(src => src.UseMultipleResponsiblePerson))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))

            // ReverseMap so mapping goes both ways (entity -> view model too)
            .ReverseMap();
    }
}

public class ClauseTreeProfile : Profile
{
    public ClauseTreeProfile()
    {
        CreateMap<Clause, ClauseTreeDto>()
            .ForMember(dest => dest.ClauseID, opt => opt.MapFrom(src => src.ClauseID))
            .ForMember(dest => dest.ParagraphID, opt => opt.MapFrom(src => src.ParagraphID))
            .ForMember(dest => dest.ClauseNumber, opt => opt.MapFrom(src => src.ClauseNumber))
            .ForMember(dest => dest.ClauseTitle, opt => opt.MapFrom(src => src.ClauseTitle))
            .ForMember(dest => dest.Clause, opt => opt.MapFrom(src => src.ClauseName))
            .ForMember(dest => dest.ClauseReferenceNo, opt => opt.MapFrom(src => src.ClauseReferenceNo))
            .ForMember(dest => dest.ResponsiblePersonID, opt => opt.MapFrom(src => src.ResponsiblePersonID))
            .ForMember(dest => dest.OrderWithinParagraph, opt => opt.MapFrom(src => src.OrderWithinParagraph))
            .ForMember(dest => dest.TotalClauseScore, opt => opt.MapFrom(src => src.TotalClauseScore))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.Approved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ApprovedID, opt => opt.MapFrom(src => src.ApprovedID))
            .ForMember(dest => dest.DateApproved, opt => opt.MapFrom(src => src.DateApproved))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdated))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy))
            .ForMember(dest => dest.UseMultipleResponsiblePerson, opt => opt.MapFrom(src => src.UseMultipleResponsiblePerson))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active));
    }
}
