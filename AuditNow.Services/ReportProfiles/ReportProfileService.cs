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
using System.Text;

namespace AuditNow.Services.ReportProfiles;

public class ReportProfileService : IEntityService<ReportProfile>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private static readonly Dictionary<string, SqlParameter[]> mParameterCache = new();
    #endregion

    #region Ctor
    public ReportProfileService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(ReportProfile entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.ReportProfile.Find(entity.ReportProfileID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"ReportProfile with ID {entity.ReportProfileID} does not exist.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.ReportProfileID != entity.ReportProfileID)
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

    public async Task<Result<int>> DeleteAsync(ReportProfile entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.ReportProfile.FindAsync(entity.ReportProfileID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"ReportProfile with ID {entity.ReportProfileID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.ReportProfileID != entity.ReportProfileID)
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
        return Result<int>.Success(tRowsAffected, $"ReportProfile with name {entity.ReportProfileName} has been deactivated.");
    }

    public ReportProfile? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tReportProfile = mDbContext.ReportProfile.Find(id);

        if(tReportProfile is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tReportProfile;
    }

    public async Task<ReportProfile?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tReportProfile = await mDbContext.ReportProfile.FindAsync(id);

        if(tReportProfile is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tReportProfile;
    }

    public IList<ReportProfile> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<ReportProfile> tReportProfiles = new();
        foreach(var tId in ids)
        {
            var tReportProfile = mDbContext.ReportProfile.Find(tId);
            if(tReportProfile is not null)
                tReportProfiles.Add(tReportProfile);
        }
        return tReportProfiles;
    }

    public async Task<IList<ReportProfile>> GetAllAsync()
    {
        var tQuery = mDbContext.ReportProfile
                     .OrderBy(h => h.ReportProfileID)
                     .ThenBy(h => h.ReportProfileName);

        var tReportProfiles = await tQuery.ToListAsync();

        return tReportProfiles;
    }

    public IList<ReportProfile> GetAll()
    {
        var tQuery = mDbContext.ReportProfile
                     .OrderBy(h => h.ReportProfileID)
                     .ThenBy(h => h.ReportProfileName);

        var tReportProfiles = tQuery.ToList();

        return tReportProfiles;
    }

    public IPagedList<ReportProfile> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.ReportProfile
                     .OrderBy(h => h.ReportProfileID)
                     .ThenBy(h => h.ReportProfileName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM ReportProfile ORDER BY ReportProfileID, ReportProfileName
         */
        //var tReportProfiles = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM ReportProfile WHERE Active = 1 ORDER BY ReportProfileID, ReportProfileName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<ReportProfile>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<ReportProfile>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<ReportProfile>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<ReportProfile> tQuery = mDbContext.ReportProfile
                     .OrderBy(h => h.ReportProfileID)
                     .ThenBy(h => h.ReportProfileName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM ReportProfile ORDER BY ReportProfileID, ReportProfileName
         */
        //var tReportProfiles = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM ReportProfile WHERE Active = 1 ORDER BY ReportProfileID, ReportProfileName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<ReportProfile>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<ReportProfile>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(ReportProfile entity)
    {
        // Check for duplicate ReportProfile Name
        if(entity.ReportProfileName is not null && Exists(entity.ReportProfileName))
            return Task.FromResult(Result<int>.Failure(
                $"ReportProfile with name '{entity.ReportProfileName}' already exists.",
                ErrorCodes.DuplicateName));

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_InsertReportProfile";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @ReportProfileID OUTPUT, @ReportProfile, @SQLUser, @SQLPassword, @UpdatedBy, @Active";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@ReportProfileID");
            // If the output parameter is not found or has a null value, tEntityId will remain
            if(tEntityIdParam != null && tEntityIdParam.Value != DBNull.Value)
                tEntityId = (int)tEntityIdParam.Value;

            // Check if insert was successful
            if(tEntityId <= 0)
                return Task.FromResult(Result<int>.Failure(
                    "Insert failed. No ID returned from database.",
                     ErrorCodes.InsertFailed));

            //if(tEntityId > 0)
            //    mEventPublisher?.EntityInserted(entity);

            return Task.FromResult(Result<int>.Success(tEntityId, $"ReportProfile with name '{entity.ReportProfileName}' successfully created."));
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

    public async Task<Result<int>> InsertAsync(ReportProfile entity)
    {
        // Check for duplicate ReportProfile Name
        if(entity.ReportProfileName is not null && Exists(entity.ReportProfileName))
            return Result<int>.Failure(
                $"ReportProfile with name '{entity.ReportProfileName}' already exists.",
                ErrorCodes.DuplicateName);

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_InsertReportProfile";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName); // GenerateInsertParameter(entity);      
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @ReportProfileID OUTPUT, @ReportProfile, @SQLUser, @SQLPassword, @UpdatedBy, @Active";
        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tInsertParameters.FirstOrDefault(p => p.ParameterName == "@ReportProfileID");
            // If the output parameter is not found or has a null value, tEntityId will remain
            if(tEntityIdParam != null && tEntityIdParam.Value != DBNull.Value)
                tEntityId = (int)tEntityIdParam.Value;

            // Check if insert was successful
            if(tEntityId <= 0)
                return Result<int>.Failure(
                    "Insert failed. No ID returned from database.",
                     ErrorCodes.InsertFailed);

            //if(tEntityId > 0)
            //    mEventPublisher?.EntityInserted(entity);

            return Result<int>.Success(tEntityId, $"ReportProfile with name '{entity.ReportProfileName}' successfully created.");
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

    public Task<Result<int>> Update(int id, ReportProfile entity)
    {
        // Fetch existing entity
        var tReportProfile = GetById(id);

        if(tReportProfile is null)
            return Task.FromResult(Result<int>.Failure(
                "ReportProfile not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tReportProfile.ReportProfileID != entity.ReportProfileID)
            return Task.FromResult(Result<int>.Failure(
                "ReportProfile ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tReportProfile.ReportProfileName = entity.ReportProfileName;
        tReportProfile.Description = entity.Description;
        tReportProfile.Active = entity.Active;
        tReportProfile.LastUpdated = entity.LastUpdated;
        tReportProfile.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue, $"ReportProfile updated {tReportProfile.ReportProfileName} successfully."));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "ReportProfile not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, ReportProfile entity)
    {
        // Fetch existing tracked entity
        var tReportProfile = await GetByIdAsync(id);

        if(tReportProfile is null)
            return Result<int>.Failure(
                "ReportProfile not found.",
                 ErrorCodes.NotFound);

        if(tReportProfile.ReportProfileID != entity.ReportProfileID)
            return Result<int>.Failure(
                "ReportProfile ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tReportProfile.ReportProfileName = entity.ReportProfileName;
        tReportProfile.Description = entity.Description;
        tReportProfile.Active = entity.Active;
        tReportProfile.LastUpdated = entity.LastUpdated;
        tReportProfile.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"ReportProfile updated {tReportProfile.ReportProfileName} successfully.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "ReportProfile not found.",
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
    /// Populates the parameters for the stored procedure based on the entity properties and the parameter definitions
    /// </summary>
    /// <param name="entity">The handheld entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(ReportProfile entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@ReportProfileID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@ReportProfile":
                    tParameter.Value = entity.ReportProfileName;
                    break;

                case "@Description":
                    tParameter.Value = (object?)entity.Description ?? DBNull.Value;
                    break;

                case "@LastUpdated":
                    tParameter.Value = (object?)entity.LastUpdated ?? DBNull.Value;
                    break;

                case "@UpdatedBy":
                    tParameter.Value = entity.UpdatedBy;
                    break;

                case "@Active":
                    tParameter.Value = entity.Active;
                    break;
                default:
                    break;
            }
        }

        return tParameters;
    }

    /// <summary>
    /// Generates insert Sql Parameters for a new ReportProfile
    /// </summary>
    /// <param name="handheld">ReportProfile</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(ReportProfile handheld)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@ReportProfileID", SqlDbType.Int){ Direction = ParameterDirection.Output },
            new SqlParameter("@ReportProfile", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = handheld.ReportProfileName},
            new SqlParameter("@Description", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = (object?)handheld.Description ?? DBNull.Value},
            new SqlParameter("@LastUpdated", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = (object?)handheld.LastUpdated     ?? DBNull.Value},
            new SqlParameter("@UpdatedBy", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = handheld.UpdatedBy},
            new SqlParameter("@IsActive", SqlDbType.Bit){ Direction = ParameterDirection.Input, Value = handheld.Active},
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
        return mDbContext.ReportProfile.Any(e => e.ReportProfileID == id);
    }

    private bool Exists(string reportProfileName)
    {
        return mDbContext.ReportProfile.Any(e => EF.Functions.Like(e.ReportProfileName, $"%{reportProfileName}%"));
    }
    #endregion

    #endregion
}