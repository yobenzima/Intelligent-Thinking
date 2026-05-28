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

namespace AuditNow.Services.ReportPermissions;

public class ReportPermissionService : IEntityService<ReportPermission>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private static readonly Dictionary<string, SqlParameter[]> mParameterCache = new();
    #endregion

    #region Ctor
    public ReportPermissionService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(ReportPermission entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.ReportPermission.Find(entity.ReportPermissionID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"ReportPermission with ID {entity.ReportPermissionID} does not exist.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.ReportPermissionID != entity.ReportPermissionID)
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

    public async Task<Result<int>> DeleteAsync(ReportPermission entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.ReportPermission.FindAsync(entity.ReportPermissionID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"ReportPermission with ID {entity.ReportPermissionID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.ReportPermissionID != entity.ReportPermissionID)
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
        return Result<int>.Success(tRowsAffected, $"ReportPermission with name {entity.ReportPermissionName} has been deactivated.");
    }

    public ReportPermission? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tReportPermission = mDbContext.ReportPermission.Find(id);

        if(tReportPermission is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tReportPermission;
    }

    public async Task<ReportPermission?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tReportPermission = await mDbContext.ReportPermission.FindAsync(id);

        if(tReportPermission is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tReportPermission;
    }

    public IList<ReportPermission> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<ReportPermission> tHandhelds = new();
        foreach(var tId in ids)
        {
            var tReportPermission = mDbContext.ReportPermission.Find(tId);
            if(tReportPermission is not null)
                tHandhelds.Add(tReportPermission);
        }
        return tHandhelds;
    }

    public async Task<IList<ReportPermission>> GetAllAsync()
    {
        var tQuery = mDbContext.ReportPermission
                     .OrderBy(h => h.ReportPermissionID)
                     .ThenBy(h => h.ReportPermissionName);

        var tHandhelds = await tQuery.ToListAsync();

        return tHandhelds;
    }

    public IList<ReportPermission> GetAll()
    {
        var tQuery = mDbContext.ReportPermission
                     .OrderBy(h => h.ReportPermissionID)
                     .ThenBy(h => h.ReportPermissionName);

        var tHandhelds = tQuery.ToList();

        return tHandhelds;
    }

    public IPagedList<ReportPermission> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.ReportPermission
                     .OrderBy(h => h.ReportPermissionID)
                     .ThenBy(h => h.ReportPermissionName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM ReportPermission ORDER BY ReportPermissionID, ReportPermissionName
         */
        //var tHandhelds = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM ReportPermission WHERE Active = 1 ORDER BY ReportPermissionID, ReportPermissionName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<ReportPermission>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<ReportPermission>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<ReportPermission>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<ReportPermission> tQuery = mDbContext.ReportPermission
                     .OrderBy(h => h.ReportPermissionID)
                     .ThenBy(h => h.ReportPermissionName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM ReportPermission ORDER BY ReportPermissionID, ReportPermissionName
         */
        //var tHandhelds = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM ReportPermission WHERE Active = 1 ORDER BY ReportPermissionID, ReportPermissionName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<ReportPermission>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<ReportPermission>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(ReportPermission entity)
    {
        // Check for duplicate ReportPermission Name
        if(entity.ReportPermissionName is not null && Exists(entity.ReportPermissionName))
            return Task.FromResult(Result<int>.Failure(
                $"ReportPermission with name '{entity.ReportPermissionName}' already exists.",
                ErrorCodes.DuplicateName));

        #region Reference Old Code
        /* Old way of doing it, hardcoding the parameters and their order which is error prone and can get out of sync with the stored procedure
         * Also if the stored procedure changes and we forget to update the code, it can lead to runtime errors that are hard to debug
         * 
         * SQL Executed: EXEC sproc_InsertHandheld @ReportPermission OUTPUT, @SQLUser, @SQLPassword, @UpdatedBy, @Active
         */

        /*
        var tParameters = GenerateInsertParameter(entity);
        // Select the names of all input tParameters
        var tInputParams = tParameters
            .Where(p => p.Direction == ParameterDirection.Input)
            .Select(p => p.ParameterName)
            .ToList();

        // Get the name of the output parameter
        var tOutputParam = tParameters
            .Where(p => p.Direction == ParameterDirection.Output)
            .Select(p => p.ParameterName + " OUT")
            .FirstOrDefault();

        // Join the input tParameters and append the output parameter
        var tFinalParams = String.Join(", ", tInputParams);
        if(!string.IsNullOrEmpty(tOutputParam))
            tFinalParams += ", " + tOutputParam;
        string tInsertSQL = $"EXEC sproc_InsertHandheld {tFinalParams}";
        */
        #endregion

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_InsertHandheld";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @ReportPermissionID OUTPUT, @ReportPermission, @SQLUser, @SQLPassword, @UpdatedBy, @Active";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@ReportPermissionID");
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

            return Task.FromResult(Result<int>.Success(tEntityId, $"ReportPermission with name '{entity.ReportPermissionName}' successfully created."));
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

    public async Task<Result<int>> InsertAsync(ReportPermission entity)
    {
        // Check for duplicate ReportPermission Name
        if(entity.ReportPermissionName is not null && Exists(entity.ReportPermissionName))
            return Result<int>.Failure(
                $"ReportPermission with name '{entity.ReportPermissionName}' already exists.",
                ErrorCodes.DuplicateName);

        #region Reference Old Code
        /* Old way of doing it, hardcoding the parameters and their order which is error prone and can get out of sync with the stored procedure
         * Also if the stored procedure changes and we forget to update the code, it can lead to runtime errors that are hard to debug
         * 
         * SQL Executed: EXEC sproc_InsertHandheld @ReportPermission OUTPUT, @SQLUser, @SQLPassword, @UpdatedBy, @Active
         */

        /*
        var tParameters = GenerateInsertParameter(entity);
        // Select the names of all input tParameters
        var tInputParams = tParameters
            .Where(p => p.Direction == ParameterDirection.Input)
            .Select(p => p.ParameterName)
            .ToList();

        // Get the name of the output parameter
        var tOutputParam = tParameters
            .Where(p => p.Direction == ParameterDirection.Output)
            .Select(p => p.ParameterName + " OUT")
            .FirstOrDefault();

        // Join the input tParameters and append the output parameter
        var tFinalParams = String.Join(", ", tInputParams);
        if(!string.IsNullOrEmpty(tOutputParam))
            tFinalParams += ", " + tOutputParam;
        string tInsertSQL = $"EXEC sproc_InsertHandheld {tFinalParams}";
        */
        #endregion

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_InsertHandheld";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName); // GenerateInsertParameter(entity);      
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @ReportPermissionID OUTPUT, @ReportPermission, @SQLUser, @SQLPassword, @UpdatedBy, @Active";
        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tInsertParameters.FirstOrDefault(p => p.ParameterName == "@ReportPermissionID");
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

            return Result<int>.Success(tEntityId, $"ReportPermission with name '{entity.ReportPermissionName}' successfully created.");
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

    public Task<Result<int>> Update(int id, ReportPermission entity)
    {
        // Fetch existing entity
        var tReportPermission = GetById(id);

        if(tReportPermission is null)
            return Task.FromResult(Result<int>.Failure(
                "ReportPermission not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tReportPermission.ReportPermissionID != entity.ReportPermissionID)
            return Task.FromResult(Result<int>.Failure(
                "ReportPermission ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tReportPermission.ReportPermissionName = entity.ReportPermissionName;
        tReportPermission.LastUpdated = entity.LastUpdated;
        tReportPermission.Active = entity.Active;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue, $"ReportPermission updated {tReportPermission.ReportPermissionName} successfully."));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "ReportPermission not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, ReportPermission entity)
    {
        // Fetch existing tracked entity
        var tReportPermission = await GetByIdAsync(id);

        if(tReportPermission is null)
            return Result<int>.Failure(
                "ReportPermission not found.",
                 ErrorCodes.NotFound);

        if(tReportPermission.ReportPermissionID != entity.ReportPermissionID)
            return Result<int>.Failure(
                "ReportPermission ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tReportPermission.ReportPermissionName = entity.ReportPermissionName;
        tReportPermission.LastUpdated = entity.LastUpdated;
        tReportPermission.Active = entity.Active;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"ReportPermission updated {tReportPermission.ReportPermissionName} successfully.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "ReportPermission not found.",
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
    private static SqlParameter[] PopulateParameters(ReportPermission entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@ReportPermissionID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@ReportPermission":
                    tParameter.Value = entity.ReportPermissionName;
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
    /// Generates insert Sql Parameters for a new ReportPermission
    /// </summary>
    /// <param name="handheld">ReportPermission</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(ReportPermission handheld)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@ReportPermissionID", SqlDbType.Int){ Direction = ParameterDirection.Output },
            new SqlParameter("@ReportPermission", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = handheld.ReportPermissionName},
            new SqlParameter("@LastUpdated", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = handheld.LastUpdated},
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
        return mDbContext.ReportPermission.Any(e => e.ReportPermissionID == id);
    }

    private bool Exists(string reportPermissionName)
    {
        return mDbContext.ReportPermission.Any(e => EF.Functions.Like(e.ReportPermissionName, $"%{reportPermissionName}%"));
    }
    #endregion

    #endregion
}