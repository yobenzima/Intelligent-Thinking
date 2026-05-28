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

namespace AuditNow.Services.ActionsImpl;

public class ActionsQuestionCategoryService : IEntityService<ActionsQuestionCategory>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public ActionsQuestionCategoryService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(ActionsQuestionCategory entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.ActionsQuestionCategory.Find(entity.ActionQuestionCategoryID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Actions Question Category with ID {entity.ActionQuestionCategoryID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.ActionQuestionCategoryID != entity.ActionQuestionCategoryID)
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

    public async Task<Result<int>> DeleteAsync(ActionsQuestionCategory entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.ActionsQuestionCategory.FindAsync(entity.ActionQuestionCategoryID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Actions Question Category with ID {entity.ActionQuestionCategoryID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.ActionQuestionCategoryID != entity.ActionQuestionCategoryID)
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

    public ActionsQuestionCategory? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tAction = mDbContext.ActionsQuestionCategory.Find(id);

        if(tAction is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tAction;
    }

    public async Task<ActionsQuestionCategory?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tAction = await mDbContext.ActionsQuestionCategory.FindAsync(id);

        if(tAction is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tAction;
    }

    public IList<ActionsQuestionCategory> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<ActionsQuestionCategory> tActions = new();
        foreach(var tId in ids)
        {
            var tAction = mDbContext.ActionsQuestionCategory.Find(tId);
            if(tAction is not null)
                tActions.Add(tAction);
        }
        return tActions;
    }

    public async Task<IList<ActionsQuestionCategory>> GetAllAsync()
    {
        var tQuery = mDbContext.ActionsQuestionCategory
                     .OrderBy(qc => qc.ActionQuestionCategoryID)
                     .ThenBy(qc => qc.ActionsID);

        var tActions = await tQuery.ToListAsync();

        return tActions;
    }

    public IList<ActionsQuestionCategory> GetAll()
    {
        var tQuery = mDbContext.ActionsQuestionCategory
                     .OrderBy(qc => qc.ActionQuestionCategoryID)
                     .ThenBy(qc => qc.ActionsID);

        var tActions = tQuery.ToList();

        return tActions;
    }

    public IPagedList<ActionsQuestionCategory> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.ActionsQuestionCategory
                     .OrderBy(qc => qc.ActionQuestionCategoryID)
                     .ThenBy(qc => qc.ActionsID);
        var tActions = tQuery.AsEnumerable();

        // Filter out inactive actions if not showing hidden
        if(!showInActive)
            tActions = tActions.Where(e => e.Active);

        var tTotal = tActions.Count();
        var tItems = tActions
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedList<ActionsQuestionCategory>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<ActionsQuestionCategory>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<ActionsQuestionCategory> tQuery = mDbContext.ActionsQuestionCategory
                     .OrderBy(qc => qc.ActionQuestionCategoryID)
                     .ThenBy(qc => qc.ActionsID);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM ActionsQuestionCategory ORDER BY ActionQuestionCategoryID, ActionsQuestionCategory
         */
        //var tCoverLetters = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM ActionsQuestionCategory WHERE Active = 1 ORDER BY ActionQuestionCategoryID, ActionsQuestionCategory
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<ActionsQuestionCategory>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<ActionsQuestionCategory>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(ActionsQuestionCategory entity)
    {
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
        string tInsertSQL = $"EXEC sproc_ActionsQuestionCategoryInsert {tFinalParams}";

        try
        {
            _ = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@ActionQuestionCategoryID");
            int tEntityId = -1; // Execution failed, default value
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

    public async Task<Result<int>> InsertAsync(ActionsQuestionCategory entity)
    {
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
        string tInsertSQL = $"EXEC sproc_ActionsQuestionCategoryInsert {tFinalParams}";

        try
        {
            _ = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@ActionQuestionCategoryID");
            int tEntityId = -1; // Execution failed, default value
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

    public Task<Result<int>> Update(int id, ActionsQuestionCategory entity)
    {
        // Fetch existing entity
        var tAction = GetById(id);

        if(tAction is null)
            return Task.FromResult(Result<int>.Failure(
                "Actions Question Category not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tAction.ActionQuestionCategoryID != entity.ActionQuestionCategoryID)
            return Task.FromResult(Result<int>.Failure(
                "Actions Question Category ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tAction.QuestionCategoryID = entity.QuestionCategoryID;
        tAction.ActionsID = entity.ActionsID;
        tAction.IsActionMandatory = entity.IsActionMandatory;
        tAction.OrderBy = entity.OrderBy;
        tAction.Active = entity.Active;
        tAction.LastUpdated = entity.LastUpdated;
        tAction.UpdatedBy = entity.UpdatedBy;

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
                    "Actions Question Category not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, ActionsQuestionCategory entity)
    {
        // Fetch existing entity
        var tAction = await GetByIdAsync(id);

        if(tAction is null)
            return Result<int>.Failure(
                "Actions Question Category not found.",
                 ErrorCodes.NotFound);

        if(tAction.ActionQuestionCategoryID != entity.ActionQuestionCategoryID)
            return Result<int>.Failure(
                "Actions Question Category ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tAction.QuestionCategoryID = entity.QuestionCategoryID;
        tAction.ActionsID = entity.ActionsID;
        tAction.IsActionMandatory = entity.IsActionMandatory;
        tAction.OrderBy = entity.OrderBy;
        tAction.Active = entity.Active;
        tAction.LastUpdated = entity.LastUpdated;
        tAction.UpdatedBy = entity.UpdatedBy;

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
                    "Actions Question Category not found.",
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
    /// Generates insert Sql Parameters for a new Actions Question Category
    /// </summary>
    /// <param name="action">Actions Question Category</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(ActionsQuestionCategory action)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@QuestionCategoryID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = action.QuestionCategoryID},
            new SqlParameter("@ActionsID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = action.ActionsID},
            new SqlParameter("@IsActionMandatory", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = action.IsActionMandatory},
            new SqlParameter("@OrderBy", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = action.OrderBy},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.NVarChar, 100) { Value = (object?)action.UpdatedBy ?? DBNull.Value },
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = action.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = action.Active}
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
        return mDbContext.ActionsQuestionCategory.Any(e => e.ActionQuestionCategoryID == id);
    }
    #endregion

    #endregion
}
