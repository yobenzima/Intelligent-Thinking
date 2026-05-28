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

namespace AuditNow.Services.Risks;

public class RiskPriorityTypeService : IEntityService<RiskPriorityType>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public RiskPriorityTypeService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(RiskPriorityType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.RiskPriorityType.Find(entity.RiskPriorityTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Risk Priority Type with ID {entity.RiskPriorityTypeID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.RiskPriorityTypeID != entity.RiskPriorityTypeID)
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

    public async Task<Result<int>> DeleteAsync(RiskPriorityType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.RiskPriorityType.FindAsync(entity.RiskPriorityTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Risk Priority Type with ID {entity.RiskPriorityTypeID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.RiskPriorityTypeID != entity.RiskPriorityTypeID)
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

    public RiskPriorityType? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tRiskPriorityType = mDbContext.RiskPriorityType.Find(id);

        if(tRiskPriorityType is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tRiskPriorityType;
    }

    public async Task<RiskPriorityType?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tRiskPriorityType = await mDbContext.RiskPriorityType.FindAsync(id);

        if(tRiskPriorityType is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tRiskPriorityType;
    }

    public IList<RiskPriorityType> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<RiskPriorityType> tRiskPriorityTypes = new();
        foreach(var tId in ids)
        {
            var tRiskPriorityType = mDbContext.RiskPriorityType.Find(tId);
            if(tRiskPriorityType is not null)
                tRiskPriorityTypes.Add(tRiskPriorityType);
        }
        return tRiskPriorityTypes;
    }

    public async Task<IList<RiskPriorityType>> GetAllAsync()
    {
        var tQuery = mDbContext.RiskPriorityType
                     .OrderBy(rpt => rpt.RiskPriorityTypeID)
                     .ThenBy(rpt => rpt.RiskPriority);

        var tRiskPriorityTypes = await tQuery.ToListAsync();

        return tRiskPriorityTypes;
    }

    public IList<RiskPriorityType> GetAll()
    {
        var tQuery = mDbContext.RiskPriorityType
                     .OrderBy(rpt => rpt.RiskPriorityTypeID)
                     .ThenBy(rpt => rpt.RiskPriority);

        var tRiskPriorityTypes = tQuery.ToList();

        return tRiskPriorityTypes;
    }

    public IPagedList<RiskPriorityType> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.RiskPriorityType
                     .OrderBy(rpt => rpt.RiskPriorityTypeID)
                     .ThenBy(rpt => rpt.RiskPriority);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM RiskPriorityType ORDER BY RiskPriorityTypeID, RiskPriority
         */
        //var tRiskPriorityTypes = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM RiskPriorityType WHERE Active = 1 ORDER BY RiskPriorityTypeID, RiskPriority
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<RiskPriorityType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<RiskPriorityType>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<RiskPriorityType>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<RiskPriorityType> tQuery = mDbContext.RiskPriorityType
                     .OrderBy(rpt => rpt.RiskPriorityTypeID)
                     .ThenBy(rpt => rpt.RiskPriority);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM RiskPriorityType ORDER BY RiskPriorityTypeID, RiskPriority
         */
        //var tRiskPriorityTypes = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM RiskPriorityType WHERE Active = 1 ORDER BY RiskPriorityTypeID, RiskPriority
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<RiskPriorityType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<RiskPriorityType>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(RiskPriorityType entity)
    {
        // Check for duplicate Risk Priority
        if(entity.RiskPriority is not null && Exists(entity.RiskPriority))
            return Task.FromResult(Result<int>.Failure(
                $"Risk Priority with name '{entity.RiskPriority}' already exists.",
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
        string tInsertSQL = $"EXEC sp_InsertRiskPriorityType {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
           int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@RiskPriorityTypeID");
            // Check if output parameter exists and has a value, then assign it to tEntityId
            if(tEntityIdParam != null && tEntityIdParam.Value != DBNull.Value)
                tEntityId = (int)tEntityIdParam.Value;

            // Check if insert was successful
            if(tEntityId <= 0)
                return Task.FromResult(Result<int>.Failure(
                    "Insert failed. No ID returned from database.",
                     ErrorCodes.InsertFailed));

            if(tEntityId > 0)
                mEventPublisher?.EntityInserted(entity);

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

    public async Task<Result<int>> InsertAsync(RiskPriorityType entity)
    {
        // Check for duplicate Risk Priority
        if(entity.RiskPriority is not null && Exists(entity.RiskPriority))
            return Result<int>.Failure(
                $"Risk Priority with name '{entity.RiskPriority}' already exists.",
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
        string tInsertSQL = $"EXEC sp_InsertRiskPriorityType {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@RiskPriorityTypeID");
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

    public Task<Result<int>> Update(int id, RiskPriorityType entity)
    {
        // Fetch existing entity
        var tRiskPriorityType = GetById(id);

        if(tRiskPriorityType is null)
            return Task.FromResult(Result<int>.Failure(
                "Risk Priority Type not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tRiskPriorityType.RiskPriorityTypeID != entity.RiskPriorityTypeID)
            return Task.FromResult(Result<int>.Failure(
                "Risk Priority Type ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tRiskPriorityType.RiskPriority = entity.RiskPriority;
        tRiskPriorityType.Description = entity.Description;
        tRiskPriorityType.Active = entity.Active;
        tRiskPriorityType.UpdatedBy = entity.UpdatedBy;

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
                    "Risk Priority Type not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, RiskPriorityType entity)
    {
        // Fetch existing tracked entity
        var tRiskPriorityType = await GetByIdAsync(id);

        if(tRiskPriorityType is null)
            return Result<int>.Failure(
                "Risk Priority Type not found.",
                 ErrorCodes.NotFound);

        if(tRiskPriorityType.RiskPriorityTypeID != entity.RiskPriorityTypeID)
            return Result<int>.Failure(
                "Risk Priority Type ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tRiskPriorityType.RiskPriority = entity.RiskPriority;
        tRiskPriorityType.Description = entity.Description;
        tRiskPriorityType.Active = entity.Active;
        tRiskPriorityType.UpdatedBy = entity.UpdatedBy;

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
                    "Risk Priority Type not found.",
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
    /// Generates insert Sql Parameters for a new Risk Priority Type
    /// </summary>
    /// <param name="riskPriorityType">Risk Priority Type</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(RiskPriorityType riskPriorityType)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@RiskPriority", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = riskPriorityType.RiskPriority},
            new SqlParameter("@Description", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = riskPriorityType.Description},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = riskPriorityType.UpdatedBy},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = riskPriorityType.Active},
            new SqlParameter("@RiskPriorityTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.RiskPriorityType.Any(e => e.RiskPriorityTypeID == id);
    }
    
    private bool Exists(string riskPriority)
    {
        return mDbContext.RiskPriorityType.Any(e => EF.Functions.Like(e.RiskPriority, $"%{riskPriority}%"));
    }

    #endregion

    #endregion
}
