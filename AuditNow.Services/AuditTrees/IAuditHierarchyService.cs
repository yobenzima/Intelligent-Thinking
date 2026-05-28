using AuditNow.Core.Models.ViewModels.Clauses;
using AuditNow.Core.Models.ViewModels.Paragraphs;
using AuditNow.Core.Models.ViewModels.Questions;
using AuditNow.Core.Models.ViewModels.Sections;
using AuditNow.Core.Models.ViewModels.SiteAudits;
using AuditNow.Core.Models.ViewModels.SubSections;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Services.AuditTrees;

public interface IAuditHierarchyService
{
    List<SiteAuditResponse> GetSiteAudits();
    List<SectionResponse> GetSections(int siteAuditId);
    List<SubSectionResponse> GetSubSections(int sectionId);
    List<ParagraphResponse> GetParagraphs(int subSectionId);
    List<ClauseResponse> GetClauses(int paragraphId);
    List<QuestionResponse> GetQuestions(int clauseId);
}
