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

namespace AuditNow.Services.Incidents;

public class IncidentActionsService : IEntityService<IncidentActions>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public IncidentActionsService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(IncidentActions entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.IncidentActions.Find(entity.IncidentActionsID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Incident Actions with ID {entity.IncidentActionsID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.IncidentActionsID != entity.IncidentActionsID)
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

    public async Task<Result<int>> DeleteAsync(IncidentActions entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.IncidentActions.FindAsync(entity.IncidentActionsID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Incident Actions with ID {entity.IncidentActionsID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.IncidentActionsID != entity.IncidentActionsID)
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

    public IncidentActions? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tIncidentActions = mDbContext.IncidentActions.Find(id);

        if(tIncidentActions is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tIncidentActions;
    }

    public async Task<IncidentActions?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tIncidentActions = await mDbContext.IncidentActions.FindAsync(id);

        if(tIncidentActions is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tIncidentActions;
    }

    public IList<IncidentActions> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<IncidentActions> tIncidentActionsList = new();
        foreach(var tId in ids)
        {
            var tIncidentActions = mDbContext.IncidentActions.Find(tId);
            if(tIncidentActions is not null)
                tIncidentActionsList.Add(tIncidentActions);
        }
        return tIncidentActionsList;
    }

    public async Task<IList<IncidentActions>> GetAllAsync()
    {
        var tQuery = mDbContext.IncidentActions
                     .OrderBy(ia => ia.IncidentActionsID)
                     .ThenBy(ia => ia.Title);

        var tIncidentActionsList = await tQuery.ToListAsync();

        return tIncidentActionsList;
    }

    public IList<IncidentActions> GetAll()
    {
        var tQuery = mDbContext.IncidentActions
                     .OrderBy(ia => ia.IncidentActionsID)
                     .ThenBy(ia => ia.Title);

        var tIncidentActionsList = tQuery.ToList();

        return tIncidentActionsList;
    }

    public IPagedList<IncidentActions> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.IncidentActions
                     .OrderBy(ia => ia.IncidentActionsID)
                     .ThenBy(ia => ia.Title);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM IncidentActions ORDER BY IncidentActionsID, Title
         */
        //var tIncidentActionsList = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM IncidentActions WHERE Active = 1 ORDER BY IncidentActionsID, Title
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<IncidentActions>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<IncidentActions>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<IncidentActions>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<IncidentActions> tQuery = mDbContext.IncidentActions
                     .OrderBy(ia => ia.IncidentActionsID)
                     .ThenBy(ia => ia.Title);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM IncidentActions ORDER BY IncidentActionsID, Title
         */
        //var tIncidentActionsList = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM IncidentActions WHERE Active = 1 ORDER BY IncidentActionsID, Title
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<IncidentActions>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<IncidentActions>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(IncidentActions entity)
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
        string tInsertSQL = $"EXEC sproc_IncidentActionsInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@IncidentActionsID");
            // Check if output parameter exists and has a value, then assign it to tEntityId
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

    public async Task<Result<int>> InsertAsync(IncidentActions entity)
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
        string tInsertSQL = $"EXEC sproc_IncidentActionsInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@IncidentActionsID");
            // Check if output parameter exists and has a value, then assign it to tEntityId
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

    public Task<Result<int>> Update(int id, IncidentActions entity)
    {
        // Fetch existing entity
        var tIncidentActions = GetById(id);

        if(tIncidentActions is null)
            return Task.FromResult(Result<int>.Failure(
                "Incident Actions not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tIncidentActions.IncidentActionsID != entity.IncidentActionsID)
            return Task.FromResult(Result<int>.Failure(
                "Incident Actions ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tIncidentActions.IncidentID = entity.IncidentID;
        tIncidentActions.ActionDate = entity.ActionDate;
        tIncidentActions.ActionsID = entity.ActionsID;
        tIncidentActions.StatusID = entity.StatusID;
        tIncidentActions.IsPublic = entity.IsPublic;
        tIncidentActions.RootCauseID = entity.RootCauseID;
        tIncidentActions.DelayReasonID = entity.DelayReasonID;
        tIncidentActions.Title = entity.Title;
        tIncidentActions.PeriodValue = entity.PeriodValue;
        tIncidentActions.Description = entity.Description;
        tIncidentActions.EstimatedCost = entity.EstimatedCost;
        tIncidentActions.ActualCost = entity.ActualCost;
        tIncidentActions.FeedbackUser = entity.FeedbackUser;
        tIncidentActions.FeedbackContact = entity.FeedbackContact;
        tIncidentActions.FeedbackConsumer = entity.FeedbackConsumer;
        tIncidentActions.PreviousAssignedUser = entity.PreviousAssignedUser;
        tIncidentActions.PreviousAssignedContact = entity.PreviousAssignedContact;
        tIncidentActions.CurrentAssignedUser = entity.CurrentAssignedUser;
        tIncidentActions.CurrentAssignedContact = entity.CurrentAssignedContact;
        tIncidentActions.PreviousDepartmentID = entity.PreviousDepartmentID;
        tIncidentActions.CurrentDepartmentID = entity.CurrentDepartmentID;
        tIncidentActions.PreviousQuestionCategoryID = entity.PreviousQuestionCategoryID;
        tIncidentActions.CurrentQuestionCategoryID = entity.CurrentQuestionCategoryID;
        tIncidentActions.PreviousPriorityID = entity.PreviousPriorityID;
        tIncidentActions.CurrentPriorityID = entity.CurrentPriorityID;
        tIncidentActions.DelayEscalationDate = entity.DelayEscalationDate;
        tIncidentActions.CreatedByUser = entity.CreatedByUser;
        tIncidentActions.CreatedByContact = entity.CreatedByContact;
        tIncidentActions.UpdatedByID = entity.UpdatedByID;
        tIncidentActions.UpdatedBy = entity.UpdatedBy;
        tIncidentActions.LastUpdated = entity.LastUpdated;
        tIncidentActions.Active = entity.Active;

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
                    "Incident Actions not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, IncidentActions entity)
    {
        // Fetch existing tracked entity
        var tIncidentActions = await GetByIdAsync(id);

        if(tIncidentActions is null)
            return Result<int>.Failure(
                "Incident Actions not found.",
                 ErrorCodes.NotFound);

        if(tIncidentActions.IncidentActionsID != entity.IncidentActionsID)
            return Result<int>.Failure(
                "Incident Actions ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tIncidentActions.IncidentID = entity.IncidentID;
        tIncidentActions.ActionDate = entity.ActionDate;
        tIncidentActions.ActionsID = entity.ActionsID;
        tIncidentActions.StatusID = entity.StatusID;
        tIncidentActions.IsPublic = entity.IsPublic;
        tIncidentActions.RootCauseID = entity.RootCauseID;
        tIncidentActions.DelayReasonID = entity.DelayReasonID;
        tIncidentActions.Title = entity.Title;
        tIncidentActions.PeriodValue = entity.PeriodValue;
        tIncidentActions.Description = entity.Description;
        tIncidentActions.EstimatedCost = entity.EstimatedCost;
        tIncidentActions.ActualCost = entity.ActualCost;
        tIncidentActions.FeedbackUser = entity.FeedbackUser;
        tIncidentActions.FeedbackContact = entity.FeedbackContact;
        tIncidentActions.FeedbackConsumer = entity.FeedbackConsumer;
        tIncidentActions.PreviousAssignedUser = entity.PreviousAssignedUser;
        tIncidentActions.PreviousAssignedContact = entity.PreviousAssignedContact;
        tIncidentActions.CurrentAssignedUser = entity.CurrentAssignedUser;
        tIncidentActions.CurrentAssignedContact = entity.CurrentAssignedContact;
        tIncidentActions.PreviousDepartmentID = entity.PreviousDepartmentID;
        tIncidentActions.CurrentDepartmentID = entity.CurrentDepartmentID;
        tIncidentActions.PreviousQuestionCategoryID = entity.PreviousQuestionCategoryID;
        tIncidentActions.CurrentQuestionCategoryID = entity.CurrentQuestionCategoryID;
        tIncidentActions.PreviousPriorityID = entity.PreviousPriorityID;
        tIncidentActions.CurrentPriorityID = entity.CurrentPriorityID;
        tIncidentActions.DelayEscalationDate = entity.DelayEscalationDate;
        tIncidentActions.CreatedByUser = entity.CreatedByUser;
        tIncidentActions.CreatedByContact = entity.CreatedByContact;
        tIncidentActions.UpdatedByID = entity.UpdatedByID;
        tIncidentActions.UpdatedBy = entity.UpdatedBy;
        tIncidentActions.LastUpdated = entity.LastUpdated;
        tIncidentActions.Active = entity.Active;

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
                    "Incident Actions not found.",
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
    /// Generates insert Sql Parameters for a new IncidentActions
    /// </summary>
    /// <param name="incidentActions">IncidentActions</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(IncidentActions incidentActions)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@IncidentID", System.Data.SqlDbType.BigInt){ Direction = System.Data.ParameterDirection.Input, Value = incidentActions.IncidentID},
            new SqlParameter("@ActionDate", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.ActionDate ?? DBNull.Value},
            new SqlParameter("@ActionsID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = incidentActions.ActionsID},
            new SqlParameter("@StatusID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.StatusID ?? DBNull.Value},
            new SqlParameter("@IsPublic", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incidentActions.IsPublic},
            new SqlParameter("@RootCauseID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.RootCauseID ?? DBNull.Value},
            new SqlParameter("@DelayReasonID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.DelayReasonID ?? DBNull.Value},
            new SqlParameter("@Title", System.Data.SqlDbType.VarChar, 100){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.Title ?? DBNull.Value},
            new SqlParameter("@PeriodValue", System.Data.SqlDbType.BigInt){ Direction = System.Data.ParameterDirection.Input, Value = incidentActions.PeriodValue},
            new SqlParameter("@Description", System.Data.SqlDbType.VarChar, 8000){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.Description ?? DBNull.Value},
            new SqlParameter("@EstimatedCost", System.Data.SqlDbType.Decimal){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.EstimatedCost ?? DBNull.Value},
            new SqlParameter("@ActualCost", System.Data.SqlDbType.Decimal){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.ActualCost ?? DBNull.Value},
            new SqlParameter("@FeedbackUser", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.FeedbackUser ?? DBNull.Value},
            new SqlParameter("@FeedbackContact", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.FeedbackContact ?? DBNull.Value},
            new SqlParameter("@FeedbackConsumer", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.FeedbackConsumer ?? DBNull.Value},
            new SqlParameter("@PreviousAssignedUser", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.PreviousAssignedUser ?? DBNull.Value},
            new SqlParameter("@PreviousAssignedContact", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.PreviousAssignedContact ?? DBNull.Value},
            new SqlParameter("@CurrentAssignedUser", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.CurrentAssignedUser ?? DBNull.Value},
            new SqlParameter("@CurrentAssignedContact", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.CurrentAssignedContact ?? DBNull.Value},
            new SqlParameter("@PreviousDepartmentID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.PreviousDepartmentID ?? DBNull.Value},
            new SqlParameter("@CurrentDepartmentID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.CurrentDepartmentID ?? DBNull.Value},
            new SqlParameter("@PreviousQuestionCategoryID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.PreviousQuestionCategoryID ?? DBNull.Value},
            new SqlParameter("@CurrentQuestionCategoryID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.CurrentQuestionCategoryID ?? DBNull.Value},
            new SqlParameter("@PreviousPriorityID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.PreviousPriorityID ?? DBNull.Value},
            new SqlParameter("@CurrentPriorityID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.CurrentPriorityID ?? DBNull.Value},
            new SqlParameter("@DelayEscalationDate", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.DelayEscalationDate ?? DBNull.Value},
            new SqlParameter("@CreatedByUser", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.CreatedByUser ?? DBNull.Value},
            new SqlParameter("@CreatedByContact", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.CreatedByContact ?? DBNull.Value},
            new SqlParameter("@UpdatedByID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.UpdatedByID ?? DBNull.Value},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar, 50){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.UpdatedBy ?? DBNull.Value},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentActions.LastUpdated ?? DBNull.Value},
            new SqlParameter("@Active", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incidentActions.Active},
            new SqlParameter("@IncidentActionsID", System.Data.SqlDbType.BigInt){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.IncidentActions.Any(e => e.IncidentActionsID == id);
    }
    #endregion

    #endregion
}
