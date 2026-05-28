using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels;
using AuditNow.Core.Models.ViewModels.SiteAudits;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using System.Data;
using System.Diagnostics;

namespace AuditNow.Services.SiteAudits;

public class SiteAuditService : IEntityService<SiteAudit>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private readonly DashboardFilterDefaultsOptions mDashboardFilterDefaults;
    private readonly SqlServerOverridesOptions mSqlServerOverridesOptions;
    #endregion

    #region Types
    private sealed record SiteAuditQueryRow
    {
        public int SiteAuditID { get; init; }
        public int AccountID { get; init; }
        public int SiteID { get; init; }
        public int AuditID { get; init; }
        public int AssignedUserID { get; init; }
        public string? AuditScore { get; init; }
        public decimal? AuditPercentage { get; init; }
        public decimal? AuditPassmark { get; init; }
        public string? AuditComments { get; init; }
        public DateTime? AuditStartDate { get; init; }
        public DateTime? AuditEndDate { get; init; }
        public DateTime? DateComplete { get; init; }
        public bool IsComplete { get; init; }
        public bool Active { get; init; }
    }
    #endregion

    #region Ctor
    public SiteAuditService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext,
        IOptions<DashboardFilterDefaultsOptions> dashboardFilterDefaults,
        IOptions<SqlServerOverridesOptions> sqlServerOverridesOptions)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
        mDashboardFilterDefaults = dashboardFilterDefaults.Value;
        mSqlServerOverridesOptions = sqlServerOverridesOptions.Value;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(SiteAudit entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.SiteAudit.Find(entity.SiteAuditID);

        // If not found, return failure
        if (tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Site Audit with ID {entity.SiteAuditID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if (tExistingEntity.SiteAuditID != entity.SiteAuditID)
            return Task.FromResult(Result<int>.Failure(
                "Entity ID mismatch.",
                 ErrorCodes.IDMismatch));

        /*
         * Soft delete to keep history. 
         * Set Active = false instead of hard deleting
         */
        tExistingEntity.Active = false;
        int tRowsAffected = mDbContext.SaveChanges();

        // Event notification
        //if(tRowsAffected > 0 && mEventPublisher != null)
        //    mEventPublisher.EntityUpdated(entity);

        return Task.FromResult(Result<int>.Success(tRowsAffected));
    }

    public async Task<Result<int>> DeleteAsync(SiteAudit entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.SiteAudit.FindAsync(entity.SiteAuditID);

        // If not found, return failure
        if (tExistingEntity == null)
            return Result<int>.Failure(
                $"Site Audit with ID {entity.SiteAuditID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if (tExistingEntity.SiteAuditID != entity.SiteAuditID)
            return Result<int>.Failure(
                "Entity ID mismatch.",
                 ErrorCodes.IDMismatch);

        /*
         * Set Active = false instead of hard deleting.
         */
        tExistingEntity.Active = false;
        int tRowsAffected = await mDbContext.SaveChangesAsync();

        // Event notification
        //if(tRowsAffected > 0 && mEventPublisher != null)
        //    mEventPublisher.EntityUpdated(entity);

        return Result<int>.Success(tRowsAffected);
    }

    public IList<SiteAudit> GetAll()
    {
        var tQuery = mDbContext.SiteAudit
                     .OrderBy(sa => sa.SiteAuditID)
                     .ThenBy(sa => sa.AuditID);

        var tSiteAudits = tQuery.ToList();

        return tSiteAudits;
    }

    public IPagedList<SiteAudit> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        var tQuery = mDbContext.SiteAudit
                        .OrderBy(sa => sa.SiteAuditID)
                        .ThenBy(sa => sa.AuditID)
                        .ThenBy(sa => sa.SiteID);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM SiteAudit ORDER BY SiteAuditID, AuditID, SiteID
        */
        //var tSiteAudits = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM SiteAudit WHERE Active = 1 ORDER BY SiteAuditID, AuditID, SiteID
         */
        if (!showHidden)
            tQuery = (IOrderedQueryable<SiteAudit>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<SiteAudit>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IList<SiteAudit>> GetAllAsync()
    {
        var tQuery = mDbContext.SiteAudit
                     .OrderBy(sa => sa.SiteAuditID)
                     .ThenBy(sa => sa.AuditID)
                     .ThenBy(sa => sa.SiteID);

        var tSiteAudits = await tQuery.ToListAsync();

        return tSiteAudits;
    }

    public async Task<IPagedList<SiteAudit>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<SiteAudit> tQuery = mDbContext.SiteAudit
                        .OrderBy(sa => sa.SiteAuditID)
                        .ThenBy(sa => sa.AuditID)
                        .ThenBy(sa => sa.SiteID);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM SiteAudit ORDER BY SiteAuditID, AuditID, SiteID
        */
        //var tSiteAudits = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM SiteAudit WHERE Active = 1 ORDER BY SiteAuditID, AuditID, SiteID
         */
        if (!showHidden)
            tQuery = (IOrderedQueryable<SiteAudit>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<SiteAudit>(tItems, pageIndex, pageSize, tTotal);
    }

    public SiteAudit? GetById(int id)
    {
        if (id <= 0)
            return null;

        return mDbContext.SiteAudit.Find(id);
    }

    public async Task<SiteAudit?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        return await mDbContext.SiteAudit.FindAsync(id);
    }

    public IList<SiteAudit> GetByIds(int[] ids)
    {
        var tQuery = mDbContext.SiteAudit;
        return tQuery.Where(sat => ids.Contains(sat.SiteAuditID)).ToList();
    }

    public Task<Result<int>> Insert(SiteAudit entity)
    {
        try
        {
            Guard.Against.Null(entity, nameof(entity));

            mDbContext.SiteAudit.Add(entity);
            int tRowsAffected = mDbContext.SaveChanges();

            if (tRowsAffected <= 0 || entity.SiteAuditID <= 0)
            {
                return Task.FromResult(Result<int>.Failure(
                    "Insert failed. No ID returned from database.",
                    ErrorCodes.InsertFailed));
            }

            return Task.FromResult(Result<int>.Success(entity.SiteAuditID));
        }
        catch (SqlException ex)
        {
            return Task.FromResult(Result<int>.Failure(
                $"Database error during insert: {ex.Message}",
                 ErrorCodes.DatabaseError));
        }
        catch (DbUpdateException ex)
        {
            return Task.FromResult(Result<int>.Failure(
                $"Database update error: {ex.Message}",
                 ErrorCodes.DBUpdateError));
        }
        catch (Exception ex)
        {
            return Task.FromResult(Result<int>.Failure(
                $"Insert failed: {ex.Message}",
                 ErrorCodes.InsertFailed));
        }
    }

    public async Task<Result<int>> InsertAsync(SiteAudit entity)
    {
        try
        {
            Guard.Against.Null(entity, nameof(entity));

            await mDbContext.SiteAudit.AddAsync(entity).ConfigureAwait(false);
            int tRowsAffected = await mDbContext.SaveChangesAsync().ConfigureAwait(false);

            if (tRowsAffected <= 0 || entity.SiteAuditID <= 0)
            {
                return Result<int>.Failure(
                    "Insert failed. No ID returned from database.",
                    ErrorCodes.InsertFailed);
            }

            return Result<int>.Success(entity.SiteAuditID);
        }
        catch (SqlException ex)
        {
            return Result<int>.Failure(
                $"Database error during insert: {ex.Message}",
                 ErrorCodes.DatabaseError);
        }
        catch (DbUpdateException ex)
        {
            return Result<int>.Failure(
                $"Database update error: {ex.Message}",
                 ErrorCodes.DBUpdateError);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure(
                $"Insert failed: {ex.Message}",
                 ErrorCodes.InsertFailed);
        }
    }

    public Task<Result<int>> Update(int id, SiteAudit entity)
    {
        // Fetch existing entity
        var tSiteAudit = GetById(id);

        if (tSiteAudit is null)
            return Task.FromResult(Result<int>.Failure(
                "Site Audit not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if (tSiteAudit.SiteAuditID != entity.SiteAuditID)
            return Task.FromResult(Result<int>.Failure(
                "Site Audit ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tSiteAudit.AccountID = entity.AccountID;
        tSiteAudit.SiteID = entity.SiteID;
        tSiteAudit.AuditID = entity.AuditID;
        tSiteAudit.AuditRefNo = entity.AuditRefNo;
        tSiteAudit.AssignedUserID = entity.AssignedUserID;
        tSiteAudit.GeoLocationID = entity.GeoLocationID;
        tSiteAudit.OriginalDateDue = entity.OriginalDateDue;
        tSiteAudit.DateDue = entity.DateDue;
        tSiteAudit.AuditApproved = entity.AuditApproved;
        tSiteAudit.ApprovedBy = entity.ApprovedBy;
        tSiteAudit.ApprovedDate = entity.ApprovedDate;
        tSiteAudit.IsAuditReportSent = entity.IsAuditReportSent;
        tSiteAudit.Published = entity.Published;
        tSiteAudit.PublishBy = entity.PublishBy;
        tSiteAudit.PublishDate = entity.PublishDate;
        tSiteAudit.PublishURL = entity.PublishURL;
        tSiteAudit.SpecialInstructions = entity.SpecialInstructions;
        tSiteAudit.LaboratoryID = entity.LaboratoryID;
        tSiteAudit.ActionsNotRequired = entity.ActionsNotRequired;
        tSiteAudit.CommentsNotRequired = entity.CommentsNotRequired;
        tSiteAudit.IncidentsLogged = entity.IncidentsLogged;
        tSiteAudit.IsScheduled = entity.IsScheduled;
        tSiteAudit.AuditScore = entity.AuditScore;
        tSiteAudit.AuditPercentage = entity.AuditPercentage;
        tSiteAudit.AuditPassmark = entity.AuditPassmark;
        tSiteAudit.AuditComments = entity.AuditComments;
        tSiteAudit.AuditStartDate = entity.AuditStartDate;
        tSiteAudit.AuditEndDate = entity.AuditEndDate;
        tSiteAudit.IsComplete = entity.IsComplete;
        tSiteAudit.DateComplete = entity.DateComplete;
        tSiteAudit.IsExpired = entity.IsExpired;
        tSiteAudit.Active = entity.Active;
        tSiteAudit.LastUpdated = entity.LastUpdated == default ? DateTime.Now : entity.LastUpdated;
        tSiteAudit.UpdatedBy = string.IsNullOrWhiteSpace(entity.UpdatedBy)
            ? (string.IsNullOrWhiteSpace(tSiteAudit.UpdatedBy) ? "System" : tSiteAudit.UpdatedBy)
            : entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue));
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "Site Audit not found.",
                     ErrorCodes.NotFound));
            else
                return Task.FromResult(Result<int>.Failure(
                    $"Concurrency error: {ex.Message}",
                    ErrorCodes.ConcurrencyError));
        }
        catch (Exception ex)
        {
            return Task.FromResult(Result<int>.Failure(
                $"Update failed: {ex.Message}",
                ErrorCodes.UpdateFailed));
        }
    }

    public async Task<Result<int>> UpdateAsync(int id, SiteAudit entity)
    {
        // Fetch existing tracked entity
        var tSiteAudit = await GetByIdAsync(id);

        if (tSiteAudit is null)
            return Result<int>.Failure(
                "Site Audit not found.",
                 ErrorCodes.NotFound);

        if (tSiteAudit.SiteAuditID != entity.SiteAuditID)
            return Result<int>.Failure(
                "Site Audit ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tSiteAudit.AccountID = entity.AccountID;
        tSiteAudit.SiteID = entity.SiteID;
        tSiteAudit.AuditID = entity.AuditID;
        tSiteAudit.AuditRefNo = entity.AuditRefNo;
        tSiteAudit.AssignedUserID = entity.AssignedUserID;
        tSiteAudit.GeoLocationID = entity.GeoLocationID;
        tSiteAudit.OriginalDateDue = entity.OriginalDateDue;
        tSiteAudit.DateDue = entity.DateDue;
        tSiteAudit.AuditApproved = entity.AuditApproved;
        tSiteAudit.ApprovedBy = entity.ApprovedBy;
        tSiteAudit.ApprovedDate = entity.ApprovedDate;
        tSiteAudit.IsAuditReportSent = entity.IsAuditReportSent;
        tSiteAudit.Published = entity.Published;
        tSiteAudit.PublishBy = entity.PublishBy;
        tSiteAudit.PublishDate = entity.PublishDate;
        tSiteAudit.PublishURL = entity.PublishURL;
        tSiteAudit.SpecialInstructions = entity.SpecialInstructions;
        tSiteAudit.LaboratoryID = entity.LaboratoryID;
        tSiteAudit.ActionsNotRequired = entity.ActionsNotRequired;
        tSiteAudit.CommentsNotRequired = entity.CommentsNotRequired;
        tSiteAudit.IncidentsLogged = entity.IncidentsLogged;
        tSiteAudit.IsScheduled = entity.IsScheduled;
        tSiteAudit.AuditScore = entity.AuditScore;
        tSiteAudit.AuditPercentage = entity.AuditPercentage;
        tSiteAudit.AuditPassmark = entity.AuditPassmark;
        tSiteAudit.AuditComments = entity.AuditComments;
        tSiteAudit.AuditStartDate = entity.AuditStartDate;
        tSiteAudit.AuditEndDate = entity.AuditEndDate;
        tSiteAudit.IsComplete = entity.IsComplete;
        tSiteAudit.DateComplete = entity.DateComplete;
        tSiteAudit.IsExpired = entity.IsExpired;
        tSiteAudit.Active = entity.Active;
        tSiteAudit.LastUpdated = entity.LastUpdated == default ? DateTime.Now : entity.LastUpdated;
        tSiteAudit.UpdatedBy = string.IsNullOrWhiteSpace(entity.UpdatedBy)
            ? (string.IsNullOrWhiteSpace(tSiteAudit.UpdatedBy) ? "System" : tSiteAudit.UpdatedBy)
            : entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    await mEventPublisher.EntityUpdatedAsync(entity);

            return Result<int>.Success(tReturnValue);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!Exists(id))
                return Result<int>.Failure(
                    "Site Audit not found.",
                     ErrorCodes.NotFound);
            else
                return Result<int>.Failure(
                    $"Concurrency error: {ex.Message}",
                    ErrorCodes.ConcurrencyError);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure(
                $"Update failed: {ex.Message}",
                ErrorCodes.UpdateFailed);
        }
    }

    /// <summary>
    /// Gets a list of Audits by Site. 
    /// Links Audits to SiteAudit table
    /// This gives us a view of all audits for a site including scores and completion status
    /// </summary>
    /// <returns></returns>
    public async Task<IList<AuditSiteAuditViewModel>> GetAuditSiteAudits(int pageNumber = 1, int pageSize = 50)
    {
        if (pageNumber <= 0) pageNumber = 1;
        int skip = (pageNumber - 1) * pageSize;

        // Start from SiteAudit (no tracking). Do NOT re-join SiteAudit (sat) � it multiplies rows.
        var tQuery =
            from sa in mDbContext.SiteAudit.AsNoTracking()
             .Select(x => new SiteAuditQueryRow
             {
                 SiteAuditID = x.SiteAuditID,
                 AccountID = x.AccountID,
                 SiteID = x.SiteID,
                 AuditID = x.AuditID,
                 AssignedUserID = x.AssignedUserID,
                 AuditScore = x.AuditScore,
                 AuditPercentage = x.AuditPercentage,
                 AuditPassmark = x.AuditPassmark,
                 AuditComments = x.AuditComments,
                 AuditStartDate = x.AuditStartDate,
                 AuditEndDate = x.AuditEndDate,
                 DateComplete = x.DateComplete,
                 IsComplete = x.IsComplete,
                 Active = x.Active
             })
            join a in mDbContext.Audit.AsNoTracking() on sa.AuditID equals a.AuditID
            join s in mDbContext.Site.AsNoTracking() on sa.SiteID equals s.SiteID
            join acc in mDbContext.Account.AsNoTracking() on sa.AccountID equals acc.AccountID
            join ag in mDbContext.AuditGroup.AsNoTracking() on a.AuditGroupID equals ag.AuditGroupID
            join user in mDbContext.User.AsNoTracking() on a.ApprovedID equals user.UserID into user_join
            from user in user_join.DefaultIfEmpty()
            join rp in mDbContext.ReportProfile.AsNoTracking() on a.ReportProfileID equals rp.ReportProfileID into rp_join
            from rp in rp_join.DefaultIfEmpty()
            orderby sa.SiteAuditID
            select new AuditSiteAuditViewModel
            {
                SiteAuditID = sa.SiteAuditID,
                AuditID = sa.AuditID,
                AuditGroupID = a.AuditGroupID.HasValue ? (int)a.AuditGroupID!.Value : 0,
                AuditTitle = a.AuditTitle,
                TotalAuditScore = a.TotalAuditScore ?? 0,
                Passmark = a.Passmark ?? 0,
                AccountID = sa.AccountID,
                AccountName = acc.AccountName,
                SiteID = sa.SiteID,
                AssignedUserID = sa.AssignedUserID,
                SiteName = s.SiteName,
                AuditScore = sa.AuditScore,
                AuditPercentage = sa.AuditPercentage ?? 0,
                AuditPassmark = sa.AuditPassmark ?? 0,
                ApprovedID = a.ApprovedID,
                AuditAuthor = a.Author,
                AuditComments = sa.AuditComments,
                AuditStartDate = sa.AuditStartDate,
                AuditEndDate = sa.AuditEndDate,
                IsComplete = sa.IsComplete,
                DateCompleted = sa.DateComplete,
                ReportProfileID = a.ReportProfileID,
                AuditGroupName = ag.AuditGroupName,
                ApprovedUserName = user != null ? (user.FirstName + " " + user.LastName) : null
            };

        // Apply paging on the final projected query to ensure DB-level paging
        return await tQuery.Skip(skip).Take(pageSize).ToListAsync();
    }

    public async Task<IList<AuditSiteAuditViewModel>> GetAuditSiteAudits(
        SiteAuditFilterCriteria filter,
        int pageNumber = 1,
        int pageSize = 50)
    {
        if (pageNumber <= 0) pageNumber = 1;
        if (pageSize <= 0)
        {
            pageSize = 0;
        }

        int skip = pageSize > 0 ? (pageNumber - 1) * pageSize : 0;

        // Calculate effective audit start date
        var auditStartDate = filter.GetAuditStartDate();

        var tQuery =
            from sa in mDbContext.SiteAudit.AsNoTracking()
             .Select(x => new SiteAuditQueryRow
             {
                 SiteAuditID = x.SiteAuditID,
                 AccountID = x.AccountID,
                 SiteID = x.SiteID,
                 AuditID = x.AuditID,
                 AssignedUserID = x.AssignedUserID,
                 AuditScore = x.AuditScore,
                 AuditPercentage = x.AuditPercentage,
                 AuditPassmark = x.AuditPassmark,
                 AuditComments = x.AuditComments,
                 AuditStartDate = x.AuditStartDate,
                 AuditEndDate = x.AuditEndDate,
                 DateComplete = x.DateComplete,
                 IsComplete = x.IsComplete,
                 Active = x.Active
             })
            join a in mDbContext.Audit.AsNoTracking() on sa.AuditID equals a.AuditID
            join s in mDbContext.Site.AsNoTracking() on sa.SiteID equals s.SiteID
            join acc in mDbContext.Account.AsNoTracking() on sa.AccountID equals acc.AccountID
            join ag in mDbContext.AuditGroup.AsNoTracking() on a.AuditGroupID equals ag.AuditGroupID
            join user in mDbContext.User.AsNoTracking() on a.ApprovedID equals user.UserID into user_join
            from user in user_join.DefaultIfEmpty()
            join rp in mDbContext.ReportProfile.AsNoTracking() on a.ReportProfileID equals rp.ReportProfileID into rp_join
            from rp in rp_join.DefaultIfEmpty()
            where (!filter.IsComplete.HasValue || sa.IsComplete == filter.IsComplete.Value)
                && (!auditStartDate.HasValue || sa.AuditStartDate >= auditStartDate.Value)
                && (!filter.AuditEndDate.HasValue || sa.AuditStartDate <= filter.AuditEndDate.Value)
                && (!filter.AuditActiveStatus.HasValue || (sa.Active == filter.AuditActiveStatus.Value && a.Active == filter.AuditActiveStatus.Value))
                && (!filter.AccountID.HasValue || sa.AccountID == filter.AccountID.Value)
                && (!filter.SiteID.HasValue || sa.SiteID == filter.SiteID.Value)
                && (!filter.AuditGroupID.HasValue || a.AuditGroupID == filter.AuditGroupID.Value)
                && (!filter.AuditID.HasValue || sa.AuditID == filter.AuditID.Value)
                && (!filter.AssignedUserID.HasValue || sa.AssignedUserID == filter.AssignedUserID.Value)
            orderby sa.AuditStartDate descending
            select new AuditSiteAuditViewModel
            {
                SiteAuditID = sa.SiteAuditID,
                AuditID = sa.AuditID,
                AuditGroupID = a.AuditGroupID.HasValue ? (int)a.AuditGroupID!.Value : 0,
                AuditTitle = a.AuditTitle,
                TotalAuditScore = a.TotalAuditScore ?? 0,
                Passmark = a.Passmark ?? 0,
                AccountID = sa.AccountID,
                AccountName = acc.AccountName,
                SiteID = sa.SiteID,
                AssignedUserID = sa.AssignedUserID,
                SiteName = s.SiteName,
                AuditScore = sa.AuditScore,
                AuditPercentage = sa.AuditPercentage ?? 0,
                AuditPassmark = sa.AuditPassmark ?? 0,
                ApprovedID = a.ApprovedID,
                AuditAuthor = a.Author,
                AuditComments = sa.AuditComments,
                AuditStartDate = sa.AuditStartDate,
                AuditEndDate = sa.AuditEndDate,
                IsComplete = sa.IsComplete,
                DateCompleted = sa.DateComplete,
                ReportProfileID = a.ReportProfileID,
                AuditGroupName = ag.AuditGroupName,
                ApprovedUserName = user != null ? (user.FirstName + " " + user.LastName) : null
            };

        return await tQuery.Skip(skip).Take(pageSize).ToListAsync();
    }

    public async Task<int> GetAuditSiteAuditsCountAsync(SiteAuditFilterCriteria filter)
    {
        var auditStartDate = filter.GetAuditStartDate();

        var tQuery =
            from sa in mDbContext.SiteAudit.AsNoTracking()
            join a in mDbContext.Audit.AsNoTracking() on sa.AuditID equals a.AuditID
            where (!filter.IsComplete.HasValue || sa.IsComplete == filter.IsComplete.Value)
                && (!auditStartDate.HasValue || sa.AuditStartDate >= auditStartDate.Value)
                && (!filter.AuditEndDate.HasValue || sa.AuditStartDate <= filter.AuditEndDate.Value)
                && (!filter.AuditActiveStatus.HasValue || (sa.Active == filter.AuditActiveStatus.Value && a.Active == filter.AuditActiveStatus.Value))
                && (!filter.AccountID.HasValue || sa.AccountID == filter.AccountID.Value)
                && (!filter.SiteID.HasValue || sa.SiteID == filter.SiteID.Value)
                && (!filter.AuditGroupID.HasValue || a.AuditGroupID == filter.AuditGroupID.Value)
                && (!filter.AuditID.HasValue || sa.AuditID == filter.AuditID.Value)
                && (!filter.AssignedUserID.HasValue || sa.AssignedUserID == filter.AssignedUserID.Value)
            select sa.SiteAuditID;

        return await tQuery.CountAsync();
    }

    public async Task<IList<AuditSiteAuditViewModel>> GetAuditSiteAudits(SiteAuditFilterCriteria filter)
    {
        // Calculate effective from date        
        int tMaxRecords = filter.MaxRecords > 0
            ? filter.MaxRecords.Value
            : mDashboardFilterDefaults.MaxRecords;

        //int tDaysBack = filter.NumberOfAuditDays > 0
        //    ? filter.NumberOfAuditDays.Value
        //    : mDashboardFilterDefaults.NumberOfAuditDays;

        DateTime? tEffectiveAuditStartDate = filter.GetAuditStartDate();
        //tEffectiveAuditStartDate = DateTime.Now.AddDays(-tDaysBack);

        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            var tBaseQuery = mDbContext.SiteAudit
                 .AsNoTracking()
                 .Where(sa =>
                     (!filter.IsComplete.HasValue || sa.IsComplete == filter.IsComplete.Value)
                     && (!tEffectiveAuditStartDate.HasValue || sa.AuditStartDate >= tEffectiveAuditStartDate.Value)
                     && (!filter.AuditEndDate.HasValue || sa.AuditStartDate <= filter.AuditEndDate.Value)
                     && (!filter.AuditActiveStatus.HasValue || sa.Active == filter.AuditActiveStatus.Value)
                     && (!filter.AccountID.HasValue || sa.AccountID == filter.AccountID.Value)
                     && (!filter.SiteID.HasValue || sa.SiteID == filter.SiteID.Value)
                     && (!filter.AuditID.HasValue || sa.AuditID == filter.AuditID.Value)
                     && (!filter.AssignedUserID.HasValue || sa.AssignedUserID == filter.AssignedUserID.Value)
                 )
                .Select(x => new SiteAuditQueryRow
                {
                    SiteAuditID = x.SiteAuditID,
                    AccountID = x.AccountID,
                    SiteID = x.SiteID,
                    AuditID = x.AuditID,
                    AssignedUserID = x.AssignedUserID,
                    AuditScore = x.AuditScore,
                    AuditPercentage = x.AuditPercentage,
                    AuditPassmark = x.AuditPassmark,
                    AuditComments = x.AuditComments,
                    AuditStartDate = x.AuditStartDate,
                    AuditEndDate = x.AuditEndDate,
                    DateComplete = x.DateComplete,
                    IsComplete = x.IsComplete,
                    Active = x.Active
                });

            // Order by AuditStartDate descending and take max records before joining to optimize performance
            tBaseQuery = tBaseQuery
                .OrderByDescending(sa => sa.AuditStartDate)
                .Take(tMaxRecords);

            Debug.Print($"Base Query SQL: {tBaseQuery.ToQueryString()}");

            var tQuery = from sa in tBaseQuery
                             // Join Audit
                         join a in mDbContext.Audit.AsNoTracking()
                             on sa.AuditID equals a.AuditID

                         // Join Site
                         join s in mDbContext.Site.AsNoTracking()
                             on sa.SiteID equals s.SiteID

                         // Join Account
                         join acc in mDbContext.Account.AsNoTracking()
                             on sa.AccountID equals acc.AccountID

                         // Join AuditGroupName (left join because AuditGroupID is nullable in Audit)
                         join ag in mDbContext.AuditGroup.AsNoTracking()
                             on a.AuditGroupID equals ag.AuditGroupID

                         // Join User for ApprovedID (left join because ApprovedID is nullable in Audit)
                         join user in mDbContext.User.AsNoTracking()
                             on a.ApprovedID equals user.UserID into user_join
                         from user in user_join.DefaultIfEmpty()

                             // Join ReportProfile (left join because ReportProfileID is nullable in Audit)
                         join rp in mDbContext.ReportProfile.AsNoTracking()
                             on a.ReportProfileID equals rp.ReportProfileID into rp_join
                         from rp in rp_join.DefaultIfEmpty()
                         where (!filter.AuditActiveStatus.HasValue || a.Active == filter.AuditActiveStatus.Value)
                         && (!filter.AuditGroupID.HasValue || a.AuditGroupID == filter.AuditGroupID.Value)
                         orderby sa.AuditStartDate descending
                         select new AuditSiteAuditViewModel
                         {
                             SiteAuditID = sa.SiteAuditID,
                             AuditID = sa.AuditID,
                             AuditGroupID = a.AuditGroupID.HasValue ? (int)a.AuditGroupID!.Value : 0,
                             AuditTitle = a.AuditTitle,
                             TotalAuditScore = a.TotalAuditScore ?? 0,
                             Passmark = a.Passmark ?? 0,
                             AccountID = sa.AccountID,
                             AccountName = acc.AccountName,
                             SiteID = sa.SiteID,
                             AssignedUserID = sa.AssignedUserID,
                             SiteName = s.SiteName,
                             AuditScore = sa.AuditScore,
                             AuditPercentage = sa.AuditPercentage ?? 0,
                             AuditPassmark = sa.AuditPassmark ?? 0,
                             ApprovedID = a.ApprovedID,
                             AuditAuthor = a.Author,
                             AuditComments = sa.AuditComments,
                             AuditStartDate = sa.AuditStartDate,
                             AuditEndDate = sa.AuditEndDate,
                             IsComplete = sa.IsComplete,
                             DateCompleted = sa.DateComplete,
                             ReportProfileID = a.ReportProfileID,
                             AuditGroupName = ag.AuditGroupName,
                             ApprovedUserName = user != null ? (user.FirstName + " " + user.LastName) : null
                         };

            Debug.Print($"Query SQL: {tQuery.ToQueryString()}");

            return await tQuery.ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<Result<IList<AuditSiteAuditViewModel>>> GetAuditSiteAudits_ADONET(SiteAuditFilterCriteria filter)
    {
        var tSiteAudits = new List<AuditSiteAuditViewModel>();

        DateTime? tEffectiveFromDate = filter.GetAuditStartDate();

        // Get the underlying EF-managed connection.
        var tConnection = mDbContext.Database.GetDbConnection();

        var tProcedureName = "sp_GetSiteAuditsFiltered";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName);

        foreach (var tParameter in tParameters)
        {
            switch (tParameter.ParameterName)
            {
                case "@IsComplete":
                    tParameter.Value = (object?)filter.IsComplete ?? DBNull.Value;
                    break;
                case "@AuditStartDate":
                    tParameter.Value = (object?)tEffectiveFromDate ?? DBNull.Value;
                    break;
                case "@AuditEndDate":
                    tParameter.Value = (object?)filter.AuditEndDate ?? DBNull.Value;
                    break;
                case "@AuditActiveStatus":
                    tParameter.Value = (object?)filter.AuditActiveStatus ?? DBNull.Value;
                    break;
                case "@AccountID":
                    tParameter.Value = (object?)filter.AccountID ?? DBNull.Value;
                    break;
                case "@SiteID":
                    tParameter.Value = (object?)filter.SiteID ?? DBNull.Value;
                    break;
                case "@AuditGroupID":
                    tParameter.Value = (object?)filter.AuditGroupID ?? DBNull.Value;
                    break;
                case "@AuditID":
                    tParameter.Value = (object?)filter.AuditID ?? DBNull.Value;
                    break;
                case "@AssignedUserID":
                    tParameter.Value = (object?)filter.AssignedUserID ?? DBNull.Value;
                    break;
                default:
                    break;
            }
        }

        using (var tCmd = tConnection.CreateCommand())
        {
            var tPreviousTimeout = tCmd.CommandTimeout;
            tCmd.CommandTimeout = mSqlServerOverridesOptions.CommandTimeout;
            tCmd.CommandType = CommandType.StoredProcedure;
            tCmd.CommandText = tProcedureName;
            tCmd.Parameters.AddRange(tParameters);

            try
            {
                if (tConnection.State != ConnectionState.Open)
                    await tConnection.OpenAsync();

                using (var tReader = await tCmd.ExecuteReaderAsync())
                {
                    int tOrdinalSiteAuditID = tReader.GetOrdinal("SiteAuditID");
                    int tOrdinalAuditID = tReader.GetOrdinal("AuditID");
                    int tOrdinalAuditGroupID = tReader.GetOrdinal("AuditGroupID");
                    int tOrdinalAuditTitle = tReader.GetOrdinal("AuditTitle");
                    int tOrdinalTotalAuditScore = tReader.GetOrdinal("TotalAuditScore");
                    int tOrdinalPassmark = tReader.GetOrdinal("Passmark");
                    int tOrdinalAccountID = tReader.GetOrdinal("AccountID");
                    int tOrdinalAccountName = tReader.GetOrdinal("AccountName");
                    int tOrdinalSiteID = tReader.GetOrdinal("SiteID");
                    int tOrdinalAssignedUserID = tReader.GetOrdinal("AssignedUserID");
                    int tOrdinalSiteName = tReader.GetOrdinal("SiteName");
                    int tOrdinalAuditScore = tReader.GetOrdinal("AuditScore");
                    int tOrdinalAuditPercentage = tReader.GetOrdinal("AuditPercentage");
                    int tOrdinalAuditPassmark = tReader.GetOrdinal("AuditPassmark");
                    int tOrdinalApprovedID = tReader.GetOrdinal("ApprovedID");
                    int tOrdinalAuditAuthor = tReader.GetOrdinal("AuditAuthor");
                    int tOrdinalAuditComments = tReader.GetOrdinal("AuditComments");
                    int tOrdinalAuditStartDate = tReader.GetOrdinal("AuditStartDate");
                    int tOrdinalAuditEndDate = tReader.GetOrdinal("AuditEndDate");
                    int tOrdinalIsComplete = tReader.GetOrdinal("IsComplete");
                    int tOrdinalDateCompleted = tReader.GetOrdinal("DateCompleted");
                    int tOrdinalReportProfileID = tReader.GetOrdinal("ReportProfileID");
                    int tOrdinalAuditGroupName = tReader.GetOrdinal("AuditGroupName");
                    int tOrdinalApprovedUserName = tReader.GetOrdinal("ApprovedUserName");

                    if (!tReader.HasRows)
                    {
                        return Result<IList<AuditSiteAuditViewModel>>.Failure(
                            "No rows returned.",
                            ErrorCodes.NotFound);
                    }

                    while (await tReader.ReadAsync())
                    {
                        var tSiteAudit = new AuditSiteAuditViewModel
                        {
                            SiteAuditID = tReader.GetInt32(tOrdinalSiteAuditID),
                            AuditID = tReader.GetInt32(tOrdinalAuditID),
                            AuditGroupID = tReader.IsDBNull(tOrdinalAuditGroupID) ? 0 : tReader.GetInt32(tOrdinalAuditGroupID),
                            AuditTitle = tReader.IsDBNull(tOrdinalAuditTitle) ? null : tReader.GetString(tOrdinalAuditTitle),
                            TotalAuditScore = tReader.IsDBNull(tOrdinalTotalAuditScore) ? 0 : tReader.GetInt32(tOrdinalTotalAuditScore),
                            Passmark = tReader.IsDBNull(tOrdinalPassmark) ? 0 : tReader.GetDecimal(tOrdinalPassmark),
                            AccountID = tReader.GetInt32(tOrdinalAccountID),
                            AccountName = tReader.IsDBNull(tOrdinalAccountName) ? null : tReader.GetString(tOrdinalAccountName),
                            SiteID = tReader.GetInt32(tOrdinalSiteID),
                            AssignedUserID = tReader.GetInt32(tOrdinalAssignedUserID),
                            SiteName = tReader.IsDBNull(tOrdinalSiteName) ? null : tReader.GetString(tOrdinalSiteName),
                            AuditScore = tReader.IsDBNull(tOrdinalAuditScore) ? null : tReader.GetString(tOrdinalAuditScore),
                            AuditPercentage = tReader.IsDBNull(tOrdinalAuditPercentage) ? 0 : tReader.GetDecimal(tOrdinalAuditPercentage),
                            AuditPassmark = tReader.IsDBNull(tOrdinalAuditPassmark) ? 0 : tReader.GetDecimal(tOrdinalAuditPassmark),
                            ApprovedID = tReader.IsDBNull(tOrdinalApprovedID) ? null : tReader.GetInt32(tOrdinalApprovedID),
                            AuditAuthor = tReader.IsDBNull(tOrdinalAuditAuthor) ? null : tReader.GetString(tOrdinalAuditAuthor),
                            AuditComments = tReader.IsDBNull(tOrdinalAuditComments) ? null : tReader.GetString(tOrdinalAuditComments),
                            AuditStartDate = tReader.IsDBNull(tOrdinalAuditStartDate) ? null : tReader.GetDateTime(tOrdinalAuditStartDate),
                            AuditEndDate = tReader.IsDBNull(tOrdinalAuditEndDate) ? null : tReader.GetDateTime(tOrdinalAuditEndDate),
                            IsComplete = tReader.GetBoolean(tOrdinalIsComplete),
                            DateCompleted = tReader.IsDBNull(tOrdinalDateCompleted) ? null : tReader.GetDateTime(tOrdinalDateCompleted),
                            ReportProfileID = tReader.IsDBNull(tOrdinalReportProfileID) ? null : tReader.GetInt32(tOrdinalReportProfileID),
                            AuditGroupName = tReader.IsDBNull(tOrdinalAuditGroupName) ? null : tReader.GetString(tOrdinalAuditGroupName),
                            ApprovedUserName = tReader.IsDBNull(tOrdinalApprovedUserName) ? null : tReader.GetString(tOrdinalApprovedUserName)
                        };

                        tSiteAudits.Add(tSiteAudit);
                    }
                }

                return Result<IList<AuditSiteAuditViewModel>>.Success(tSiteAudits);
            }
            catch (SqlException ex)
            {
                return Result<IList<AuditSiteAuditViewModel>>.Failure(
                    $"Database error during query execution: {ex.Message}",
                    ErrorCodes.DatabaseError);
            }
            catch (Exception ex)
            {
                return Result<IList<AuditSiteAuditViewModel>>.Failure(
                    $"Query execution failed: {ex.Message}",
                    ErrorCodes.QueryExecutionFailed);
            }
            finally
            {
                tCmd.CommandTimeout = tPreviousTimeout;
            }
        }
    }

    public async Task<Result<IList<SiteAuditResponse>>> GetSiteAuditList_ADONET(SiteAuditFilterCriteria filter)
    {
        var tSiteAudits = new List<SiteAuditResponse>();

        DateTime? tEffectiveFromDate = filter.GetAuditStartDate();

        var tConnection = mDbContext.Database.GetDbConnection();

        var tProcedureName = "sp_GetSiteAuditListFiltered";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName);

        foreach (var tParameter in tParameters)
        {
            switch (tParameter.ParameterName)
            {
                case "@IsComplete":
                    tParameter.Value = (object?)filter.IsComplete ?? DBNull.Value;
                    break;
                case "@AuditStartDate":
                    tParameter.Value = (object?)tEffectiveFromDate ?? DBNull.Value;
                    break;
                case "@AuditEndDate":
                    tParameter.Value = (object?)filter.AuditEndDate ?? DBNull.Value;
                    break;
                case "@AuditActiveStatus":
                    tParameter.Value = (object?)filter.AuditActiveStatus ?? DBNull.Value;
                    break;
                case "@AccountID":
                    tParameter.Value = (object?)filter.AccountID ?? DBNull.Value;
                    break;
                case "@SiteID":
                    tParameter.Value = (object?)filter.SiteID ?? DBNull.Value;
                    break;
                case "@AuditGroupID":
                    tParameter.Value = (object?)filter.AuditGroupID ?? DBNull.Value;
                    break;
                case "@AuditID":
                    tParameter.Value = (object?)filter.AuditID ?? DBNull.Value;
                    break;
                case "@AssignedUserID":
                    tParameter.Value = (object?)filter.AssignedUserID ?? DBNull.Value;
                    break;
                case "@MaxRecords":
                    tParameter.Value = (object?)filter.MaxRecords ?? mDashboardFilterDefaults.MaxRecords;
                    break;
                default:
                    break;
            }
        }

        using (var tCmd = tConnection.CreateCommand())
        {
            var tPreviousTimeout = tCmd.CommandTimeout;
            tCmd.CommandTimeout = mSqlServerOverridesOptions.CommandTimeout;
            tCmd.CommandType = CommandType.StoredProcedure;
            tCmd.CommandText = tProcedureName;
            tCmd.Parameters.AddRange(tParameters);

            try
            {
                if (tConnection.State != ConnectionState.Open)
                    await tConnection.OpenAsync();

                using (var tReader = await tCmd.ExecuteReaderAsync())
                {
                    if (!tReader.HasRows)
                        return Result<IList<SiteAuditResponse>>.Success(tSiteAudits);

                    int tOrdinalSiteAuditID = tReader.GetOrdinal("SiteAuditID");
                    int tOrdinalAccountID = tReader.GetOrdinal("AccountID");
                    int tOrdinalSiteID = tReader.GetOrdinal("SiteID");
                    int tOrdinalAuditGroupID = tReader.GetOrdinal("AuditGroupID");
                    int tOrdinalAuditID = tReader.GetOrdinal("AuditID");
                    int tOrdinalAuditScore = tReader.GetOrdinal("AuditScore");
                    int tOrdinalAuditPercentage = tReader.GetOrdinal("AuditPercentage");
                    int tOrdinalAuditPassmark = tReader.GetOrdinal("AuditPassmark");
                    int tOrdinalAuditRefNo = tReader.GetOrdinal("AuditRefNo");
                    int tOrdinalAssignedUserID = tReader.GetOrdinal("AssignedUserID");
                    int tOrdinalGeoLocationID = tReader.GetOrdinal("GeoLocationID");
                    int tOrdinalOriginalDateDue = tReader.GetOrdinal("OriginalDateDue");
                    int tOrdinalDateDue = tReader.GetOrdinal("DateDue");
                    int tOrdinalAuditStartDate = tReader.GetOrdinal("AuditStartDate");
                    int tOrdinalAuditEndDate = tReader.GetOrdinal("AuditEndDate");
                    int tOrdinalIsComplete = tReader.GetOrdinal("IsComplete");
                    int tOrdinalDateComplete = tReader.GetOrdinal("DateComplete");
                    int tOrdinalIsScheduled = tReader.GetOrdinal("IsScheduled");
                    int tOrdinalAuditApproved = tReader.GetOrdinal("AuditApproved");
                    int tOrdinalApprovedBy = tReader.GetOrdinal("ApprovedBy");
                    int tOrdinalApprovedDate = tReader.GetOrdinal("ApprovedDate");
                    int tOrdinalIsAuditReportSent = tReader.GetOrdinal("IsAuditReportSent");
                    int tOrdinalPublished = tReader.GetOrdinal("Published");
                    int tOrdinalPublishBy = tReader.GetOrdinal("PublishBy");
                    int tOrdinalPublishDate = tReader.GetOrdinal("PublishDate");
                    int tOrdinalPublishURL = tReader.GetOrdinal("PublishURL");
                    int tOrdinalSpecialInstructions = tReader.GetOrdinal("SpecialInstructions");
                    int tOrdinalAuditComments = tReader.GetOrdinal("AuditComments");
                    int tOrdinalActionsNotRequired = tReader.GetOrdinal("ActionsNotRequired");
                    int tOrdinalCommentsNotRequired = tReader.GetOrdinal("CommentsNotRequired");
                    int tOrdinalLaboratoryID = tReader.GetOrdinal("LaboratoryID");
                    int tOrdinalIncidentsLogged = tReader.GetOrdinal("IncidentsLogged");
                    int tOrdinalLastUpdated = tReader.GetOrdinal("LastUpdated");
                    int tOrdinalUpdatedBy = tReader.GetOrdinal("UpdatedBy");
                    int tOrdinalIsExpired = tReader.GetOrdinal("IsExpired");
                    int tOrdinalActive = tReader.GetOrdinal("Active");

                    while (await tReader.ReadAsync())
                    {
                        tSiteAudits.Add(new SiteAuditResponse
                        {
                            SiteAuditID = tReader.IsDBNull(tOrdinalSiteAuditID) ? 0 : tReader.GetInt32(tOrdinalSiteAuditID),
                            AccountID = tReader.IsDBNull(tOrdinalAccountID) ? 0 : tReader.GetInt32(tOrdinalAccountID),
                            SiteID = tReader.IsDBNull(tOrdinalSiteID) ? 0 : tReader.GetInt32(tOrdinalSiteID),
                            AuditID = tReader.IsDBNull(tOrdinalAuditID) ? 0 : tReader.GetInt32(tOrdinalAuditID),
                            AuditScore = tReader.IsDBNull(tOrdinalAuditScore) ? null : tReader.GetString(tOrdinalAuditScore),
                            AuditPercentage = tReader.IsDBNull(tOrdinalAuditPercentage) ? null : tReader.GetDecimal(tOrdinalAuditPercentage),
                            AuditPassmark = tReader.IsDBNull(tOrdinalAuditPassmark) ? null : tReader.GetDecimal(tOrdinalAuditPassmark),
                            AuditRefNo = tReader.IsDBNull(tOrdinalAuditRefNo) ? null : tReader.GetString(tOrdinalAuditRefNo),
                            AssignedUserID = tReader.IsDBNull(tOrdinalAssignedUserID) ? 0 : tReader.GetInt32(tOrdinalAssignedUserID),
                            GeoLocationID = tReader.IsDBNull(tOrdinalGeoLocationID) ? 0 : tReader.GetInt32(tOrdinalGeoLocationID),
                            OriginalDateDue = tReader.IsDBNull(tOrdinalOriginalDateDue) ? DateTime.MinValue : tReader.GetDateTime(tOrdinalOriginalDateDue),
                            DateDue = tReader.IsDBNull(tOrdinalDateDue) ? DateTime.MinValue : tReader.GetDateTime(tOrdinalDateDue),
                            AuditStartDate = tReader.IsDBNull(tOrdinalAuditStartDate) ? null : tReader.GetDateTime(tOrdinalAuditStartDate),
                            AuditEndDate = tReader.IsDBNull(tOrdinalAuditEndDate) ? null : tReader.GetDateTime(tOrdinalAuditEndDate),
                            IsComplete = !tReader.IsDBNull(tOrdinalIsComplete) && tReader.GetBoolean(tOrdinalIsComplete),
                            DateComplete = tReader.IsDBNull(tOrdinalDateComplete) ? null : tReader.GetDateTime(tOrdinalDateComplete),
                            IsScheduled = tReader.IsDBNull(tOrdinalIsScheduled) ? null : tReader.GetBoolean(tOrdinalIsScheduled),
                            AuditApproved = !tReader.IsDBNull(tOrdinalAuditApproved) && tReader.GetBoolean(tOrdinalAuditApproved),
                            ApprovedBy = tReader.IsDBNull(tOrdinalApprovedBy) ? null : tReader.GetString(tOrdinalApprovedBy),
                            ApprovedDate = tReader.IsDBNull(tOrdinalApprovedDate) ? null : tReader.GetDateTime(tOrdinalApprovedDate),
                            IsAuditReportSent = tReader.IsDBNull(tOrdinalIsAuditReportSent) ? null : tReader.GetBoolean(tOrdinalIsAuditReportSent),
                            Published = tReader.IsDBNull(tOrdinalPublished) ? null : tReader.GetBoolean(tOrdinalPublished),
                            PublishBy = tReader.IsDBNull(tOrdinalPublishBy) ? null : tReader.GetString(tOrdinalPublishBy),
                            PublishDate = tReader.IsDBNull(tOrdinalPublishDate) ? null : tReader.GetDateTime(tOrdinalPublishDate),
                            PublishURL = tReader.IsDBNull(tOrdinalPublishURL) ? null : tReader.GetString(tOrdinalPublishURL),
                            SpecialInstructions = tReader.IsDBNull(tOrdinalSpecialInstructions) ? null : tReader.GetString(tOrdinalSpecialInstructions),
                            AuditComments = tReader.IsDBNull(tOrdinalAuditComments) ? null : tReader.GetString(tOrdinalAuditComments),
                            ActionsNotRequired = !tReader.IsDBNull(tOrdinalActionsNotRequired) && tReader.GetBoolean(tOrdinalActionsNotRequired),
                            CommentsNotRequired = !tReader.IsDBNull(tOrdinalCommentsNotRequired) && tReader.GetBoolean(tOrdinalCommentsNotRequired),
                            LaboratoryID = tReader.IsDBNull(tOrdinalLaboratoryID) ? null : tReader.GetInt32(tOrdinalLaboratoryID),
                            IncidentsLogged = !tReader.IsDBNull(tOrdinalIncidentsLogged) && tReader.GetBoolean(tOrdinalIncidentsLogged),
                            LastUpdated = tReader.IsDBNull(tOrdinalLastUpdated) ? DateTime.MinValue : tReader.GetDateTime(tOrdinalLastUpdated),
                            UpdatedBy = tReader.IsDBNull(tOrdinalUpdatedBy) ? null : tReader.GetString(tOrdinalUpdatedBy),
                            IsExpired = !tReader.IsDBNull(tOrdinalIsExpired) && tReader.GetBoolean(tOrdinalIsExpired),
                            Active = !tReader.IsDBNull(tOrdinalActive) && tReader.GetBoolean(tOrdinalActive)
                        });
                    }
                }

                return Result<IList<SiteAuditResponse>>.Success(tSiteAudits);
            }
            catch (SqlException ex)
            {
                return Result<IList<SiteAuditResponse>>.Failure(
                    $"Database error during query execution: {ex.Message}",
                    ErrorCodes.DatabaseError);
            }
            catch (Exception ex)
            {
                return Result<IList<SiteAuditResponse>>.Failure(
                    $"Query execution failed: {ex.Message}",
                    ErrorCodes.QueryExecutionFailed);
            }
            finally
            {
                tCmd.CommandTimeout = tPreviousTimeout;
            }
        }
    }

    public async Task<Result<(IList<AuditSiteAuditViewModel> Rows, int TotalCount)>> GetSiteAuditsPaged_ADONET(
        SiteAuditFilterCriteria filter,
        int skip,
        int take)
    {
        var tSiteAudits = new List<AuditSiteAuditViewModel>();
        int tTotalCount = 0;

        DateTime? tEffectiveFromDate = filter.GetAuditStartDate();

        var tConnection = mDbContext.Database.GetDbConnection();

        var tProcedureName = "sp_GetSiteAuditsFilteredPaged";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName);

        foreach (var tParameter in tParameters)
        {
            switch (tParameter.ParameterName)
            {
                case "@IsComplete":
                    tParameter.Value = (object?)filter.IsComplete ?? DBNull.Value;
                    break;
                case "@AuditStartDate":
                    tParameter.Value = (object?)tEffectiveFromDate ?? DBNull.Value;
                    break;
                case "@AuditEndDate":
                    tParameter.Value = (object?)filter.AuditEndDate ?? DBNull.Value;
                    break;
                case "@AuditActiveStatus":
                    tParameter.Value = (object?)filter.AuditActiveStatus ?? DBNull.Value;
                    break;
                case "@AccountID":
                    tParameter.Value = (object?)filter.AccountID ?? DBNull.Value;
                    break;
                case "@SiteID":
                    tParameter.Value = (object?)filter.SiteID ?? DBNull.Value;
                    break;
                case "@AuditGroupID":
                    tParameter.Value = (object?)filter.AuditGroupID ?? DBNull.Value;
                    break;
                case "@AuditID":
                    tParameter.Value = (object?)filter.AuditID ?? DBNull.Value;
                    break;
                case "@AssignedUserID":
                    tParameter.Value = (object?)filter.AssignedUserID ?? DBNull.Value;
                    break;
                case "@Skip":
                    tParameter.Value = skip;
                    break;
                case "@Take":
                    tParameter.Value = take;
                    break;
                default:
                    break;
            }
        }

        using (var tCmd = tConnection.CreateCommand())
        {
            var tPreviousTimeout = tCmd.CommandTimeout;
            tCmd.CommandTimeout = mSqlServerOverridesOptions.CommandTimeout;
            tCmd.CommandType = CommandType.StoredProcedure;
            tCmd.CommandText = tProcedureName;
            tCmd.Parameters.AddRange(tParameters);

            try
            {
                if (tConnection.State != ConnectionState.Open)
                    await tConnection.OpenAsync();

                using (var tReader = await tCmd.ExecuteReaderAsync())
                {
                    if (!tReader.HasRows)
                        return Result<(IList<AuditSiteAuditViewModel> Rows, int TotalCount)>.Success((tSiteAudits, 0));

                    int tOrdinalSiteAuditID = tReader.GetOrdinal("SiteAuditID");
                    int tOrdinalAuditID = tReader.GetOrdinal("AuditID");
                    int tOrdinalAuditGroupID = tReader.GetOrdinal("AuditGroupID");
                    int tOrdinalAuditTitle = tReader.GetOrdinal("AuditTitle");
                    int tOrdinalTotalAuditScore = tReader.GetOrdinal("TotalAuditScore");
                    int tOrdinalPassmark = tReader.GetOrdinal("Passmark");
                    int tOrdinalAccountID = tReader.GetOrdinal("AccountID");
                    int tOrdinalAccountName = tReader.GetOrdinal("AccountName");
                    int tOrdinalSiteID = tReader.GetOrdinal("SiteID");
                    int tOrdinalAssignedUserID = tReader.GetOrdinal("AssignedUserID");
                    int tOrdinalSiteName = tReader.GetOrdinal("SiteName");
                    int tOrdinalAuditScore = tReader.GetOrdinal("AuditScore");
                    int tOrdinalAuditPercentage = tReader.GetOrdinal("AuditPercentage");
                    int tOrdinalAuditPassmark = tReader.GetOrdinal("AuditPassmark");
                    int tOrdinalApprovedID = tReader.GetOrdinal("ApprovedID");
                    int tOrdinalAuditAuthor = tReader.GetOrdinal("AuditAuthor");
                    int tOrdinalAuditComments = tReader.GetOrdinal("AuditComments");
                    int tOrdinalAuditStartDate = tReader.GetOrdinal("AuditStartDate");
                    int tOrdinalAuditEndDate = tReader.GetOrdinal("AuditEndDate");
                    int tOrdinalIsComplete = tReader.GetOrdinal("IsComplete");
                    int tOrdinalDateCompleted = tReader.GetOrdinal("DateCompleted");
                    int tOrdinalReportProfileID = tReader.GetOrdinal("ReportProfileID");
                    int tOrdinalAuditGroupName = tReader.GetOrdinal("AuditGroupName");
                    int tOrdinalApprovedUserName = tReader.GetOrdinal("ApprovedUserName");
                    int tOrdinalTotalCount = tReader.GetOrdinal("TotalCount");

                    while (await tReader.ReadAsync())
                    {
                        if (tTotalCount == 0 && !tReader.IsDBNull(tOrdinalTotalCount))
                            tTotalCount = tReader.GetInt32(tOrdinalTotalCount);

                        var tSiteAudit = new AuditSiteAuditViewModel
                        {
                            SiteAuditID = tReader.GetInt32(tOrdinalSiteAuditID),
                            AuditID = tReader.GetInt32(tOrdinalAuditID),
                            AuditGroupID = tReader.IsDBNull(tOrdinalAuditGroupID) ? 0 : tReader.GetInt32(tOrdinalAuditGroupID),
                            AuditTitle = tReader.IsDBNull(tOrdinalAuditTitle) ? null : tReader.GetString(tOrdinalAuditTitle),
                            TotalAuditScore = tReader.IsDBNull(tOrdinalTotalAuditScore) ? 0 : tReader.GetInt32(tOrdinalTotalAuditScore),
                            Passmark = tReader.IsDBNull(tOrdinalPassmark) ? 0 : tReader.GetDecimal(tOrdinalPassmark),
                            AccountID = tReader.GetInt32(tOrdinalAccountID),
                            AccountName = tReader.IsDBNull(tOrdinalAccountName) ? null : tReader.GetString(tOrdinalAccountName),
                            SiteID = tReader.GetInt32(tOrdinalSiteID),
                            AssignedUserID = tReader.GetInt32(tOrdinalAssignedUserID),
                            SiteName = tReader.IsDBNull(tOrdinalSiteName) ? null : tReader.GetString(tOrdinalSiteName),
                            AuditScore = tReader.IsDBNull(tOrdinalAuditScore) ? null : tReader.GetString(tOrdinalAuditScore),
                            AuditPercentage = tReader.IsDBNull(tOrdinalAuditPercentage) ? 0 : tReader.GetDecimal(tOrdinalAuditPercentage),
                            AuditPassmark = tReader.IsDBNull(tOrdinalAuditPassmark) ? 0 : tReader.GetDecimal(tOrdinalAuditPassmark),
                            ApprovedID = tReader.IsDBNull(tOrdinalApprovedID) ? null : tReader.GetInt32(tOrdinalApprovedID),
                            AuditAuthor = tReader.IsDBNull(tOrdinalAuditAuthor) ? null : tReader.GetString(tOrdinalAuditAuthor),
                            AuditComments = tReader.IsDBNull(tOrdinalAuditComments) ? null : tReader.GetString(tOrdinalAuditComments),
                            AuditStartDate = tReader.IsDBNull(tOrdinalAuditStartDate) ? null : tReader.GetDateTime(tOrdinalAuditStartDate),
                            AuditEndDate = tReader.IsDBNull(tOrdinalAuditEndDate) ? null : tReader.GetDateTime(tOrdinalAuditEndDate),
                            IsComplete = tReader.GetBoolean(tOrdinalIsComplete),
                            DateCompleted = tReader.IsDBNull(tOrdinalDateCompleted) ? null : tReader.GetDateTime(tOrdinalDateCompleted),
                            ReportProfileID = tReader.IsDBNull(tOrdinalReportProfileID) ? null : tReader.GetInt32(tOrdinalReportProfileID),
                            AuditGroupName = tReader.IsDBNull(tOrdinalAuditGroupName) ? null : tReader.GetString(tOrdinalAuditGroupName),
                            ApprovedUserName = tReader.IsDBNull(tOrdinalApprovedUserName) ? null : tReader.GetString(tOrdinalApprovedUserName)
                        };

                        tSiteAudits.Add(tSiteAudit);
                    }
                }

                return Result<(IList<AuditSiteAuditViewModel> Rows, int TotalCount)>.Success((tSiteAudits, tTotalCount));
            }
            catch (SqlException ex)
            {
                return Result<(IList<AuditSiteAuditViewModel> Rows, int TotalCount)>.Failure(
                    $"Database error during query execution: {ex.Message}",
                    ErrorCodes.DatabaseError);
            }
            catch (Exception ex)
            {
                return Result<(IList<AuditSiteAuditViewModel> Rows, int TotalCount)>.Failure(
                    $"Query execution failed: {ex.Message}",
                    ErrorCodes.QueryExecutionFailed);
            }
            finally
            {
                tCmd.CommandTimeout = tPreviousTimeout;
            }
        }
    }

    public async Task<Result<(IList<SiteAuditResponse> Rows, int TotalCount)>> GetSiteAuditsFilteredPaged_ADONET(
        SiteAuditFilterCriteria filter,
        int skip,
        int take)
    {
        try
        {
            if (skip < 0)
                skip = 0;

            if (take <= 0)
                take = 10;

            var tEffectiveFromDate = filter.GetAuditStartDate();

            var tFilteredQuery =
                from sa in mDbContext.SiteAudit.AsNoTracking()
                join a in mDbContext.Audit.AsNoTracking() on sa.AuditID equals a.AuditID
                where (!filter.IsComplete.HasValue || sa.IsComplete == filter.IsComplete.Value)
                    && (!tEffectiveFromDate.HasValue || sa.AuditStartDate >= tEffectiveFromDate.Value)
                    && (!filter.AuditEndDate.HasValue || sa.AuditStartDate <= filter.AuditEndDate.Value)
                    && (!filter.AuditActiveStatus.HasValue || (sa.Active == filter.AuditActiveStatus.Value && a.Active == filter.AuditActiveStatus.Value))
                    && (!filter.AccountID.HasValue || sa.AccountID == filter.AccountID.Value)
                    && (!filter.SiteID.HasValue || sa.SiteID == filter.SiteID.Value)
                    && (!filter.AuditGroupID.HasValue || a.AuditGroupID == filter.AuditGroupID.Value)
                    && (!filter.AuditID.HasValue || sa.AuditID == filter.AuditID.Value)
                    && (!filter.AssignedUserID.HasValue || sa.AssignedUserID == filter.AssignedUserID.Value)
                select sa;

            var tTotalCount = await tFilteredQuery.CountAsync().ConfigureAwait(false);

            var tRows = await tFilteredQuery
                .OrderByDescending(sa => sa.SiteAuditID)
                .Skip(skip)
                .Take(take)
                .Select(sa => new SiteAuditResponse
                {
                    SiteAuditID = sa.SiteAuditID,
                    AccountID = sa.AccountID,
                    SiteID = sa.SiteID,
                    AuditID = sa.AuditID,
                    AuditScore = sa.AuditScore,
                    AuditPercentage = sa.AuditPercentage,
                    AuditPassmark = sa.AuditPassmark,
                    AuditRefNo = sa.AuditRefNo,
                    AssignedUserID = sa.AssignedUserID,
                    GeoLocationID = sa.GeoLocationID,
                    OriginalDateDue = sa.OriginalDateDue,
                    DateDue = sa.DateDue,
                    AuditStartDate = sa.AuditStartDate,
                    AuditEndDate = sa.AuditEndDate,
                    IsComplete = sa.IsComplete,
                    DateComplete = sa.DateComplete,
                    IsScheduled = sa.IsScheduled,
                    AuditApproved = sa.AuditApproved,
                    ApprovedBy = sa.ApprovedBy,
                    ApprovedDate = sa.ApprovedDate,
                    IsAuditReportSent = sa.IsAuditReportSent,
                    Published = sa.Published,
                    PublishBy = sa.PublishBy,
                    PublishDate = sa.PublishDate,
                    PublishURL = sa.PublishURL,
                    SpecialInstructions = sa.SpecialInstructions,
                    AuditComments = sa.AuditComments,
                    ActionsNotRequired = sa.ActionsNotRequired,
                    CommentsNotRequired = sa.CommentsNotRequired,
                    LaboratoryID = sa.LaboratoryID,
                    IncidentsLogged = sa.IncidentsLogged,
                    LastUpdated = sa.LastUpdated,
                    UpdatedBy = sa.UpdatedBy,
                    IsExpired = sa.IsExpired,
                    Active = sa.Active
                })
                .ToListAsync()
                .ConfigureAwait(false);

            return Result<(IList<SiteAuditResponse> Rows, int TotalCount)>.Success((tRows, tTotalCount));
        }
        catch (Exception ex)
        {
            return Result<(IList<SiteAuditResponse> Rows, int TotalCount)>.Failure(
                $"Query execution failed: {ex.Message}",
                ErrorCodes.QueryExecutionFailed);
        }
    }

    // Keep dashboard on the existing stored procedure path until explicitly migrated.
    public async Task<Result<IList<AuditSiteAuditViewModel>>> GetAuditSiteAudits_Dashboard_ADONET(SiteAuditFilterCriteria filter)
    {
        var tSiteAudits = new List<AuditSiteAuditViewModel>();

        int tMaxRecords = filter.MaxRecords > 0
            ? filter.MaxRecords.Value
            : mDashboardFilterDefaults.MaxRecords;

        DateTime? tEffectiveFromDate = filter.AuditStartDate;

        /* Get the underlying database connection from the DbContext. 
         * This is an open connection that EF Core manages, so we don't dispose it here.
         */
        var tConnection = mDbContext.Database.GetDbConnection();

        var tProcedureName = "sp_GetSiteAudits";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName);
        var tInputParameters = PopulateParameters(tMaxRecords, tEffectiveFromDate, filter, tParameters);

        using (var tCmd = tConnection.CreateCommand())
        {
            var tPreviousTimeout = tCmd.CommandTimeout;
            tCmd.CommandTimeout = mSqlServerOverridesOptions.CommandTimeout;
            tCmd.CommandType = CommandType.StoredProcedure;
            tCmd.CommandText = tProcedureName;
            tCmd.Parameters.AddRange(tInputParameters);

            try
            {
                if (tConnection.State != ConnectionState.Open)
                    await tConnection.OpenAsync();

                using (var tReader = await tCmd.ExecuteReaderAsync())
                {
                    // Prepare ordinal positions for better readability and performance
                    int tOrdinalSiteAuditID = tReader.GetOrdinal("SiteAuditID");
                    int tOrdinalAuditID = tReader.GetOrdinal("AuditID");
                    int tOrdinalAuditGroupID = tReader.GetOrdinal("AuditGroupID");
                    int tOrdinalAuditTitle = tReader.GetOrdinal("AuditTitle");
                    int tOrdinalTotalAuditScore = tReader.GetOrdinal("TotalAuditScore");
                    int tOrdinalPassmark = tReader.GetOrdinal("Passmark");
                    int tOrdinalAccountID = tReader.GetOrdinal("AccountID");
                    int tOrdinalAccountName = tReader.GetOrdinal("AccountName");
                    int tOrdinalSiteID = tReader.GetOrdinal("SiteID");
                    int tOrdinalAssignedUserID = tReader.GetOrdinal("AssignedUserID");
                    int tOrdinalSiteName = tReader.GetOrdinal("SiteName");
                    int tOrdinalAuditScore = tReader.GetOrdinal("AuditScore");
                    int tOrdinalAuditPercentage = tReader.GetOrdinal("AuditPercentage");
                    int tOrdinalAuditPassmark = tReader.GetOrdinal("AuditPassmark");
                    int tOrdinalApprovedID = tReader.GetOrdinal("ApprovedID");
                    int tOrdinalAuthor = tReader.GetOrdinal("Author");
                    int tOrdinalAuditComments = tReader.GetOrdinal("AuditComments");
                    int tOrdinalAuditStartDate = tReader.GetOrdinal("AuditStartDate");
                    int tOrdinalAuditEndDate = tReader.GetOrdinal("AuditEndDate");
                    int tOrdinalIsComplete = tReader.GetOrdinal("IsComplete");
                    int tOrdinalDateCompleted = tReader.GetOrdinal("DateComplete");
                    int tOrdinalReportProfileID = tReader.GetOrdinal("ReportProfileID");
                    int tOrdinalAuditGroupName = tReader.GetOrdinal("AuditGroup");
                    int tOrdinalApprovedUserName = tReader.GetOrdinal("ApprovedUserName");
                    int tOrdinalAuditActiveStatus = tReader.GetOrdinal("Active");

                    // Check if reader has rows before reading
                    if (!tReader.HasRows)
                    {
                        return Result<IList<AuditSiteAuditViewModel>>.Failure(
                         "No rows returned.",
                          ErrorCodes.NotFound);
                    }

                    while (await tReader.ReadAsync())
                    {
                        var tSiteAudit = new AuditSiteAuditViewModel
                        {
                            SiteAuditID = tReader.GetInt32(tOrdinalSiteAuditID),
                            AuditID = tReader.GetInt32(tOrdinalAuditID),
                            AuditGroupID = tReader.IsDBNull(tOrdinalAuditGroupID) ? 0 : tReader.GetInt32(tOrdinalAuditGroupID),
                            AuditTitle = tReader.GetString(tOrdinalAuditTitle),
                            TotalAuditScore = tReader.GetInt32(tOrdinalTotalAuditScore),
                            Passmark = tReader.GetDecimal(tOrdinalPassmark),
                            AccountID = tReader.GetInt32(tOrdinalAccountID),
                            AccountName = tReader.GetString(tOrdinalAccountName),
                            SiteID = tReader.GetInt32(tOrdinalSiteID),
                            AssignedUserID = tReader.GetInt32(tOrdinalAssignedUserID),
                            SiteName = tReader.GetString(tOrdinalSiteName),
                            AuditScore = tReader.IsDBNull(tOrdinalAuditScore) ? null : tReader.GetString(tOrdinalAuditScore),
                            AuditPercentage = tReader.GetDecimal(tOrdinalAuditPercentage),
                            AuditPassmark = tReader.GetDecimal(tOrdinalAuditPassmark),
                            ApprovedID = tReader.IsDBNull(tOrdinalApprovedID) ? null : tReader.GetInt32(tOrdinalApprovedID),
                            AuditAuthor = tReader.GetString(tOrdinalAuthor),
                            AuditComments = tReader.IsDBNull(tOrdinalAuditComments) ? null : tReader.GetString(tOrdinalAuditComments),
                            AuditStartDate = tReader.GetDateTime(tOrdinalAuditStartDate),
                            AuditEndDate = tReader.IsDBNull(tOrdinalAuditEndDate) ? null : tReader.GetDateTime(tOrdinalAuditEndDate),
                            IsComplete = tReader.GetBoolean(tOrdinalIsComplete),
                            DateCompleted = tReader.IsDBNull(tOrdinalDateCompleted) ? null : tReader.GetDateTime(tOrdinalDateCompleted),
                            ReportProfileID = tReader.IsDBNull(tOrdinalReportProfileID) ? null : tReader.GetInt32(tOrdinalReportProfileID),
                            AuditGroupName = tReader.IsDBNull(tOrdinalAuditGroupName) ? null : tReader.GetString(tOrdinalAuditGroupName),
                            ApprovedUserName = tReader.IsDBNull(tOrdinalApprovedUserName) ? null : tReader.GetString(tOrdinalApprovedUserName),
                            Active = tReader.GetBoolean(tOrdinalAuditActiveStatus)
                        };

                        tSiteAudits.Add(tSiteAudit);
                    }
                }

                return Result<IList<AuditSiteAuditViewModel>>.Success(tSiteAudits);
            }
            catch (SqlException ex)
            {
                return Result<IList<AuditSiteAuditViewModel>>.Failure(
                    $"Database error during query execution: {ex.Message}",
                     ErrorCodes.DatabaseError);
            }
            catch (Exception ex)
            {
                return Result<IList<AuditSiteAuditViewModel>>.Failure(
                    $"Query execution failed: {ex.Message}",
                     ErrorCodes.QueryExecutionFailed);
            }
            finally
            {
                tCmd.CommandTimeout = tPreviousTimeout;
            }
        }
    }

    #region Helpers
    /// <summary>
    /// Populates the parameters for the stored procedure based on the entity properties and the parameter definitions
    /// </summary>
    /// <param name="maxRecords">Maximum records to return.</param>
    /// <param name="effectiveDateFrom">Effective lower bound for audit start date filtering.</param>
    /// <param name="filter">Filter criteria used to populate query parameters.</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(int maxRecords, DateTime? effectiveDateFrom, SiteAuditFilterCriteria filter, SqlParameter[] tParameters)
    {

        foreach (var tParameter in tParameters)
        {
            switch (tParameter.ParameterName)
            {
                case "@MaxRecords":
                    tParameter.Value = maxRecords;
                    break;

                case "@IsComplete":
                    tParameter.Value = (object?)filter.IsComplete ?? DBNull.Value;
                    break;

                case "@AuditStartDate":
                    tParameter.Value = effectiveDateFrom;
                    break;

                case "@AuditEndDate":
                    tParameter.Value = (object?)filter.AuditEndDate ?? DBNull.Value;
                    break;

                case "@AccountID":
                    tParameter.Value = (object?)filter.AccountID ?? DBNull.Value;
                    break;

                case "@SiteID":
                    tParameter.Value = (object?)filter.SiteID ?? DBNull.Value;
                    break;

                case "@AuditID":
                    tParameter.Value = (object?)filter.AuditID ?? DBNull.Value;
                    break;

                case "@AssignedUserID":
                    tParameter.Value = (object?)filter.AssignedUserID ?? DBNull.Value;
                    break;

                case "@AuditStatus":
                    tParameter.Value = (object?)filter.AuditActiveStatus ?? DBNull.Value;
                    break;

                case "@AuditGroupID":
                    tParameter.Value = (object?)filter.AuditGroupID ?? DBNull.Value;
                    break;

                default:
                    break;
            }
        }

        return tParameters;
    }

    /// <summary>
    /// Generates insert Sql Parameters for a new SiteAudit
    /// </summary>
    /// <param name="siteAudit">SiteAudit</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(SiteAudit siteAudit)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@AccountID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Input, Value = siteAudit.AccountID },
            new SqlParameter("@SiteID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Input, Value = siteAudit.SiteID },
            new SqlParameter("@AuditID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Input, Value = siteAudit.AuditID },
            new SqlParameter("@AssignedUserID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Input, Value = siteAudit.AssignedUserID },
            new SqlParameter("@DatesDue", System.Data.SqlDbType.DateTime) { Direction = System.Data.ParameterDirection.Input, Value = siteAudit.DateDue },
            new SqlParameter("@SpecialInstructions", System.Data.SqlDbType.VarChar, -1) { Direction = System.Data.ParameterDirection.Input, Value = (object?)siteAudit.SpecialInstructions ?? DBNull.Value },
            new SqlParameter("@LaboratoryID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Input, Value = (object?)siteAudit.LaboratoryID ?? DBNull.Value },
            new SqlParameter("@ActionsNotRequired", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = siteAudit.ActionsNotRequired },
            new SqlParameter("@CommentsNotRequired", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = siteAudit.CommentsNotRequired },
            new SqlParameter("@IsScheduled", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = (object?)siteAudit.IsScheduled ?? DBNull.Value },
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime) { Direction = System.Data.ParameterDirection.Input, Value = siteAudit.LastUpdated },
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar) { Direction = System.Data.ParameterDirection.Input,  Value = siteAudit.UpdatedBy },
            new SqlParameter("@Active", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = siteAudit.Active },
            new SqlParameter("@SiteAuditID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output},
        };

        return tParameters;
    }

    /// <summary>
    /// Check if specific entity exists
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private bool Exists(int id)
    {
        return mDbContext.SiteAudit.Any(e => e.SiteAuditID == id);
    }
    #endregion

    #endregion
}
