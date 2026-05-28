using AuditNow.Core.Models.ViewModels.SiteAudits;
using AuditNow.Data;
using AuditNow.Services.Audits;

using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.SiteAudits;

public class SiteAuditSectionDataService : ISiteAuditSectionDataService
{
    private readonly AuditNowDbContext mDbContext;

    public SiteAuditSectionDataService(AuditNowDbContext dbContext)
    {
        mDbContext = dbContext;
    }

    public async Task<IList<SiteAuditHierarchyNodeResponse>> GetByAuditIdAsync(int auditId)
    {
        var tSections = await mDbContext.Section
            .AsNoTracking()
            .Where(s => s.AuditID == auditId)
            .OrderBy(s => s.OrderWithinAudit)
            .ThenBy(s => s.SectionID)
            .Select(s => new SiteAuditHierarchyNodeResponse
            {
                NodeType = "Section",
                Id = s.SectionID,
                ParentId = null,
                Number = s.SectionNumber,
                Title = s.SectionTitle,
                Score = s.TotalSectionScore,
                DisplayOrder = s.OrderWithinAudit,
                HasChildren = true,
                SectionID = s.SectionID,
                SectionFont = s.Font,
                SectionFontSize = s.FontSize,
                SectionFontBold = s.FontBold,
                SectionFontItalic = s.FontItalic,
                SectionFontUnderline = s.FontUnderline,
                SectionFontColour = s.FontColour,
                SectionTextAlignment = s.TextAlignment,
                SectionTotalNoQuestions = s.TotalNoQuestions,
                SectionExpectedDuration = s.ExpectedDuration,
                SectionPassmark = s.Passmark,
                SectionIsPassMarkPercent = s.IsPassMarkPercent,
                SectionIsPassCritical = s.IsPassCritical,
                SectionIsOptional = s.IsOptional,
                SectionIsExcludeFromScoring = s.IsExcludeFromScoring,
                SectionOptionalCommentsMandatory = s.OptionalCommentsMandatory,
                SectionWeight = s.SectionWeight,
                SectionAuthor = s.Author,
                SectionApproved = s.Approved,
                SectionApprovedID = s.ApprovedID,
                SectionAuditImageID = s.AuditImageID,
                SectionPlotting = s.Plotting,
                SectionDateApproved = s.DateApproved,
                SectionActive = s.Active
            })
            .ToListAsync()
            .ConfigureAwait(false);

        return tSections;
    }

    public async Task<IList<SiteAuditHierarchyNodeResponse>> GetBySiteAuditIdAsync(int siteAuditId)
    {
        if (siteAuditId <= 0)
            return [];

        var tConnection = mDbContext.Database.GetDbConnection();
        var tSectionIds = new List<int>();
        var tOpenedHere = false;

        try
        {
            if (tConnection.State != ConnectionState.Open)
            {
                await tConnection.OpenAsync().ConfigureAwait(false);
                tOpenedHere = true;
            }

            using var tCmd = tConnection.CreateCommand();
            tCmd.CommandText = @"
                SELECT s.SectionID
                FROM dbo.Section s
                WHERE s.SiteAuditID = @SiteAuditID
                ORDER BY s.OrderWithinAudit, s.SectionID;";

            var tParam = tCmd.CreateParameter();
            tParam.ParameterName = "@SiteAuditID";
            tParam.DbType = DbType.Int32;
            tParam.Value = siteAuditId;
            tCmd.Parameters.Add(tParam);

            using var tReader = await tCmd.ExecuteReaderAsync().ConfigureAwait(false);
            while (await tReader.ReadAsync().ConfigureAwait(false))
            {
                if (!tReader.IsDBNull(0))
                    tSectionIds.Add(tReader.GetInt32(0));
            }
        }
        catch
        {
            // During phased rollout, missing column/constraint should behave as no SiteAudit-scoped rows.
            return [];
        }
        finally
        {
            if (tOpenedHere && tConnection.State == ConnectionState.Open)
                await tConnection.CloseAsync().ConfigureAwait(false);
        }

        if (tSectionIds.Count == 0)
            return [];

        var tSections = await mDbContext.Section
            .AsNoTracking()
            .Where(s => tSectionIds.Contains(s.SectionID))
            .OrderBy(s => s.OrderWithinAudit)
            .ThenBy(s => s.SectionID)
            .Select(s => new SiteAuditHierarchyNodeResponse
            {
                NodeType = "Section",
                Id = s.SectionID,
                ParentId = null,
                Number = s.SectionNumber,
                Title = s.SectionTitle,
                Score = s.TotalSectionScore,
                DisplayOrder = s.OrderWithinAudit,
                HasChildren = true,
                SectionID = s.SectionID,
                SectionFont = s.Font,
                SectionFontSize = s.FontSize,
                SectionFontBold = s.FontBold,
                SectionFontItalic = s.FontItalic,
                SectionFontUnderline = s.FontUnderline,
                SectionFontColour = s.FontColour,
                SectionTextAlignment = s.TextAlignment,
                SectionTotalNoQuestions = s.TotalNoQuestions,
                SectionExpectedDuration = s.ExpectedDuration,
                SectionPassmark = s.Passmark,
                SectionIsPassMarkPercent = s.IsPassMarkPercent,
                SectionIsPassCritical = s.IsPassCritical,
                SectionIsOptional = s.IsOptional,
                SectionIsExcludeFromScoring = s.IsExcludeFromScoring,
                SectionOptionalCommentsMandatory = s.OptionalCommentsMandatory,
                SectionWeight = s.SectionWeight,
                SectionAuthor = s.Author,
                SectionApproved = s.Approved,
                SectionApprovedID = s.ApprovedID,
                SectionAuditImageID = s.AuditImageID,
                SectionPlotting = s.Plotting,
                SectionDateApproved = s.DateApproved,
                SectionActive = s.Active
            })
            .ToListAsync()
            .ConfigureAwait(false);

        return tSections;
    }

    public async Task<IList<SiteAuditHierarchyNodeResponse>> GetByAuditIdOrSiteAuditIdAsync(int auditId, int? siteAuditId, bool preferSiteAuditScope = false, bool fallbackToAuditScope = true)
    {
        var tSiteAuditId = siteAuditId.GetValueOrDefault();

        if (preferSiteAuditScope && tSiteAuditId > 0)
        {
            var tSiteAuditRows = await GetBySiteAuditIdAsync(tSiteAuditId).ConfigureAwait(false);
            if (tSiteAuditRows.Count > 0 || !fallbackToAuditScope)
                return tSiteAuditRows;
        }

        if (auditId > 0)
            return await GetByAuditIdAsync(auditId).ConfigureAwait(false);

        if (tSiteAuditId > 0)
            return await GetBySiteAuditIdAsync(tSiteAuditId).ConfigureAwait(false);

        return [];
    }
}

public class SiteAuditSubSectionDataService : ISiteAuditSubSectionDataService
{
    private readonly AuditNowDbContext mDbContext;

    public SiteAuditSubSectionDataService(AuditNowDbContext dbContext)
    {
        mDbContext = dbContext;
    }

    public async Task<IList<SiteAuditHierarchyNodeResponse>> GetBySectionIdAsync(int sectionId)
    {
        var tSubSections = await mDbContext.SubSection
            .AsNoTracking()
            .Where(ss => ss.SectionID == sectionId)
            .OrderBy(ss => ss.OrderWithinSection)
            .ThenBy(ss => ss.SubSectionID)
            .Select(ss => new SiteAuditHierarchyNodeResponse
            {
                NodeType = "SubSection",
                Id = ss.SubSectionID,
                ParentId = ss.SectionID,
                Number = ss.SubSectionNumber,
                Title = ss.SubSectionTitle,
                Score = ss.TotalSubSectionScore,
                DisplayOrder = ss.OrderWithinSection,
                HasChildren = true,
                SectionID = ss.SectionID,
                SubSectionID = ss.SubSectionID,
                SubSectionFont = ss.Font,
                SubSectionFontSize = ss.FontSize,
                SubSectionFontBold = ss.FontBold,
                SubSectionFontItalic = ss.FontItalic,
                SubSectionFontUnderline = ss.FontUnderline,
                SubSectionFontColour = ss.FontColour,
                SubSectionTextAlignment = ss.TextAlignment,
                SubSectionTotalNoQuestions = ss.TotalNoQuestions,
                SubSectionExpectedDuration = ss.ExpectedDuration,
                SubSectionPassmark = ss.Passmark,
                SubSectionIsPassMarkPercent = ss.IsPassMarkPercent,
                SubSectionIsPassCritical = ss.IsPassCritical,
                SubSectionIsOptional = ss.IsOptional,
                SubSectionIsExcludeFromScoring = ss.IsExcludeFromScoring,
                SubSectionOptionalCommentsMandatory = ss.OptionalCommentsMandatory,
                SubSectionAuditImageID = ss.AuditImageID,
                SubSectionPlotting = ss.Plotting,
                SubSectionAuthor = ss.Author,
                SubSectionApproved = ss.Approved,
                SubSectionApprovedID = ss.ApprovedID,
                SubSectionDateApproved = ss.DateApproved,
                SubSectionActive = ss.Active
            })
            .ToListAsync()
            .ConfigureAwait(false);

        return tSubSections;
    }
}

public class SiteAuditParagraphDataService : ISiteAuditParagraphDataService
{
    private readonly AuditNowDbContext mDbContext;

    public SiteAuditParagraphDataService(AuditNowDbContext dbContext)
    {
        mDbContext = dbContext;
    }

    public async Task<IList<SiteAuditHierarchyNodeResponse>> GetBySubSectionIdAsync(int subSectionId)
    {
        var tParagraphs = await mDbContext.Paragraph
            .AsNoTracking()
            .Where(p => p.SubSectionID == subSectionId)
            .OrderBy(p => p.OrderWithinSubSection)
            .ThenBy(p => p.ParagraphID)
            .Select(p => new SiteAuditHierarchyNodeResponse
            {
                NodeType = "Paragraph",
                Id = p.ParagraphID,
                ParentId = p.SubSectionID,
                Number = p.ParagraphNumber,
                Title = p.ParagraphTitle,
                Score = p.TotalParagraphScore,
                DisplayOrder = p.OrderWithinSubSection,
                HasChildren = true,
                SubSectionID = p.SubSectionID,
                ParagraphName = p.ParagraphName,
                ParagraphTitleFont = p.TitleFont,
                ParagraphTitleFontSize = p.TitleFontSize,
                ParagraphTitleFontBold = p.TitleFontBold,
                ParagraphTitleFontItalic = p.TitleFontItalic,
                ParagraphTitleFontUnderlined = p.TitleFontUnderlined,
                ParagraphAuthor = p.Author,
                ParagraphApproved = p.Approved,
                ParagraphApprovedID = p.ApprovedID,
                ParagraphDateApproved = p.DateApproved,
                ParagraphActive = p.Active
            })
            .ToListAsync()
            .ConfigureAwait(false);

        return tParagraphs;
    }
}

public class SiteAuditClauseDataService : ISiteAuditClauseDataService
{
    private readonly AuditNowDbContext mDbContext;

    public SiteAuditClauseDataService(AuditNowDbContext dbContext)
    {
        mDbContext = dbContext;
    }

    public async Task<IList<SiteAuditHierarchyNodeResponse>> GetByParagraphIdAsync(int paragraphId)
    {
        var tClauses = await mDbContext.Clause
            .AsNoTracking()
            .Where(c => c.ParagraphID == paragraphId)
            .OrderBy(c => c.OrderWithinParagraph)
            .ThenBy(c => c.ClauseID)
            .Select(c => new SiteAuditHierarchyNodeResponse
            {
                NodeType = "Clause",
                Id = c.ClauseID,
                ParentId = c.ParagraphID,
                Number = c.ClauseNumber,
                Title = c.ClauseTitle ?? c.ClauseName,
                Score = c.TotalClauseScore,
                DisplayOrder = c.OrderWithinParagraph,
                HasChildren = true,
                ClauseID = c.ClauseID,
                ClauseName = c.ClauseName,
                ClauseReferenceNo = c.ClauseReferenceNo,
                ClauseResponsiblePersonID = c.ResponsiblePersonID,
                ClauseAuthor = c.Author,
                ClauseApproved = c.Approved,
                ClauseApprovedID = c.ApprovedID,
                ClauseDateApproved = c.DateApproved,
                ClauseActive = c.Active,
                ClauseUseMultipleResponsiblePerson = c.UseMultipleResponsiblePerson
            })
            .ToListAsync()
            .ConfigureAwait(false);

        return tClauses;
    }
}

public class SiteAuditQuestionDataService : ISiteAuditQuestionDataService
{
    private readonly AuditNowDbContext mDbContext;

    public SiteAuditQuestionDataService(AuditNowDbContext dbContext)
    {
        mDbContext = dbContext;
    }

    public async Task<IList<SiteAuditHierarchyNodeResponse>> GetByClauseIdAsync(int clauseId)
    {
        var tQuestions = await mDbContext.Question
            .AsNoTracking()
            .Where(q => q.ClauseID == clauseId)
            .OrderBy(q => q.QuestionOrder)
            .ThenBy(q => q.QuestionID)
            .Select(q => new SiteAuditHierarchyNodeResponse
            {
                NodeType = "Question",
                Id = q.QuestionID,
                ParentId = q.ClauseID,
                Number = q.QuestionNumber,
                Title = q.QuestionName,
                Score = q.QuestionTotalScore,
                DisplayOrder = q.QuestionOrder,
                HasChildren = false,
                SectionID = q.SectionID,
                SubSectionID = q.SubSectionID,
                ClauseID = q.ClauseID,
                QuestionParentQuestionID = q.ParentQuestionID,
                QuestionLinkedQuestionID = q.LinkedQuestionID,
                QuestionParentQuestionOptionID = q.ParentQuestionOptionID,
                QuestionSubClauseID = q.SubClauseID,
                QuestionStandard = q.QuestionStandard,
                QuestionOriginalQuestionID = q.OriginalQuestionID,
                QuestionTypeID = q.QuestionTypeID,
                QuestionCategoryID = q.QuestionCategoryID,
                QuestionUnitTypeID = q.UnitTypeID,
                QuestionShowSelectedReccommendations = q.ShowSelectedReccommendations,
                QuestionIsMultiResult = q.IsMultiResult,
                QuestionIsMultiComment = q.IsMultiComment,
                QuestionAlowComments = q.AlowComments,
                QuestionIsOptional = q.IsOptional,
                QuestionOptionalCommentsMandatory = q.OptionalCommentsMandatory,
                QuestionTakePhotoGraph = q.TakePhotoGraph,
                QuestionRecordNotes = q.RecordNotes,
                QuestionAllowActions = q.AllowActions,
                QuestionIsAutomated = q.IsAutomated,
                QuestionIsConsequential = q.IsConsequential,
                QuestionAuditNotes = q.AuditNotes,
                QuestionApproved = q.Approved,
                QuestionApprovedID = q.ApprovedID,
                QuestionDateApproved = q.DateApproved,
                QuestionRiskPriorityTypeID = q.RiskPriorityTypeID,
                QuestionRiskID = q.RiskID,
                QuestionPriority = q.Priority,
                QuestionImpactLevel = q.ImpactLevel,
                QuestionUserInputGPS = q.UserInputGPS,
                QuestionActive = q.Active,
                QuestionAlwaysPromptLocations = q.AlwaysPromptLocations,
                QuestionSetGps = q.SetGps
            })
            .ToListAsync()
            .ConfigureAwait(false);

        return tQuestions;
    }
}
