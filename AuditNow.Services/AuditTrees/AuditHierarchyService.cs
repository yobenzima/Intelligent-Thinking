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

public class AuditHierarchyService : IAuditHierarchyService
{
    private readonly List<SiteAuditResponse> mSiteAudits;
    private readonly List<SectionResponse> mSections;
    private readonly List<SubSectionResponse> mSubSections;
    private readonly List<ParagraphResponse> mParagraphs;
    private readonly List<ClauseResponse> mClauses;
    private readonly List<QuestionResponse> mQuestions;
    public AuditHierarchyService()
    {
        // Seed minimal realistic data

        mSiteAudits = new List<SiteAuditResponse>
        {
            new SiteAuditResponse { SiteAuditID = 1, AuditID = 100, SiteID = 1 },
            new SiteAuditResponse { SiteAuditID = 2, AuditID = 101, SiteID = 1 }
        };

        mSections = new List<SectionResponse>
        {
            new SectionResponse { SectionID = 10, AuditID = 100, SectionTitle = "Safety" },
            new SectionResponse { SectionID = 11, AuditID = 100, SectionTitle = "Hygiene" },
            new SectionResponse { SectionID = 12, AuditID = 101, SectionTitle = "Security" }
        };

        mSubSections = new List<SubSectionResponse>
        {
            new SubSectionResponse { SubSectionID = 100, SectionID = 10, SubSectionTitle = "Fire Safety" }
        };

        mParagraphs = new List<ParagraphResponse>
        {
            new ParagraphResponse { ParagraphID = 1000, SubSectionID = 100, ParagraphTitle = "Extinguishers" }
        };

        mClauses = new List<ClauseResponse>
        {
            new ClauseResponse { ClauseID = 10000, ParagraphID = 1000, ClauseTitle = "Availability" }
        };

        mQuestions = new List<QuestionResponse>
        {
            new QuestionResponse { QuestionID = 1, ClauseID = 10000, QuestionName = "Are extinguishers present?" }
        };
    }

    public List<SiteAuditResponse> GetSiteAudits() => mSiteAudits;

    // 🔥 THIS FIXES YOUR BROKEN CHAIN
    public List<SectionResponse> GetSections(int siteAuditId)
    {
        var siteAudit = mSiteAudits.First(x => x.SiteAuditID == siteAuditId);

        // Instead of direct FK → use AuditID bridge
        return mSections
            .Where(s => s.AuditID == siteAudit.AuditID)
            .ToList();
    }

    public List<SubSectionResponse> GetSubSections(int sectionId)
        => mSubSections.Where(x => x.SectionID == sectionId).ToList();

    public List<ParagraphResponse> GetParagraphs(int subSectionId)
        => mParagraphs.Where(x => x.SubSectionID == subSectionId).ToList();

    public List<ClauseResponse> GetClauses(int paragraphId)
        => mClauses.Where(x => x.ParagraphID == paragraphId).ToList();

    public List<QuestionResponse> GetQuestions(int clauseId)
        => mQuestions.Where(x => x.ClauseID == clauseId).ToList();
}
