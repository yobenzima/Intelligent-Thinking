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

public class ActionsService : IEntityService<Actions>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public ActionsService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Actions entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Actions.Find(entity.ActionsID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Actions with ID {entity.ActionsID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.ActionsID != entity.ActionsID)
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

    public async Task<Result<int>> DeleteAsync(Actions entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Actions.FindAsync(entity.ActionsID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Actions with ID {entity.ActionsID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.ActionsID != entity.ActionsID)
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

    public Actions? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tAction = mDbContext.Actions.Find(id);

        if(tAction is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tAction;
    }

    public async Task<Actions?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tAction = await mDbContext.Actions.FindAsync(id);

        if(tAction is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tAction;
    }

    public IList<Actions> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<Actions> tActions = new();
        foreach(var tId in ids)
        {
            var tAction = mDbContext.Actions.Find(tId);
            if(tAction is not null)
                tActions.Add(tAction);
        }
        return tActions;
    }

    public async Task<IList<Actions>> GetAllAsync()
    {
        var tQuery = mDbContext.Actions
                     .OrderBy(qc => qc.ActionsID)
                     .ThenBy(qc => qc.ActionsName);

        var tActions = await tQuery.ToListAsync();

        return tActions;
    }

    public IList<Actions> GetAll()
    {
        var tQuery = mDbContext.Actions
                     .OrderBy(qc => qc.ActionsID)
                     .ThenBy(qc => qc.ActionsName);

        var tActions = tQuery.ToList();

        return tActions;
    }

    public IPagedList<Actions> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.Actions
                     .OrderBy(qc => qc.ActionsID)
                     .ThenBy(qc => qc.ActionsName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Actions ORDER BY ActionsID, ActionsName
         */
        //var tActions = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Actions WHERE Active = 1 ORDER BY ActionsID, ActionsName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Actions>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Actions>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Actions>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Actions> tQuery = mDbContext.Actions
                     .OrderBy(qc => qc.ActionsID)
                     .ThenBy(qc => qc.ActionsName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Actions ORDER BY ActionsID, ActionsName
         */
        //var tCoverLetters = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Actions WHERE Active = 1 ORDER BY ActionsID, ActionsName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Actions>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Actions>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Actions entity)
    {
        // Check for duplicate Actions Name
        if(entity.ActionsName is not null && Exists(entity.ActionsName))
            return Task.FromResult(Result<int>.Failure(
                $"Actions with name '{entity.ActionsName}' already exists.",
                ErrorCodes.DuplicateName));

        var tProcedureName = "sproc_ActionsInsert";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @Actions, @Description, @IsActionTaken, @IsGlobal, " +
            $"@IsActionReassignment, @IsActionReactivation, @IsActionEscalation, @IsActionDelayEscalation, " +
            $"@IsFeedbackAction, @IsRootCause, @IsStatusAction, @LastUpdated, @UpdatedBy, @Active, @ActionsID OUTPUT";

        try
        {
            _ = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@ActionsID");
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

    public async Task<Result<int>> InsertAsync(Actions entity)
    {
        // Check for duplicate Actions Name
        if(entity.ActionsName is not null && Exists(entity.ActionsName))
            return Result<int>.Failure(
                $"Actions with name '{entity.ActionsName}' already exists.",
                ErrorCodes.DuplicateName);

        var tProcedureName = "sproc_ActionsInsert";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName);       
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @Actions, @Description, @IsActionTaken, @IsGlobal, " +
            $"@IsActionReassignment, @IsActionReactivation, @IsActionEscalation, @IsActionDelayEscalation, " +
            $"@IsFeedbackAction, @IsRootCause, @IsStatusAction,  @UpdatedBy, @LastUpdated, @Active, @ActionsID OUTPUT";

        try
        {
            _ = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@ActionsID");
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

            return Result<int>.Success(tEntityId,
                $"Actions with name '{entity.ActionsName}' successfully created.");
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

    public Task<Result<int>> Update(int id, Actions entity)
    {
        // Fetch existing entity
        var tAction = GetById(id);

        if(tAction is null)
            return Task.FromResult(Result<int>.Failure(
                "Actions not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tAction.ActionsID != entity.ActionsID)
            return Task.FromResult(Result<int>.Failure(
                "Actions ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tAction.ActionsName = entity.ActionsName;
        tAction.Description = entity.Description;
        tAction.IsActionTaken = entity.IsActionTaken;
        tAction.IsGlobal = entity.IsGlobal;
        tAction.IsActionReassignment = entity.IsActionReassignment;
        tAction.IsActionReactivation = entity.IsActionReactivation;
        tAction.IsActionEscalation = entity.IsActionEscalation;
        tAction.IsActionDelayEscalation = entity.IsActionDelayEscalation;
        tAction.IsFeedbackAction = entity.IsFeedbackAction;
        tAction.IsRootCause = entity.IsRootCause;
        tAction.IsStatusAction = entity.IsStatusAction;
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
                    "Actions not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Actions entity)
    {
        // Fetch existing tracked entity
        var tAction = await GetByIdAsync(id);

        if(tAction is null)
            return Result<int>.Failure(
                "Actions not found.",
                 ErrorCodes.NotFound);

        if(tAction.ActionsID != entity.ActionsID)
            return Result<int>.Failure(
                "Actions ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tAction.ActionsName = entity.ActionsName;
        tAction.Description = entity.Description;
        tAction.IsActionTaken = entity.IsActionTaken;
        tAction.IsGlobal = entity.IsGlobal;
        tAction.IsActionReassignment = entity.IsActionReassignment;
        tAction.IsActionReactivation = entity.IsActionReactivation;
        tAction.IsActionEscalation = entity.IsActionEscalation;
        tAction.IsActionDelayEscalation = entity.IsActionDelayEscalation;
        tAction.IsFeedbackAction = entity.IsFeedbackAction;
        tAction.IsRootCause = entity.IsRootCause;
        tAction.IsStatusAction = entity.IsStatusAction;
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
                    "Actions not found.",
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
    private static SqlParameter[] PopulateParameters(Actions entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@ActionsID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@Actions":
                    tParameter.Value = entity.ActionsName;
                    break;

                case "@Description":
                    tParameter.Value = (object?)entity.Description ?? DBNull.Value;
                    break;

                case "@IsActionTaken":
                    tParameter.Value = entity.IsActionTaken;
                    break;

                case "@IsGlobal":
                    tParameter.Value = entity.IsGlobal;
                    break;

                case "@IsActionReassignment":
                    tParameter.Value = entity.IsActionReassignment;
                    break;

                case "@IsActionReactivation":
                    tParameter.Value = entity.IsActionReactivation;
                    break;

                case "@IsActionEscalation":
                    tParameter.Value = entity.IsActionEscalation;
                    break;

                case "@IsActionDelayEscalation":
                    tParameter.Value = entity.IsActionDelayEscalation;
                    break;

                case "@IsFeedbackAction":
                    tParameter.Value = entity.IsFeedbackAction;
                    break;

                case "@IsRootCause":
                    tParameter.Value = entity.IsRootCause;
                    break;

                case "@IsStatusAction":
                    tParameter.Value = entity.IsStatusAction;
                    break;

                case "@UpdatedBy":
                    tParameter.Value = entity.UpdatedBy;
                    break;

                case "@LastUpdated":
                    tParameter.Value = entity.LastUpdated;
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
    /// Generates insert Sql Parameters for a new Actions
    /// </summary>
    /// <param name="action">Actions</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Actions action)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@Actions", System.Data.SqlDbType.NVarChar, 100) { Direction = System.Data.ParameterDirection.Input, Value = (object?)action.ActionsName ?? DBNull.Value },
            new SqlParameter("@Description", System.Data.SqlDbType.NVarChar, 500) { Direction = System.Data.ParameterDirection.Input, Value = (object?)action.Description ?? DBNull.Value },
            new SqlParameter("@IsActionTaken", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = action.IsActionTaken },
            new SqlParameter("@IsGlobal", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = action.IsGlobal },
            new SqlParameter("@IsActionReassignment", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = action.IsActionReassignment },
            new SqlParameter("@IsActionReactivation", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = action.IsActionReactivation },
            new SqlParameter("@IsActionEscalation", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = (object?)action.IsActionEscalation ?? DBNull.Value },
            new SqlParameter("@IsActionDelayEscalation", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = (object?)action.IsActionDelayEscalation ?? DBNull.Value },
            new SqlParameter("@IsFeedbackAction", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = action.IsFeedbackAction },
            new SqlParameter("@IsRootCause", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = (object?)action.IsRootCause ?? DBNull.Value },
            new SqlParameter("@IsStatusAction", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = (object?)action.IsStatusAction ?? DBNull.Value },
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.NVarChar, 100) { Direction = System.Data.ParameterDirection.Input, Value = (object?)action.UpdatedBy ?? DBNull.Value },
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = action.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = action.Active},
            new SqlParameter("@ActionsID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.Actions.Any(e => e.ActionsID == id);
    }

    private bool Exists(string actionsName)
    {
        return mDbContext.Actions.Any(e => EF.Functions.Like(e.ActionsName, $"%{actionsName}%"));
    }
    #endregion

    #endregion
}
