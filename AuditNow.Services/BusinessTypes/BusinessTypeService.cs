using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.BusinessTypes;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Services.BusinessTypes;

public class BusinessTypeService : IEntityService<BusinessType>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;

    public string ParentName { get; }
    #endregion

    #region Ctor
    public BusinessTypeService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(BusinessType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.BusinessType.Find(entity.BusinessTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Business Type with ID {entity.BusinessTypeID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.BusinessTypeID != entity.BusinessTypeID)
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

    public async Task<Result<int>> DeleteAsync(BusinessType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.BusinessType.FindAsync(entity.BusinessTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Business Type with ID {entity.BusinessTypeID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.BusinessTypeID != entity.BusinessTypeID)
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

    public BusinessType? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tBusinessType = mDbContext.BusinessType.Find(id);

        if(tBusinessType is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tBusinessType;
    }

    public async Task<BusinessType?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tBusinessType = await mDbContext.BusinessType.FindAsync(id);

        if(tBusinessType is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tBusinessType;
    }

    public IList<BusinessType> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<BusinessType> tBusinessTypes = new();
        foreach(var tId in ids)
        {
            var tBusinessType = mDbContext.BusinessType.Find(tId);
            if(tBusinessType is not null)
                tBusinessTypes.Add(tBusinessType);
        }

        return tBusinessTypes;
    }

    public async Task<IList<BusinessType>> GetAllAsync()
    {
        var tQuery = mDbContext.BusinessType
                     .OrderBy(ap => ap.BusinessTypeID)
                     .ThenBy(ap => ap.BusinessTypeName);

        var tBusinessTypes = await tQuery.ToListAsync();

        return tBusinessTypes;
    }

    public IList<BusinessType> GetAll()
    {
        var tQuery = mDbContext.BusinessType
                     .OrderBy(ap => ap.BusinessTypeID)
                     .ThenBy(ap => ap.BusinessTypeName);

        var tBusinessTypes = tQuery.ToList();

        return tBusinessTypes;
    }

    public IPagedList<BusinessType> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.BusinessType
                     .OrderBy(ap => ap.BusinessTypeID)
                     .ThenBy(ap => ap.BusinessTypeName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM BusinessType ORDER BY BusinessTypeID, BusinessTypeName
         */
        //var tBusinessTypes = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM BusinessType WHERE Active = 1 ORDER BY BusinessTypeID, BusinessTypeName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<BusinessType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<BusinessType>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<BusinessType>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<BusinessType> tQuery = mDbContext.BusinessType
                     .OrderBy(ap => ap.BusinessTypeID)
                     .ThenBy(ap => ap.BusinessTypeName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM BusinessType ORDER BY BusinessTypeID, BusinessTypeName
         */
        //var tBusinessTypes = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM BusinessType WHERE Active = 1 ORDER BY BusinessTypeID, BusinessTypeName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<BusinessType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<BusinessType>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(BusinessType entity)
    {
        // Check for duplicate Business Type Name
        if(entity.BusinessTypeName is not null && Exists(entity.BusinessTypeName))
            return Task.FromResult(Result<int>.Failure(
                $"Business Type with name '{entity.BusinessTypeName}' already exists.",
                ErrorCodes.DuplicateName));

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_InsertBusinessType";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @BusinessType, @ParentBusinessTypeID, @LogIncidents, " +
            $"@LogIncidentsClosed, @LogIncidentsByDepartment, @AutoApprove, @AutoMailAuditor," +
            $" @AutoMailAccountMain, @AutoMailSiteMain, @AutoMailSiteList, @SiteScheduledNotification, " +
            $"@AuditIncompleteNotification, @UpdatedBy, @Active, @BusinessTypeID OUTPUT";

        try
        {
            _ = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@BusinessTypeID");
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

    public async Task<Result<int>> InsertAsync(BusinessType entity)
    {
        // Check for duplicate Business Type Name
        if(entity.BusinessTypeName is not null && Exists(entity.BusinessTypeName))
            return Result<int>.Failure(
                $"Business Type with name '{entity.BusinessTypeName}' already exists.",
                ErrorCodes.DuplicateName);

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_InsertBusinessType";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName);
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @BusinessTypeID OUTPUT, @ParentBusinessTypeID, @BusinessType, " +
            $"@LogIncidents, @LogIncidentsClosed, @LogIncidentsByDepartment, @AutoApprove, @AutoMailAuditor, " +
            $"@AutoMailAccountMain, @AutoMailSiteMain, @AutoMailSiteList, @SiteScheduledNotification, " +
            $"@AuditIncompleteNotification, @UpdatedBy, @Active";

        try
        {
            _ = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@BusinessTypeID");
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

            return Result<int>.Success(tEntityId, $"Business Type with name '{entity.BusinessTypeName}' successfully created.");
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

    public Task<Result<int>> Update(int id, BusinessType entity)
    {
        // Fetch existing entity
        var tBusinessType = GetById(id);

        if(tBusinessType is null)
            return Task.FromResult(Result<int>.Failure(
                "Business Type not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tBusinessType.BusinessTypeID != entity.BusinessTypeID)
            return Task.FromResult(Result<int>.Failure(
                "Business Type ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tBusinessType.BusinessTypeName = entity.BusinessTypeName;
        tBusinessType.ParentBusinessTypeID = entity.ParentBusinessTypeID;
        tBusinessType.LogIncidents = entity.LogIncidents;
        tBusinessType.LogIncidentsClosed = entity.LogIncidentsClosed;
        tBusinessType.LogIncidentsByDepartment = entity.LogIncidentsByDepartment;
        tBusinessType.AutoApprove = entity.AutoApprove;
        tBusinessType.AutoMailAuditor = entity.AutoMailAuditor;
        tBusinessType.AutoMailAccountMain = entity.AutoMailAccountMain;
        tBusinessType.AutoMailSiteMain = entity.AutoMailSiteMain;
        tBusinessType.AutoMailSiteList = entity.AutoMailSiteList;
        tBusinessType.SiteScheduledNotification = entity.SiteScheduledNotification;
        tBusinessType.AuditIncompleteNotification = entity.AuditIncompleteNotification;
        tBusinessType.Active = entity.Active;
        tBusinessType.LastUpdated = entity.LastUpdated;
        tBusinessType.UpdatedBy = entity.UpdatedBy;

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
                    "Business Type not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, BusinessType entity)
    {
        // Fetch existing tracked entity
        var tBusinessType = await GetByIdAsync(id);

        if(tBusinessType is null)
            return Result<int>.Failure(
                "Business Type not found.",
                 ErrorCodes.NotFound);

        if(tBusinessType.BusinessTypeID != entity.BusinessTypeID)
            return Result<int>.Failure(
                "Business Type ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tBusinessType.BusinessTypeName = entity.BusinessTypeName;
        tBusinessType.ParentBusinessTypeID = entity.ParentBusinessTypeID;
        tBusinessType.LogIncidents = entity.LogIncidents;
        tBusinessType.LogIncidentsClosed = entity.LogIncidentsClosed;
        tBusinessType.LogIncidentsByDepartment = entity.LogIncidentsByDepartment;
        tBusinessType.AutoApprove = entity.AutoApprove;
        tBusinessType.AutoMailAuditor = entity.AutoMailAuditor;
        tBusinessType.AutoMailAccountMain = entity.AutoMailAccountMain;
        tBusinessType.AutoMailSiteMain = entity.AutoMailSiteMain;
        tBusinessType.AutoMailSiteList = entity.AutoMailSiteList;
        tBusinessType.SiteScheduledNotification = entity.SiteScheduledNotification;
        tBusinessType.AuditIncompleteNotification = entity.AuditIncompleteNotification;
        tBusinessType.Active = entity.Active;
        tBusinessType.LastUpdated = entity.LastUpdated;
        tBusinessType.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"Business Type with name '{entity.BusinessTypeName}' successfully updated.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "Business Type not found.",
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
    /// <param name="entity">The affected party entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(BusinessType entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@BusinessTypeID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@ParentBusinessTypeID":
                    tParameter.Value = (object?)entity.ParentBusinessTypeID ?? DBNull.Value;
                    break;

                case "@BusinessType":
                    tParameter.Value = entity.BusinessTypeName;
                    break;

                case "@LogIncidents":
                    tParameter.Value = entity.LogIncidents;
                    break;

                case "@LogIncidentsClosed":
                    tParameter.Value = entity.LogIncidentsClosed;
                    break;

                case "@LogIncidentsByDepartment":
                    tParameter.Value = (object?)entity.LogIncidentsByDepartment ?? DBNull.Value;
                    break;

                case "@AutoApprove":
                    tParameter.Value = entity.AutoApprove;
                    break;

                case "@AutoMailAuditor":
                    tParameter.Value = entity.AutoMailAuditor;
                    break;

                case "@AutoMailAccountMain":
                    tParameter.Value = entity.AutoMailAccountMain;
                    break;

                case "@AutoMailSiteMain":
                    tParameter.Value = entity.AutoMailSiteMain;
                    break;

                case "@AutoMailSiteList":
                    tParameter.Value = entity.AutoMailSiteList;
                    break;

                case "@SiteScheduledNotification":
                    tParameter.Value = entity.SiteScheduledNotification;
                    break;

                case "@AuditIncompleteNotification":
                    tParameter.Value = entity.AuditIncompleteNotification;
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
    /// Generates insert Sql Parameters for a new BusinessType
    /// </summary>
    /// <param name="businessType">BusinessType</param>
    /// <returns>List of SqlParameters</returns>
    [Obsolete("This method is no longer used. The parameters are now dynamically generated and cached using the SqlParameterHelper class.")]
    private List<SqlParameter> GenerateInsertParameter(BusinessType businessType)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@BusinessType", System.Data.SqlDbType.NVarChar, 100) { Direction = System.Data.ParameterDirection.Input, Value = (object?)businessType.BusinessTypeName ?? DBNull.Value },
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.NVarChar, 100) { Direction = System.Data.ParameterDirection.Input, Value = (object?)businessType.UpdatedBy ?? DBNull.Value },
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = businessType.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = businessType.Active},
            new SqlParameter("@BusinessTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.BusinessType.Any(e => e.BusinessTypeID == id);
    }

    private bool Exists(string businessTypeName)
    {
        return mDbContext.BusinessType.Any(e => EF.Functions.Like(e.BusinessTypeName, $"%{businessTypeName}%"));
    }
    #endregion

    #endregion
}

