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

namespace AuditNow.Services.Handhelds;

public class HandheldProfileService : IEntityService<HandheldProfile>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public HandheldProfileService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(HandheldProfile entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.HandheldProfile.Find(entity.HandheldProfileID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Handheld Profile with ID {entity.HandheldProfileID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.HandheldProfileID != entity.HandheldProfileID)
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

    public async Task<Result<int>> DeleteAsync(HandheldProfile entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.HandheldProfile.FindAsync(entity.HandheldProfileID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Handheld Profile with ID {entity.HandheldProfileID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.HandheldProfileID != entity.HandheldProfileID)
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

    public HandheldProfile? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tHandheldProfile = mDbContext.HandheldProfile.Find(id);

        if(tHandheldProfile is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tHandheldProfile;
    }

    public async Task<HandheldProfile?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tHandheldProfile = await mDbContext.HandheldProfile.FindAsync(id);

        if(tHandheldProfile is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tHandheldProfile;
    }

    public IList<HandheldProfile> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<HandheldProfile> tHandheldProfiles = new();
        foreach(var tId in ids)
        {
            var tHandheldProfile = mDbContext.HandheldProfile.Find(tId);
            if(tHandheldProfile is not null)
                tHandheldProfiles.Add(tHandheldProfile);
        }
        return tHandheldProfiles;
    }

    public async Task<IList<HandheldProfile>> GetAllAsync()
    {
        var tQuery = mDbContext.HandheldProfile
                     .OrderBy(hp => hp.HandheldProfileID)
                     .ThenBy(hp => hp.HandheldProfileName);

        var tHandheldProfiles = await tQuery.ToListAsync();

        return tHandheldProfiles;
    }

    public IList<HandheldProfile> GetAll()
    {
        var tQuery = mDbContext.HandheldProfile
                     .OrderBy(hp => hp.HandheldProfileID)
                     .ThenBy(hp => hp.HandheldProfileName);

        var tHandheldProfiles = tQuery.ToList();

        return tHandheldProfiles;
    }

    public IPagedList<HandheldProfile> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.HandheldProfile
                     .OrderBy(hp => hp.HandheldProfileID)
                     .ThenBy(hp => hp.HandheldProfileName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM HandheldProfile ORDER BY HandheldProfileID, HandheldProfileName
         */
        //var tHandheldProfiles = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM HandheldProfile WHERE Active = 1 ORDER BY HandheldProfileID, HandheldProfileName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<HandheldProfile>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<HandheldProfile>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<HandheldProfile>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<HandheldProfile> tQuery = mDbContext.HandheldProfile
                     .OrderBy(hp => hp.HandheldProfileID)
                     .ThenBy(hp => hp.HandheldProfileName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM HandheldProfile ORDER BY HandheldProfileID, HandheldProfileName
         */
        //var tHandheldProfiles = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM HandheldProfile WHERE Active = 1 ORDER BY HandheldProfileID, HandheldProfileName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<HandheldProfile>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<HandheldProfile>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(HandheldProfile entity)
    {
        // Check for duplicate Handheld Profile Name
        if(entity.HandheldProfileName is not null && Exists(entity.HandheldProfileName))
            return Task.FromResult(Result<int>.Failure(
                $"Handheld Profile with name '{entity.HandheldProfileName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_InsertHandheldProfile {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@HandheldProfileID");
            // Check if output parameter has value and assign to tEntityId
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

    public async Task<Result<int>> InsertAsync(HandheldProfile entity)
    {
        // Check for duplicate Handheld Profile Name
        if(entity.HandheldProfileName is not null && Exists(entity.HandheldProfileName))
            return Result<int>.Failure(
                $"Handheld Profile with name '{entity.HandheldProfileName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_InsertHandheldProfile {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@HandheldProfileID");
            // Check if output parameter has value and assign to tEntityId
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

    public Task<Result<int>> Update(int id, HandheldProfile entity)
    {
        // Fetch existing entity
        var tHandheldProfile = GetById(id);

        if(tHandheldProfile is null)
            return Task.FromResult(Result<int>.Failure(
                "Handheld Profile not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tHandheldProfile.HandheldProfileID != entity.HandheldProfileID)
            return Task.FromResult(Result<int>.Failure(
                "Handheld Profile ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tHandheldProfile.HandheldProfileName = entity.HandheldProfileName;
        tHandheldProfile.Description = entity.Description;
        tHandheldProfile.Active = entity.Active;
        tHandheldProfile.LastUpdated = entity.LastUpdated;
        tHandheldProfile.UpdatedBy = entity.UpdatedBy;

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
                    "Handheld Profile not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, HandheldProfile entity)
    {
        // Fetch existing tracked entity
        var tHandheldProfile = await GetByIdAsync(id);

        if(tHandheldProfile is null)
            return Result<int>.Failure(
                "Handheld Profile not found.",
                 ErrorCodes.NotFound);

        if(tHandheldProfile.HandheldProfileID != entity.HandheldProfileID)
            return Result<int>.Failure(
                "Handheld Profile ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tHandheldProfile.HandheldProfileName = entity.HandheldProfileName;
        tHandheldProfile.Description = entity.Description;
        tHandheldProfile.Active = entity.Active;
        tHandheldProfile.LastUpdated = entity.LastUpdated;
        tHandheldProfile.UpdatedBy = entity.UpdatedBy;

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
                    "Handheld Profile not found.",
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
    /// Generates insert Sql Parameters for a new HandheldProfile
    /// </summary>
    /// <param name="handheldProfile">HandheldProfile</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(HandheldProfile handheldProfile)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@HandheldProfile", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = handheldProfile.HandheldProfileName},
            new SqlParameter("@Description", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = (object?)handheldProfile.Description ?? DBNull.Value},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = handheldProfile.UpdatedBy},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = handheldProfile.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = handheldProfile.Active},
            new SqlParameter("@HandheldProfileID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.HandheldProfile.Any(e => e.HandheldProfileID == id);
    }

    private bool Exists(string handheldProfileName)
    {
        return mDbContext.HandheldProfile.Any(e => EF.Functions.Like(e.HandheldProfileName, $"%{handheldProfileName}%"));
    }
    #endregion
    #endregion
}