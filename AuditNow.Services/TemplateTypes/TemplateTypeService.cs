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

namespace AuditNow.Services.TemplateTypes;

public class TemplateTypeService : IEntityService<TemplateType>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private static readonly Dictionary<string, SqlParameter[]> mParameterCache = new();
    #endregion

    #region Ctor
    public TemplateTypeService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(TemplateType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.TemplateType.Find(entity.TemplateTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"TemplateType with ID {entity.TemplateTypeID} does not exist.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.TemplateTypeID != entity.TemplateTypeID)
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

    public async Task<Result<int>> DeleteAsync(TemplateType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.TemplateType.FindAsync(entity.TemplateTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"TemplateType with ID {entity.TemplateTypeID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.TemplateTypeID != entity.TemplateTypeID)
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
        return Result<int>.Success(tRowsAffected, $"TemplateType with name {entity.TemplateTypeName} has been deactivated.");
    }

    public TemplateType? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tTemplateType = mDbContext.TemplateType.Find(id);

        if(tTemplateType is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tTemplateType;
    }

    public async Task<TemplateType?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tTemplateType = await mDbContext.TemplateType.FindAsync(id);

        if(tTemplateType is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tTemplateType;
    }

    public IList<TemplateType> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<TemplateType> tTemplateTypes = new();
        foreach(var tId in ids)
        {
            var tTemplateType = mDbContext.TemplateType.Find(tId);
            if(tTemplateType is not null)
                tTemplateTypes.Add(tTemplateType);
        }
        return tTemplateTypes;
    }

    public async Task<IList<TemplateType>> GetAllAsync()
    {
        var tQuery = mDbContext.TemplateType
                     .OrderBy(h => h.TemplateTypeID)
                     .ThenBy(h => h.TemplateTypeName);

        var tTemplateTypes = await tQuery.ToListAsync();

        return tTemplateTypes;
    }

    public IList<TemplateType> GetAll()
    {
        var tQuery = mDbContext.TemplateType
                     .OrderBy(h => h.TemplateTypeID)
                     .ThenBy(h => h.TemplateTypeName);

        var tTemplateTypes = tQuery.ToList();

        return tTemplateTypes;
    }

    public IPagedList<TemplateType> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.TemplateType
                     .OrderBy(h => h.TemplateTypeID)
                     .ThenBy(h => h.TemplateTypeName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM TemplateType ORDER BY TemplateTypeID, TemplateTypeName
         */
        //var tTemplateTypes = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM TemplateType WHERE Active = 1 ORDER BY TemplateTypeID, TemplateTypeName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<TemplateType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<TemplateType>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<TemplateType>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<TemplateType> tQuery = mDbContext.TemplateType
                     .OrderBy(h => h.TemplateTypeID)
                     .ThenBy(h => h.TemplateTypeName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM TemplateType ORDER BY TemplateTypeID, TemplateTypeName
         */
        //var tTemplateTypes = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM TemplateType WHERE Active = 1 ORDER BY TemplateTypeID, TemplateTypeName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<TemplateType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<TemplateType>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(TemplateType entity)
    {
        // Check for duplicate TemplateType Name
        if(entity.TemplateTypeName is not null && Exists(entity.TemplateTypeName))
            return Task.FromResult(Result<int>.Failure(
                $"TemplateType with name '{entity.TemplateTypeName}' already exists.",
                ErrorCodes.DuplicateName));

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sp_InsertTemplateType";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @TemplateType, @IsScheduledAuditor, @IsScheduledSite, @IsReScheduledSite, " +
            $"@IsNotification, @IsAuditReport, @IsScheduledSamples, @IsForgotPassword, @IsNewIncident, @IsUpdateIncident, " +
            $"@IsDeleteIncident, @IsReassignedIncident, @IsReactivatedIncident, @IsNewAction, @IsUpdateAction, @IsDeleteAction, " +
            $"@IsIncidentStatusNotification, @IsEscalation, @IsIncompleteAuditNotification, @IsScheduledSurvey, @IsCompletedSurvey, " +
            $"@IsReminderSurvey, @LastUpdated, @UpdatedBy, @Active, @TemplateTypeID OUTPUT";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@TemplateTypeID");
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

            return Task.FromResult(Result<int>.Success(tEntityId, $"TemplateType with name '{entity.TemplateTypeName}' successfully created."));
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

    public async Task<Result<int>> InsertAsync(TemplateType entity)
    {
        // Check for duplicate TemplateType Name
        if(entity.TemplateTypeName is not null && Exists(entity.TemplateTypeName))
            return Result<int>.Failure(
                $"TemplateType with name '{entity.TemplateTypeName}' already exists.",
                ErrorCodes.DuplicateName);

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sp_InsertTemplateType";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName); // GenerateInsertParameter(entity);      
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @TemplateType, @IsScheduledAuditor, @IsScheduledSite, @IsReScheduledSite, " +
            $"@IsNotification, @IsAuditReport, @IsScheduledSamples, @IsForgotPassword, @IsNewIncident, @IsUpdateIncident, " +
            $"@IsDeleteIncident, @IsReassignedIncident, @IsReactivatedIncident, @IsNewAction, @IsUpdateAction, @IsDeleteAction, " +
            $"@IsIncidentStatusNotification, @IsEscalation, @IsIncompleteAuditNotification, @IsScheduledSurvey, @IsCompletedSurvey, " +
            $"@IsReminderSurvey, @LastUpdated, @UpdatedBy, @Active, @TemplateTypeID OUTPUT";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tInsertParameters.FirstOrDefault(p => p.ParameterName == "@TemplateTypeID");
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

            return Result<int>.Success(tEntityId, $"TemplateType with name '{entity.TemplateTypeName}' successfully created.");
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

    public Task<Result<int>> Update(int id, TemplateType entity)
    {
        // Fetch existing entity
        var tTemplateType = GetById(id);

        if(tTemplateType is null)
            return Task.FromResult(Result<int>.Failure(
                "TemplateType not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tTemplateType.TemplateTypeID != entity.TemplateTypeID)
            return Task.FromResult(Result<int>.Failure(
                "TemplateType ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tTemplateType.TemplateTypeName = entity.TemplateTypeName;
        tTemplateType.IsScheduledAuditor = entity.IsScheduledAuditor;
        tTemplateType.IsScheduledSite = entity.IsScheduledSite;
        tTemplateType.IsReScheduledSite = entity.IsReScheduledSite;
        tTemplateType.IsNotification = entity.IsNotification;
        tTemplateType.IsAuditReport = entity.IsAuditReport;
        tTemplateType.IsScheduledSamples = entity.IsScheduledSamples;
        tTemplateType.IsForgotPassword = entity.IsForgotPassword;
        tTemplateType.IsNewIncident = entity.IsNewIncident;
        tTemplateType.IsUpdateIncident = entity.IsUpdateIncident;
        tTemplateType.IsDeleteIncident = entity.IsDeleteIncident;
        tTemplateType.IsReassignedIncident = entity.IsReassignedIncident;
        tTemplateType.IsReactivatedIncident = entity.IsReactivatedIncident;
        tTemplateType.IsNewAction = entity.IsNewAction;
        tTemplateType.IsUpdateAction = entity.IsUpdateAction;
        tTemplateType.IsDeleteAction = entity.IsDeleteAction;
        tTemplateType.IsIncidentStatusNotification = entity.IsIncidentStatusNotification;
        tTemplateType.IsEscalation = entity.IsEscalation;
        tTemplateType.IsIncompleteAuditNotification = entity.IsIncompleteAuditNotification;
        tTemplateType.IsScheduledSurvey = entity.IsScheduledSurvey;
        tTemplateType.IsCompletedSurvey = entity.IsCompletedSurvey;
        tTemplateType.IsReminderSurvey = entity.IsReminderSurvey;
        tTemplateType.LastUpdated = entity.LastUpdated;
        tTemplateType.UpdatedBy = entity.UpdatedBy;
        tTemplateType.Active = entity.Active;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue, $"TemplateType updated {tTemplateType.TemplateTypeName} successfully."));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "TemplateType not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, TemplateType entity)
    {
        // Fetch existing tracked entity
        var tTemplateType = await GetByIdAsync(id);

        if(tTemplateType is null)
            return Result<int>.Failure(
                "TemplateType not found.",
                 ErrorCodes.NotFound);

        if(tTemplateType.TemplateTypeID != entity.TemplateTypeID)
            return Result<int>.Failure(
                "TemplateType ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tTemplateType.TemplateTypeName = entity.TemplateTypeName;
        tTemplateType.IsScheduledAuditor = entity.IsScheduledAuditor;
        tTemplateType.IsScheduledSite = entity.IsScheduledSite;
        tTemplateType.IsReScheduledSite = entity.IsReScheduledSite;
        tTemplateType.IsNotification = entity.IsNotification;
        tTemplateType.IsAuditReport = entity.IsAuditReport;
        tTemplateType.IsScheduledSamples = entity.IsScheduledSamples;
        tTemplateType.IsForgotPassword = entity.IsForgotPassword;
        tTemplateType.IsNewIncident = entity.IsNewIncident;
        tTemplateType.IsUpdateIncident = entity.IsUpdateIncident;
        tTemplateType.IsDeleteIncident = entity.IsDeleteIncident;
        tTemplateType.IsReassignedIncident = entity.IsReassignedIncident;
        tTemplateType.IsReactivatedIncident = entity.IsReactivatedIncident;
        tTemplateType.IsNewAction = entity.IsNewAction;
        tTemplateType.IsUpdateAction = entity.IsUpdateAction;
        tTemplateType.IsDeleteAction = entity.IsDeleteAction;
        tTemplateType.IsIncidentStatusNotification = entity.IsIncidentStatusNotification;
        tTemplateType.IsEscalation = entity.IsEscalation;
        tTemplateType.IsIncompleteAuditNotification = entity.IsIncompleteAuditNotification;
        tTemplateType.IsScheduledSurvey = entity.IsScheduledSurvey;
        tTemplateType.IsCompletedSurvey = entity.IsCompletedSurvey;
        tTemplateType.IsReminderSurvey = entity.IsReminderSurvey;
        tTemplateType.LastUpdated = entity.LastUpdated;
        tTemplateType.UpdatedBy = entity.UpdatedBy;
        tTemplateType.Active = entity.Active;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"TemplateType updated {tTemplateType.TemplateTypeName} successfully.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "TemplateType not found.",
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
    /// <param name="entity">The template type entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(TemplateType entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@TemplateTypeID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@TemplateType":
                    tParameter.Value = entity.TemplateTypeName;
                    break;

                case "@IsScheduledAuditor":
                    tParameter.Value = entity.IsScheduledAuditor;
                    break;

                case "@IsScheduledSite":
                    tParameter.Value = entity.IsScheduledSite;
                    break;

                case "@IsReScheduledSite":
                    tParameter.Value = entity.IsReScheduledSite;
                    break;

                case "@IsNotification":
                    tParameter.Value = entity.IsNotification;
                    break;

                case "@IsAuditReport":
                    tParameter.Value = entity.IsAuditReport;
                    break;

                case "@IsScheduledSamples":
                    tParameter.Value = entity.IsScheduledSamples;
                    break;

                case "@IsForgotPassword":
                    tParameter.Value = entity.IsForgotPassword;
                    break;

                case "@IsNewIncident":
                    tParameter.Value = entity.IsNewIncident;
                    break;

                case "@IsUpdateIncident":
                    tParameter.Value = entity.IsUpdateIncident;
                    break;

                case "@IsDeleteIncident":
                    tParameter.Value = entity.IsDeleteIncident;
                    break;

                case "@IsReassignedIncident":
                    tParameter.Value = entity.IsReassignedIncident;
                    break;

                case "@IsReactivatedIncident":
                    tParameter.Value = entity.IsReactivatedIncident;
                    break;

                case "@IsNewAction":
                    tParameter.Value = entity.IsNewAction;
                    break;

                case "@IsUpdateAction":
                    tParameter.Value = entity.IsUpdateAction;
                    break;

                case "@IsDeleteAction":
                    tParameter.Value = entity.IsDeleteAction;
                    break;

                case "@IsIncidentStatusNotification":
                    tParameter.Value = entity.IsIncidentStatusNotification;
                    break;

                case "@IsEscalation":
                    tParameter.Value = entity.IsEscalation;
                    break;

                case "@IsIncompleteAuditNotification":
                    tParameter.Value = entity.IsIncompleteAuditNotification;
                    break;

                case "@IsScheduledSurvey":
                    tParameter.Value = entity.IsScheduledSurvey;
                    break;

                case "@IsCompletedSurvey":
                    tParameter.Value = entity.IsCompletedSurvey;
                    break;

                case "@IsReminderSurvey":
                    tParameter.Value = entity.IsReminderSurvey;
                    break;

                case "@LastUpdated":
                    tParameter.Value = entity.LastUpdated;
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
    /// Generates insert Sql Parameters for a new TemplateType
    /// </summary>
    /// <param name="handheld">TemplateType</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(TemplateType handheld)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@TemplateTypeID", SqlDbType.Int){ Direction = ParameterDirection.Output },
            new SqlParameter("@TemplateType", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = handheld.TemplateTypeName},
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
        return mDbContext.TemplateType.Any(e => e.TemplateTypeID == id);
    }

    private bool Exists(string templateTypeName)
    {
        return mDbContext.TemplateType.Any(e => EF.Functions.Like(e.TemplateTypeName, $"%{templateTypeName}%"));
    }
    #endregion

    #endregion
}