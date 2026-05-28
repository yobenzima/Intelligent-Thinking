using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Sites;

public class SiteService : IEntityService<Site>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public SiteService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Site entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Site.Find(entity.SiteID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Site with ID {entity.SiteID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.SiteID != entity.SiteID)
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

    public async Task<Result<int>> DeleteAsync(Site entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Site.FindAsync(entity.SiteID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Site with ID {entity.SiteID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.SiteID != entity.SiteID)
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

    public Site? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tSite = mDbContext.Site.Find(id);

        if(tSite is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tSite;
    }

    public async Task<Site?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tSite = await mDbContext.Site.FindAsync(id);

        if(tSite is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tSite;
    }

    public IList<Site> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<Site> tSites = new();
        foreach(var tId in ids)
        {
            var tSite = mDbContext.Site.Find(tId);
            if(tSite is not null)
                tSites.Add(tSite);
        }
        return tSites;
    }

    public async Task<IList<Site>> GetAllAsync()
    {
        var tQuery = mDbContext.Site
                     .OrderBy(s => s.SiteID)
                     .ThenBy(s => s.SiteName);

        var tSites = await tQuery.ToListAsync();

        return tSites;
    }

    public IList<Site> GetAll()
    {
        var tQuery = mDbContext.Site
                     .OrderBy(s => s.SiteID)
                     .ThenBy(s => s.SiteName);

        var tSites = tQuery.ToList();

        return tSites;
    }

    public IPagedList<Site> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.Site
                     .OrderBy(s => s.SiteID)
                     .ThenBy(s => s.SiteName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Site ORDER BY SiteID, SiteName
         */
        //var tSites = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Site WHERE Active = 1 ORDER BY SiteID, SiteName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Site>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Site>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Site>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Site> tQuery = mDbContext.Site
                     .OrderBy(s => s.SiteID)
                     .ThenBy(s => s.SiteName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Site ORDER BY SiteID, SiteName
         */
        //var tSites = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Site WHERE Active = 1 ORDER BY SiteID, SiteName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Site>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Site>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Site entity)
    {
        // Check for duplicate Site Name
        if(entity.SiteName is not null && Exists(entity.SiteName))
            return Task.FromResult(Result<int>.Failure(
                $"Site with name '{entity.SiteName}' already exists.",
                ErrorCodes.DuplicateName));

        var tParameters = GenerateInsertParameter(entity);
        // Select the names of all input parameters
        var tInputParams = tParameters
            .Where(p => p.Direction == ParameterDirection.Input)
            .Select(p => p.ParameterName)
            .ToList();

        // Get the name of the output parameter
        var tOutputParam = tParameters
            .Where(p => p.Direction == ParameterDirection.Output)
            .Select(p => p.ParameterName + " OUT")
            .FirstOrDefault();

        // Join the input parameters and append the output parameter
        var tFinalParams = String.Join(", ", tInputParams);
        if(!string.IsNullOrEmpty(tOutputParam))
            tFinalParams += ", " + tOutputParam;
        string tInsertSQL = $"EXEC sp_InsertSite {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@SiteID");
            // Check if the output parameter exists and has a value
            if(tEntityIdParam != null && tEntityIdParam.Value != DBNull.Value)
                tEntityId = (int)tEntityIdParam.Value;

            // Check if insert was successful
            if(tEntityId <= 0)
                return Task.FromResult(Result<int>.Failure(
                    "Insert failed. No ID returned from database.",
                     ErrorCodes.InsertFailed));

            //if(tEntityId > 0)
            //    mEventPublisher?.EntityInserted(entity);

            return Task.FromResult(Result<int>.Success(tEntityId));
        }
        catch(SqlException ex)
        {
            return Task.FromResult(Result<int>.Failure(
                $"Database error during insert: {ex.Message}",
                 ErrorCodes.DatabaseError));
        }
        catch(DbUpdateException ex)
        {
            return Task.FromResult(Result<int>.Failure(
                $"Database update error: {ex.Message}",
                 ErrorCodes.DBUpdateError));
        }
        catch(Exception ex)
        {
            return Task.FromResult(Result<int>.Failure(
                $"Insert failed: {ex.Message}",
                 ErrorCodes.InsertFailed));
        }
    }

    public async Task<Result<int>> InsertAsync(Site entity)
    {
        // Check for duplicate Site Name
        if(entity.SiteName is not null && Exists(entity.SiteName))
            return Result<int>.Failure(
                $"Site with name '{entity.SiteName}' already exists.",
                ErrorCodes.DuplicateName);

        var tParameters = GenerateInsertParameter(entity);
        // Select the names of all input parameters
        var tInputParams = tParameters
            .Where(p => p.Direction == ParameterDirection.Input)
            .Select(p => p.ParameterName)
            .ToList();

        // Get the name of the output parameter
        var tOutputParam = tParameters
            .Where(p => p.Direction == ParameterDirection.Output)
            .Select(p => p.ParameterName + " OUT")
            .FirstOrDefault();

        // Join the input parameters and append the output parameter
        var tFinalParams = String.Join(", ", tInputParams);
        if(!string.IsNullOrEmpty(tOutputParam))
            tFinalParams += ", " + tOutputParam;
        string tInsertSQL = $"EXEC sp_InsertSite {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@SiteID");
            // Check if the output parameter exists and has a value
            if(tEntityIdParam != null && tEntityIdParam.Value != DBNull.Value)
                tEntityId = (int)tEntityIdParam.Value;

            // Check if insert was successful
            if(tEntityId <= 0)
                return Result<int>.Failure(
                    "Insert failed. No ID returned from database.",
                     ErrorCodes.InsertFailed);

            //if(tEntityId > 0)
            //    mEventPublisher?.EntityInserted(entity);

            return Result<int>.Success(tEntityId);
        }
        catch(SqlException ex)
        {
            return Result<int>.Failure(
                $"Database error during insert: {ex.Message}",
                 ErrorCodes.DatabaseError);
        }
        catch(DbUpdateException ex)
        {
            return Result<int>.Failure(
                $"Database update error: {ex.Message}",
                 ErrorCodes.DBUpdateError);
        }
        catch(Exception ex)
        {
            return Result<int>.Failure(
                $"Insert failed: {ex.Message}",
                 ErrorCodes.InsertFailed);
        }
    }

    public Task<Result<int>> Update(int id, Site entity)
    {
        // Fetch existing entity
        var tSite = GetById(id);

        if(tSite is null)
            return Task.FromResult(Result<int>.Failure(
                "Site not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tSite.SiteID != entity.SiteID)
            return Task.FromResult(Result<int>.Failure(
                "Site ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tSite.SiteName = entity.SiteName;
        tSite.SiteNumber = entity.SiteNumber;
        tSite.BusinessTypeID = entity.BusinessTypeID;
        tSite.ParentSiteID = entity.ParentSiteID;
        tSite.Logo = entity.Logo;
        tSite.Telephone = entity.Telephone;
        tSite.Fax = entity.Fax;
        tSite.Email = entity.Email;
        tSite.Website = entity.Website;
        tSite.Address1 = entity.Address1;
        tSite.Address2 = entity.Address2;
        tSite.Address3 = entity.Address3;
        tSite.Address4 = entity.Address4;
        tSite.PostCode = entity.PostCode;
        tSite.GeoLocationID = entity.GeoLocationID;
        tSite.OpenMF = entity.OpenMF;
        tSite.CloseMF = entity.CloseMF;
        tSite.OpenSat = entity.OpenSat;
        tSite.CloseSat = entity.CloseSat;
        tSite.OpenSun = entity.OpenSun;
        tSite.CloseSun = entity.CloseSun;
        tSite.SiteFTPID = entity.SiteFTPID;
        tSite.MenuTemplateID = entity.MenuTemplateID;
        tSite.Active = entity.Active;
        tSite.LastUpdated = entity.LastUpdated;
        tSite.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "Site not found.",
                     ErrorCodes.NotFound));
            else
                return Task.FromResult(Result<int>.Failure(
                    $"Concurrency error: {ex.Message}",
                    ErrorCodes.ConcurrencyError));
        }
        catch(Exception ex)
        {
            return Task.FromResult(Result<int>.Failure(
                $"Update failed: {ex.Message}",
                ErrorCodes.UpdateFailed));
        }
    }

    public async Task<Result<int>> UpdateAsync(int id, Site entity)
    {
        // Fetch existing tracked entity
        var tSite = await GetByIdAsync(id);

        if(tSite is null)
            return Result<int>.Failure(
                "Site not found.",
                 ErrorCodes.NotFound);

        if(tSite.SiteID != entity.SiteID)
            return Result<int>.Failure(
                "Site ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tSite.SiteName = entity.SiteName;
        tSite.SiteNumber = entity.SiteNumber;
        tSite.BusinessTypeID = entity.BusinessTypeID;
        tSite.ParentSiteID = entity.ParentSiteID;
        tSite.Logo = entity.Logo;
        tSite.Telephone = entity.Telephone;
        tSite.Fax = entity.Fax;
        tSite.Email = entity.Email;
        tSite.Website = entity.Website;
        tSite.Address1 = entity.Address1;
        tSite.Address2 = entity.Address2;
        tSite.Address3 = entity.Address3;
        tSite.Address4 = entity.Address4;
        tSite.PostCode = entity.PostCode;
        tSite.GeoLocationID = entity.GeoLocationID;
        tSite.OpenMF = entity.OpenMF;
        tSite.CloseMF = entity.CloseMF;
        tSite.OpenSat = entity.OpenSat;
        tSite.CloseSat = entity.CloseSat;
        tSite.OpenSun = entity.OpenSun;
        tSite.CloseSun = entity.CloseSun;
        tSite.SiteFTPID = entity.SiteFTPID;
        tSite.MenuTemplateID = entity.MenuTemplateID;
        tSite.Active = entity.Active;
        tSite.LastUpdated = entity.LastUpdated;
        tSite.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue);
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "Site not found.",
                     ErrorCodes.NotFound);
            else
                return Result<int>.Failure(
                    $"Concurrency error: {ex.Message}",
                    ErrorCodes.ConcurrencyError);
        }
        catch(Exception ex)
        {
            return Result<int>.Failure(
                $"Update failed: {ex.Message}",
                ErrorCodes.UpdateFailed);
        }
    }

    #region Helpers
    /// <summary>
    /// Generates insert Sql Parameters for a new Site
    /// </summary>
    /// <param name="site">Site</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Site site)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@SiteName", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.SiteName},
            new SqlParameter("@SiteNumber", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.SiteNumber},
            new SqlParameter("@BusinessTypeID", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = site.BusinessTypeID},
            new SqlParameter("@ParentSiteID", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = site.ParentSiteID},
            new SqlParameter("@Logo", SqlDbType.VarBinary){ Direction = ParameterDirection.Input, Value = site.Logo},
            new SqlParameter("@Telephone", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.Telephone},
            new SqlParameter("@Fax", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.Fax},
            new SqlParameter("@Email", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.Email},
            new SqlParameter("@Website", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.Website},
            new SqlParameter("@Address1", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.Address1},
            new SqlParameter("@Address2", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.Address2},
            new SqlParameter("@Address3", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.Address3},
            new SqlParameter("@Address4", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.Address4},
            new SqlParameter("@PostCode", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.PostCode},
            new SqlParameter("@GeoLocationID", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = site.GeoLocationID},
            new SqlParameter("@OpenMF", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.OpenMF},
            new SqlParameter("@CloseMF", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.CloseMF},
            new SqlParameter("@OpenSat", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.OpenSat},
            new SqlParameter("@CloseSat", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.CloseSat},
            new SqlParameter("@OpenSun", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.OpenSun},
            new SqlParameter("@CloseSun", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.CloseSun},
            new SqlParameter("@SiteFTPID", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = site.SiteFTPID},
            new SqlParameter("@MenuTemplateID", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = site.MenuTemplateID},
            new SqlParameter("@UpdatedBy", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = site.UpdatedBy},
            new SqlParameter("@LastUpdated", SqlDbType.DateTime){ Direction = ParameterDirection.Input, Value = site.LastUpdated},
            new SqlParameter("@IsActive", SqlDbType.Bit){ Direction = ParameterDirection.Input, Value = site.Active},
            new SqlParameter("@SiteID", SqlDbType.Int){ Direction = ParameterDirection.Output }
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
        return mDbContext.Site.Any(e => e.SiteID == id);
    }

    private bool Exists(string siteName)
    {
        return mDbContext.Site.Any(e => EF.Functions.Like(e.SiteName, $"%{siteName}%"));
    }
    #endregion
    #endregion
}