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

public class RiskService : IEntityService<Risk>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public RiskService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Risk entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Risk.Find(entity.RiskID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Risk with ID {entity.RiskID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.RiskID != entity.RiskID)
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

    public async Task<Result<int>> DeleteAsync(Risk entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Risk.FindAsync(entity.RiskID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Risk with ID {entity.RiskID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.RiskID != entity.RiskID)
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

    public Risk? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tRisk = mDbContext.Risk.Find(id);

        if(tRisk is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tRisk;
    }

    public async Task<Risk?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tRisk = await mDbContext.Risk.FindAsync(id);

        if(tRisk is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tRisk;
    }

    public IList<Risk> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<Risk> tRisks = new();
        foreach(var tId in ids)
        {
            var tRisk = mDbContext.Risk.Find(tId);
            if(tRisk is not null)
                tRisks.Add(tRisk);
        }
        return tRisks;
    }

    public async Task<IList<Risk>> GetAllAsync()
    {
        var tQuery = mDbContext.Risk
                     .OrderBy(r => r.RiskID)
                     .ThenBy(r => r.RiskName);

        var tRisks = await tQuery.ToListAsync();

        return tRisks;
    }

    public IList<Risk> GetAll()
    {
        var tQuery = mDbContext.Risk
                     .OrderBy(r => r.RiskID)
                     .ThenBy(r => r.RiskName);

        var tRisks = tQuery.ToList();

        return tRisks;
    }

    public IPagedList<Risk> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.Risk
                     .OrderBy(r => r.RiskID)
                     .ThenBy(r => r.RiskName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Risk ORDER BY RiskID, RiskName
         */
        //var tRisks = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Risk WHERE Active = 1 ORDER BY RiskID, RiskName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Risk>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Risk>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Risk>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Risk> tQuery = mDbContext.Risk
                     .OrderBy(r => r.RiskID)
                     .ThenBy(r => r.RiskName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Risk ORDER BY RiskID, RiskName
         */
        //var tRisks = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Risk WHERE Active = 1 ORDER BY RiskID, RiskName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Risk>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Risk>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Risk entity)
    {
        // Check for duplicate Account Group Name
        if(entity.RiskName is not null && Exists(entity.RiskName))
            return Task.FromResult(Result<int>.Failure(
                $"Risk with name '{entity.RiskName}' already exists.",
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
        string tInsertSQL = $"EXEC sp_InsertRisk {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@RiskID");
            // Check if the output parameter exists and has a value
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

    public async Task<Result<int>> InsertAsync(Risk entity)
    {
        // Check for duplicate Account Group Name
        if(entity.RiskName is not null && Exists(entity.RiskName))
            return Result<int>.Failure(
                $"Risk with name '{entity.RiskName}' already exists.",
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
        string tInsertSQL = $"EXEC sp_InsertRisk {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@RiskID");
            // Check if the output parameter exists and has a value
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

    public Task<Result<int>> Update(int id, Risk entity)
    {
        // Fetch existing entity
        var tRisk = GetById(id);

        if(tRisk is null)
            return Task.FromResult(Result<int>.Failure(
                "Risk not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tRisk.RiskID != entity.RiskID)
            return Task.FromResult(Result<int>.Failure(
                "Risk ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tRisk.RiskName = entity.RiskName;
        tRisk.Description = entity.Description;
        tRisk.RiskPriorityTypeID = entity.RiskPriorityTypeID;
        tRisk.OrderBy = entity.OrderBy;
        tRisk.Active = entity.Active;
        tRisk.UpdatedBy = entity.UpdatedBy;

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
                    "Risk not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Risk entity)
    {
        // Fetch existing tracked entity
        var tRisk = await GetByIdAsync(id);

        if(tRisk is null)
            return Result<int>.Failure(
                "Risk not found.",
                 ErrorCodes.NotFound);

        if(tRisk.RiskID != entity.RiskID)
            return Result<int>.Failure(
                "Risk ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tRisk.RiskName = entity.RiskName;
        tRisk.Description = entity.Description;
        tRisk.RiskPriorityTypeID = entity.RiskPriorityTypeID;
        tRisk.OrderBy = entity.OrderBy;
        tRisk.Active = entity.Active;
        tRisk.UpdatedBy = entity.UpdatedBy;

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
                    "Risk not found.",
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
    /// Generates insert Sql Parameters for a new Risk
    /// </summary>
    /// <param name="risk">Risk</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Risk risk)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@Risk", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = risk.RiskName},
            new SqlParameter("@Description", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = risk.Description},
            new SqlParameter("@RiskPriorityTypeID", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = risk.RiskPriorityTypeID},
            new SqlParameter("@OrderBy", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = risk.OrderBy},
            new SqlParameter("@UpdatedBy", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = risk.UpdatedBy},
            new SqlParameter("@IsActive", SqlDbType.Bit){ Direction = ParameterDirection.Input, Value = risk.Active},
            new SqlParameter("@RiskID", SqlDbType.Int){ Direction = ParameterDirection.Output }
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
        return mDbContext.Risk.Any(e => e.RiskID == id);
    }

    private bool Exists(string riskName)
    {
        return mDbContext.Risk.Any(e => EF.Functions.Like(e.RiskName, $"%{riskName}%"));
    }
    #endregion

    #endregion
}
