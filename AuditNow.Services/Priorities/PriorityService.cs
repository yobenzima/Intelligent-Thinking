using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Data;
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

namespace AuditNow.Services.Priorities;

public class PriorityService : IEntityService<Priority>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public PriorityService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Priority entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Priority.Find(entity.PriorityID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Priority with ID {entity.PriorityID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.PriorityID != entity.PriorityID)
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

    public async Task<Result<int>> DeleteAsync(Priority entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Priority.FindAsync(entity.PriorityID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Priority with ID {entity.PriorityID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.PriorityID != entity.PriorityID)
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

    public Priority? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tPriority = mDbContext.Priority.Find(id);

        if(tPriority is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tPriority;
    }

    public async Task<Priority?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tPriority = await mDbContext.Priority.FindAsync(id);

        if(tPriority is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tPriority;
    }

    public IList<Priority> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<Priority> tPriorities = new();
        foreach(var tId in ids)
        {
            var tPriority = mDbContext.Priority.Find(tId);
            if(tPriority is not null)
                tPriorities.Add(tPriority);
        }
        return tPriorities;
    }

    public async Task<IList<Priority>> GetAllAsync()
    {
        var tQuery = mDbContext.Priority
                     .OrderBy(pry => pry.PriorityID)
                     .ThenBy(pry => pry.PriorityName);

        var tPriorities = await tQuery.ToListAsync();

        return tPriorities;
    }

    public IList<Priority> GetAll()
    {
        var tQuery = mDbContext.Priority
                     .OrderBy(pry => pry.PriorityID)
                     .ThenBy(pry => pry.PriorityName);

        var tPriorities = tQuery.ToList();

        return tPriorities;
    }

    public IPagedList<Priority> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.Priority
                     .OrderBy(pry => pry.PriorityID)
                     .ThenBy(pry => pry.PriorityName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Priority ORDER BY PriorityID, PriorityName
         */
        //var tPriorities = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Priority WHERE Active = 1 ORDER BY PriorityID, PriorityName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Priority>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Priority>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Priority>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Priority> tQuery = mDbContext.Priority
                     .OrderBy(pry => pry.PriorityID)
                     .ThenBy(pry => pry.PriorityName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Priority ORDER BY PriorityID, PriorityName
         */
        //var tPriorities = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Priority WHERE Active = 1 ORDER BY PriorityID, PriorityName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Priority>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Priority>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Priority entity)
    {
        // Check for duplicate Priority Name
        if(entity.PriorityName is not null && Exists(entity.PriorityName))
            return Task.FromResult(Result<int>.Failure(
                $"Priority with name '{entity.PriorityName}' already exists.",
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
        string tInsertSQL = $"EXEC sp_InsertPriority {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@PriorityID");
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

    public async Task<Result<int>> InsertAsync(Priority entity)
    {
        // Check for duplicate Priority Name
        if(entity.PriorityName is not null && Exists(entity.PriorityName))
            return Result<int>.Failure(
                $"Priority with name '{entity.PriorityName}' already exists.",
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
        string tInsertSQL = $"EXEC sp_InsertPriority {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@PriorityID");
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

    public Task<Result<int>> Update(int id, Priority entity)
    {
        // Fetch existing entity
        var tPriority = GetById(id);

        if(tPriority is null)
            return Task.FromResult(Result<int>.Failure(
                "Priority not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tPriority.PriorityID != entity.PriorityID)
            return Task.FromResult(Result<int>.Failure(
                "Priority ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tPriority.PriorityName = entity.PriorityName;
        tPriority.Description = entity.Description;
        tPriority.TimeToEscalate = entity.TimeToEscalate;
        tPriority.RiskPriorityTypeID = entity.RiskPriorityTypeID;
        tPriority.OrderBy = entity.OrderBy;
        tPriority.Active = entity.Active;
        tPriority.UpdatedBy = entity.UpdatedBy;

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
                    "Priority not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Priority entity)
    {
        // Fetch existing tracked entity
        var tPriority = await GetByIdAsync(id);

        if(tPriority is null)
            return Result<int>.Failure(
                "Priority not found.",
                 ErrorCodes.NotFound);

        if(tPriority.PriorityID != entity.PriorityID)
            return Result<int>.Failure(
                "Priority ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tPriority.PriorityName = entity.PriorityName;
        tPriority.Description = entity.Description;
        tPriority.TimeToEscalate = entity.TimeToEscalate;
        tPriority.RiskPriorityTypeID = entity.RiskPriorityTypeID;
        tPriority.OrderBy = entity.OrderBy;
        tPriority.Active = entity.Active;
        tPriority.UpdatedBy = entity.UpdatedBy;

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
                    "Priority not found.",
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
    /// Generates insert Sql Parameters for a new Priority
    /// </summary>
    /// <param name="priority">Priority</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Priority priority)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@Priority", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = priority.PriorityName},
            new SqlParameter("@Description", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = priority.Description},
            new SqlParameter("@TimeToEscalate", SqlDbType.BigInt){ Direction = ParameterDirection.Input, Value = priority.TimeToEscalate},
            new SqlParameter("@RiskPriorityTypeID", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = priority.RiskPriorityTypeID},
            new SqlParameter("@OrderBy", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = priority.OrderBy},
            new SqlParameter("@UpdatedBy", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = priority.UpdatedBy},
            new SqlParameter("@IsActive", SqlDbType.Bit){ Direction = ParameterDirection.Input, Value = priority.Active},
            new SqlParameter("@PriorityID", SqlDbType.Int){ Direction = ParameterDirection.Output }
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
        return mDbContext.Priority.Any(e => e.PriorityID == id);
    }

    private bool Exists(string priorityName)
    {
        return mDbContext.Priority.Any(e => EF.Functions.Like(e.PriorityName, $"%{priorityName}%"));
    }
    #endregion

    #endregion
}
