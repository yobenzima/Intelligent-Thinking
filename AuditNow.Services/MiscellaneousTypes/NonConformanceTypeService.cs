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

namespace AuditNow.Services.MiscellaneousTypes;

public class NonConformanceTypeService : IEntityService<NonConformanceType>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public NonConformanceTypeService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(NonConformanceType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.NonConformanceType.Find(entity.NonConformanceTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Non Conformance Type with ID {entity.NonConformanceTypeID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.NonConformanceTypeID != entity.NonConformanceTypeID)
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

    public async Task<Result<int>> DeleteAsync(NonConformanceType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.NonConformanceType.FindAsync(entity.NonConformanceTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Non Conformance Type with ID {entity.NonConformanceTypeID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.NonConformanceTypeID != entity.NonConformanceTypeID)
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

    public NonConformanceType? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tNonConformanceType = mDbContext.NonConformanceType.Find(id);

        if(tNonConformanceType is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tNonConformanceType;
    }

    public async Task<NonConformanceType?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tNonConformanceType = await mDbContext.NonConformanceType.FindAsync(id);

        if(tNonConformanceType is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tNonConformanceType;
    }

    public IList<NonConformanceType> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<NonConformanceType> tNonConformanceTypes = new();
        foreach(var tId in ids)
        {
            var tNonConformanceType = mDbContext.NonConformanceType.Find(tId);
            if(tNonConformanceType is not null)
                tNonConformanceTypes.Add(tNonConformanceType);
        }
        return tNonConformanceTypes;
    }

    public async Task<IList<NonConformanceType>> GetAllAsync()
    {
        var tQuery = mDbContext.NonConformanceType
                     .OrderBy(nct => nct.NonConformanceTypeID)
                     .ThenBy(nct => nct.NonConformanceTypeName);

        var tNonConformanceTypes = await tQuery.ToListAsync();

        return tNonConformanceTypes;
    }

    public IList<NonConformanceType> GetAll()
    {
        var tQuery = mDbContext.NonConformanceType
                     .OrderBy(nct => nct.NonConformanceTypeID)
                     .ThenBy(nct => nct.NonConformanceTypeName);

        var tNonConformanceTypes = tQuery.ToList();

        return tNonConformanceTypes;
    }

    public IPagedList<NonConformanceType> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.NonConformanceType
                     .OrderBy(nct => nct.NonConformanceTypeID)
                     .ThenBy(nct => nct.NonConformanceTypeName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM NonConformanceType ORDER BY NonConformanceTypeID, NonConformanceTypeName
         */
        //var tNonConformanceTypes = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM NonConformanceType WHERE Active = 1 ORDER BY NonConformanceTypeID, NonConformanceTypeName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<NonConformanceType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<NonConformanceType>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<NonConformanceType>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<NonConformanceType> tQuery = mDbContext.NonConformanceType
                     .OrderBy(nct => nct.NonConformanceTypeID)
                     .ThenBy(nct => nct.NonConformanceTypeName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM NonConformanceType ORDER BY NonConformanceTypeID, NonConformanceTypeName
         */
        //var tNonConformanceTypes = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM NonConformanceType WHERE Active = 1 ORDER BY NonConformanceTypeID, NonConformanceTypeName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<NonConformanceType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<NonConformanceType>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(NonConformanceType entity)
    {
        // Check for duplicate Non Conformance Type Name
        if(entity.NonConformanceTypeName is not null && Exists(entity.NonConformanceTypeName))
            return Task.FromResult(Result<int>.Failure(
                $"Non Conformance Type with name '{entity.NonConformanceTypeName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_NonConformanceTypeInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@NonConformanceTypeID");
            // If the stored procedure has output parameter, get the value from it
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

    public async Task<Result<int>> InsertAsync(NonConformanceType entity)
    {
        // Check for duplicate Non Conformance Type Name
        if(entity.NonConformanceTypeName is not null && Exists(entity.NonConformanceTypeName))
            return Result<int>.Failure(
                $"Non Conformance Type with name '{entity.NonConformanceTypeName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_NonConformanceTypeInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@NonConformanceTypeID");
            // If the stored procedure has output parameter, get the value from it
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

    public Task<Result<int>> Update(int id, NonConformanceType entity)
    {
        // Fetch existing entity
        var tNonConformanceType = GetById(id);

        if(tNonConformanceType is null)
            return Task.FromResult(Result<int>.Failure(
                "Non Conformance Type not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tNonConformanceType.NonConformanceTypeID != entity.NonConformanceTypeID)
            return Task.FromResult(Result<int>.Failure(
                "Non Conformance Type ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tNonConformanceType.NonConformanceTypeName = entity.NonConformanceTypeName;
        tNonConformanceType.DefaultPercentageMarkDown = entity.DefaultPercentageMarkDown;
        tNonConformanceType.NonConAbbreviation = entity.NonConAbbreviation;
        tNonConformanceType.Description = entity.Description;
        tNonConformanceType.RequiresMarkDown = entity.RequiresMarkDown;
        tNonConformanceType.Active = entity.Active;
        tNonConformanceType.LastUpdated = entity.LastUpdated;
        tNonConformanceType.UpdatedBy = entity.UpdatedBy;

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
                    "Non Conformance Type not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, NonConformanceType entity)
    {
        // Fetch existing tracked entity
        var tNonConformanceType = await GetByIdAsync(id);

        if(tNonConformanceType is null)
            return Result<int>.Failure(
                "Non Conformance Type not found.",
                 ErrorCodes.NotFound);

        if(tNonConformanceType.NonConformanceTypeID != entity.NonConformanceTypeID)
            return Result<int>.Failure(
                "Non Conformance Type ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tNonConformanceType.NonConformanceTypeName = entity.NonConformanceTypeName;
        tNonConformanceType.DefaultPercentageMarkDown = entity.DefaultPercentageMarkDown;
        tNonConformanceType.NonConAbbreviation = entity.NonConAbbreviation;
        tNonConformanceType.Description = entity.Description;
        tNonConformanceType.RequiresMarkDown = entity.RequiresMarkDown;
        tNonConformanceType.Active = entity.Active;
        tNonConformanceType.LastUpdated = entity.LastUpdated;
        tNonConformanceType.UpdatedBy = entity.UpdatedBy;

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
                    "Non Conformance Type not found.",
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
    /// Generates insert Sql Parameters for a new NonConformanceType
    /// </summary>
    /// <param name="entity">NonConformanceType</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(NonConformanceType entity)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@NonConformanceTypeName", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = entity.NonConformanceTypeName},
            new SqlParameter("@DefaultPercentageMarkDown", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)entity.DefaultPercentageMarkDown ?? DBNull.Value},
            new SqlParameter("@NonConAbbreviation", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = (object?)entity.NonConAbbreviation ?? DBNull.Value},
            new SqlParameter("@Description", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = (object?)entity.Description ?? DBNull.Value},
            new SqlParameter("@RequiresMarkDown", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)entity.RequiresMarkDown ?? DBNull.Value},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = (object?)entity.UpdatedBy ?? DBNull.Value},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = entity.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = entity.Active},
            new SqlParameter("@NonConformanceTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.NonConformanceType.Any(e => e.NonConformanceTypeID == id);
    }

    private bool Exists(string nonConformanceType)
    {
        return mDbContext.NonConformanceType.Any(e => EF.Functions.Like(e.NonConformanceTypeName, $"%{nonConformanceType}%"));
    }
    #endregion

    #endregion
}