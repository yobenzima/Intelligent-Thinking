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

namespace AuditNow.Services.DelayReasons;

public class DelayReasonService : IEntityService<DelayReason>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public DelayReasonService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(DelayReason entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.DelayReason.Find(entity.DelayReasonID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Delay Reason with ID {entity.DelayReasonID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.DelayReasonID != entity.DelayReasonID)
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

    public async Task<Result<int>> DeleteAsync(DelayReason entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.DelayReason.FindAsync(entity.DelayReasonID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Delay Reason with ID {entity.DelayReasonID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.DelayReasonID != entity.DelayReasonID)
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

    public DelayReason? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tDelayReason = mDbContext.DelayReason.Find(id);

        if(tDelayReason is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tDelayReason;
    }

    public async Task<DelayReason?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tDelayReason = await mDbContext.DelayReason.FindAsync(id);

        if(tDelayReason is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tDelayReason;
    }

    public IList<DelayReason> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<DelayReason> tDelayReasons = new();
        foreach(var tId in ids)
        {
            var tDelayReason = mDbContext.DelayReason.Find(tId);
            if(tDelayReason is not null)
                tDelayReasons.Add(tDelayReason);
        }
        return tDelayReasons;
    }

    public async Task<IList<DelayReason>> GetAllAsync()
    {
        var tQuery = mDbContext.DelayReason
                     .OrderBy(dr => dr.DelayReasonID)
                     .ThenBy(dr => dr.DelayReasonName);

        var tDelayReasons = await tQuery.ToListAsync();

        return tDelayReasons;
    }

    public IList<DelayReason> GetAll()
    {
        var tQuery = mDbContext.DelayReason
                     .OrderBy(dr => dr.DelayReasonID)
                     .ThenBy(dr => dr.DelayReasonName);

        var tDelayReasons = tQuery.ToList();

        return tDelayReasons;
    }

    public IPagedList<DelayReason> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.DelayReason
                     .OrderBy(dr => dr.DelayReasonID)
                     .ThenBy(dr => dr.DelayReasonName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM DelayReason ORDER BY DelayReasonID, DelayReasonName
         */
        //var tDelayReasons = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM DelayReason WHERE Active = 1 ORDER BY DelayReasonID, DelayReasonName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<DelayReason>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<DelayReason>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<DelayReason>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<DelayReason> tQuery = mDbContext.DelayReason
                     .OrderBy(dr => dr.DelayReasonID)
                     .ThenBy(dr => dr.DelayReasonName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM DelayReason ORDER BY DelayReasonID, DelayReasonName
         */
        //var tDelayReasons = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM DelayReason WHERE Active = 1 ORDER BY DelayReasonID, DelayReasonName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<DelayReason>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<DelayReason>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(DelayReason entity)
    {
        // Check for duplicate Delay Reason Name
        if(entity.DelayReasonName is not null && Exists(entity.DelayReasonName))
            return Task.FromResult(Result<int>.Failure(
                $"Delay Reason with name '{entity.DelayReasonName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_InsertDelayReason {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@DelayReasonID");
            // Output parameters are not directly returned by ExecuteSqlRaw, so we need to read the value from the parameter after execution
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

    public async Task<Result<int>> InsertAsync(DelayReason entity)
    {
        // Check for duplicate Delay Reason Name
        if(entity.DelayReasonName is not null && Exists(entity.DelayReasonName))
            return Result<int>.Failure(
                $"Delay Reason with name '{entity.DelayReasonName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_InsertDelayReason {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@DelayReasonID");
            // Output parameters are not directly returned by ExecuteSqlRawAsync, so we need to read the value from the parameter after execution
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

    public Task<Result<int>> Update(int id, DelayReason entity)
    {
        // Fetch existing entity
        var tDelayReason = GetById(id);

        if(tDelayReason is null)
            return Task.FromResult(Result<int>.Failure(
                "Delay Reason not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tDelayReason.DelayReasonID != entity.DelayReasonID)
            return Task.FromResult(Result<int>.Failure(
                "Delay Reason ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tDelayReason.DelayReasonName = entity.DelayReasonName;
        tDelayReason.Description = entity.Description;
        tDelayReason.IsOther = entity.IsOther;
        tDelayReason.Active = entity.Active;
        tDelayReason.LastUpdated = entity.LastUpdated;
        tDelayReason.UpdatedBy = entity.UpdatedBy;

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
                    "Delay Reason not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, DelayReason entity)
    {
        // Fetch existing tracked entity
        var tDelayReason = await GetByIdAsync(id);

        if(tDelayReason is null)
            return Result<int>.Failure(
                "Delay Reason not found.",
                 ErrorCodes.NotFound);

        if(tDelayReason.DelayReasonID != entity.DelayReasonID)
            return Result<int>.Failure(
                "Delay Reason ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tDelayReason.DelayReasonName = entity.DelayReasonName;
        tDelayReason.Description = entity.Description;
        tDelayReason.IsOther = entity.IsOther;
        tDelayReason.Active = entity.Active;
        tDelayReason.LastUpdated = entity.LastUpdated;
        tDelayReason.UpdatedBy = entity.UpdatedBy;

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
                    "Delay Reason not found.",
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
    /// Generates insert Sql Parameters for a new Delay Reason
    /// </summary>
    /// <param name="delayReason">Delay Reason</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(DelayReason delayReason)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@DelayReason", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = delayReason.DelayReasonName},
            new SqlParameter("@Description", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = delayReason.Description ?? (object)DBNull.Value},
            new SqlParameter("@IsOther", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = delayReason.IsOther ?? (object)DBNull.Value},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = delayReason.UpdatedBy},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = delayReason.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = delayReason.Active},
            new SqlParameter("@DelayReasonID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.DelayReason.Any(e => e.DelayReasonID == id);
    }

    private bool Exists(string delayReasonName)
    {
        return mDbContext.DelayReason.Any(e => EF.Functions.Like(e.DelayReasonName, $"%{delayReasonName}%"));
    }
    #endregion

    #endregion
}
