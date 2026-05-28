using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.Incidents;

public class IncidentTypeService : IEntityService<IncidentType>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public IncidentTypeService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(IncidentType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.IncidentType.Find(entity.IncidentTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Incident Type with ID {entity.IncidentTypeID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.IncidentTypeID != entity.IncidentTypeID)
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

    public async Task<Result<int>> DeleteAsync(IncidentType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.IncidentType.FindAsync(entity.IncidentTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Incident Type with ID {entity.IncidentTypeID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.IncidentTypeID != entity.IncidentTypeID)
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

    public IncidentType? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tIncidentType = mDbContext.IncidentType.Find(id);

        if(tIncidentType is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tIncidentType;
    }

    public async Task<IncidentType?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tIncidentType = await mDbContext.IncidentType.FindAsync(id);

        if(tIncidentType is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tIncidentType;
    }

    public IList<IncidentType> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<IncidentType> tIncidentTypes = new();
        foreach(var tId in ids)
        {
            var tIncidentType = mDbContext.IncidentType.Find(tId);
            if(tIncidentType is not null)
                tIncidentTypes.Add(tIncidentType);
        }
        return tIncidentTypes;
    }

    public async Task<IList<IncidentType>> GetAllAsync()
    {
        var tQuery = mDbContext.IncidentType
                     .OrderBy(it => it.IncidentTypeID)
                     .ThenBy(it => it.IncidentTypeName);

        var tIncidentTypes = await tQuery.ToListAsync();

        return tIncidentTypes;
    }

    public IList<IncidentType> GetAll()
    {
        var tQuery = mDbContext.IncidentType
                     .OrderBy(it => it.IncidentTypeID)
                     .ThenBy(it => it.IncidentTypeName);

        var tIncidentTypes = tQuery.ToList();

        return tIncidentTypes;
    }

    public IPagedList<IncidentType> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.IncidentType
                     .OrderBy(it => it.IncidentTypeID)
                     .ThenBy(it => it.IncidentTypeName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM IncidentType ORDER BY IncidentTypeID, IncidentTypeName
         */
        //var tIncidentTypes = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM IncidentType WHERE Active = 1 ORDER BY IncidentTypeID, IncidentTypeName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<IncidentType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<IncidentType>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<IncidentType>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<IncidentType> tQuery = mDbContext.IncidentType
                     .OrderBy(it => it.IncidentTypeID)
                     .ThenBy(it => it.IncidentTypeName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM IncidentType ORDER BY IncidentTypeID, IncidentTypeName
         */
        //var tIncidentTypes = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM IncidentType WHERE Active = 1 ORDER BY IncidentTypeID, IncidentTypeName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<IncidentType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<IncidentType>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(IncidentType entity)
    {
        // Check for duplicate Incident Type Name
        if(entity.IncidentTypeName is not null && Exists(entity.IncidentTypeName))
            return Task.FromResult(Result<int>.Failure(
                $"Incident Type with name '{entity.IncidentTypeName}' already exists.",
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
        string tInsertSQL = $"EXEC sp_InsertIncidentType {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@IncidentTypeID");
            // If the output parameter is found and has a value, use it as the entity ID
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

    public async Task<Result<int>> InsertAsync(IncidentType entity)
    {
        // Check for duplicate Incident Type Name
        if(entity.IncidentTypeName is not null && Exists(entity.IncidentTypeName))
            return Result<int>.Failure(
                $"Incident Type with name '{entity.IncidentTypeName}' already exists.",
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

        string tInsertSQL = $"EXEC sp_InsertIncidentType {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@IncidentTypeID");
            // If the output parameter is found and has a value, use it as the entity ID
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

    public Task<Result<int>> Update(int id, IncidentType entity)
    {
        // Fetch existing entity
        var tIncidentType = GetById(id);

        if(tIncidentType is null)
            return Task.FromResult(Result<int>.Failure(
                "Incident Type not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tIncidentType.IncidentTypeID != entity.IncidentTypeID)
            return Task.FromResult(Result<int>.Failure(
                "Incident Type ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tIncidentType.IncidentTypeName = entity.IncidentTypeName;
        tIncidentType.Description = entity.Description;
        tIncidentType.ManageNowIncidentSource = entity.ManageNowIncidentSource;
        tIncidentType.Active = entity.Active;
        tIncidentType.LastUpdated = entity.LastUpdated;
        tIncidentType.UpdatedBy = entity.UpdatedBy;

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
                    "Incident Type not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, IncidentType entity)
    {
        // Fetch existing tracked entity
        var tIncidentType = await GetByIdAsync(id);

        if(tIncidentType is null)
            return Result<int>.Failure(
                "Incident Type not found.",
                 ErrorCodes.NotFound);

        if(tIncidentType.IncidentTypeID != entity.IncidentTypeID)
            return Result<int>.Failure(
                "Incident Type ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tIncidentType.IncidentTypeName = entity.IncidentTypeName;
        tIncidentType.Description = entity.Description;
        tIncidentType.ManageNowIncidentSource = entity.ManageNowIncidentSource;
        tIncidentType.Active = entity.Active;
        tIncidentType.LastUpdated = entity.LastUpdated;
        tIncidentType.UpdatedBy = entity.UpdatedBy;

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
                    "Incident Type not found.",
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
    /// Generates insert Sql Parameters for a new IncidentType
    /// </summary>
    /// <param name="incidentType">IncidentType</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(IncidentType incidentType)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@IncidentType", System.Data.SqlDbType.NVarChar, 200) { Value = (object?)incidentType.IncidentTypeName ?? DBNull.Value },
            new SqlParameter("@Description", System.Data.SqlDbType.NVarChar, -1) { Value = (object?)incidentType.Description ?? DBNull.Value },
            new SqlParameter("@ManageNowIncidentSource", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incidentType.ManageNowIncidentSource},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.NVarChar, 100) { Value = (object?)incidentType.UpdatedBy ?? DBNull.Value },
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = incidentType.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incidentType.Active},
            new SqlParameter("@IncidentTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.IncidentType.Any(e => e.IncidentTypeID == id);
    }

    private bool Exists(string incidentTypeName)
    {
        return mDbContext.IncidentType.Any(e => EF.Functions.Like(e.IncidentTypeName, $"%{incidentTypeName}%"));
    }
    #endregion

    #endregion
}
