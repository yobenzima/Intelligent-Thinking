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

public class IncidentSourceService : IEntityService<IncidentSource>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public IncidentSourceService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(IncidentSource entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.IncidentSource.Find(entity.IncidentSourceID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Incident Source with ID {entity.IncidentSourceID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.IncidentSourceID != entity.IncidentSourceID)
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

    public async Task<Result<int>> DeleteAsync(IncidentSource entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.IncidentSource.FindAsync(entity.IncidentSourceID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Incident Source with ID {entity.IncidentSourceID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.IncidentSourceID != entity.IncidentSourceID)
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

    public IncidentSource? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tIncidentSource = mDbContext.IncidentSource.Find(id);

        if(tIncidentSource is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tIncidentSource;
    }

    public async Task<IncidentSource?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tIncidentSource = await mDbContext.IncidentSource.FindAsync(id);

        if(tIncidentSource is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tIncidentSource;
    }

    public IList<IncidentSource> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<IncidentSource> tIncidentSources = new();
        foreach(var tId in ids)
        {
            var tIncidentSource = mDbContext.IncidentSource.Find(tId);
            if(tIncidentSource is not null)
                tIncidentSources.Add(tIncidentSource);
        }
        return tIncidentSources;
    }

    public async Task<IList<IncidentSource>> GetAllAsync()
    {
        var tQuery = mDbContext.IncidentSource
                     .OrderBy(isc => isc.IncidentSourceID)
                     .ThenBy(isc => isc.IncidentSourceName);

        var tIncidentSources = await tQuery.ToListAsync();

        return tIncidentSources;
    }

    public IList<IncidentSource> GetAll()
    {
        var tQuery = mDbContext.IncidentSource
                     .OrderBy(isc => isc.IncidentSourceID)
                     .ThenBy(isc => isc.IncidentSourceName);

        var tIncidentSources = tQuery.ToList();

        return tIncidentSources;
    }

    public IPagedList<IncidentSource> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.IncidentSource
                     .OrderBy(isc => isc.IncidentSourceID)
                     .ThenBy(isc => isc.IncidentSourceName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM IncidentSource ORDER BY IncidentSourceID, IncidentSourceName
         */
        //var tIncidentSources = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM IncidentSource WHERE Active = 1 ORDER BY IncidentSourceID, IncidentSourceName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<IncidentSource>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<IncidentSource>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<IncidentSource>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<IncidentSource> tQuery = mDbContext.IncidentSource
                     .OrderBy(isc => isc.IncidentSourceID)
                     .ThenBy(isc => isc.IncidentSourceName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM IncidentSource ORDER BY IncidentSourceID, IncidentSourceName
         */
        //var tIncidentSources = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM IncidentSource WHERE Active = 1 ORDER BY IncidentSourceID, IncidentSourceName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<IncidentSource>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<IncidentSource>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(IncidentSource entity)
    {
        // Check for duplicate Incident Source Name
        if(entity.IncidentSourceName is not null && Exists(entity.IncidentSourceName))
            return Task.FromResult(Result<int>.Failure(
                $"Incident Source with name '{entity.IncidentSourceName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_IncidentSourceInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@IncidentSourceID");
            // If the stored procedure sets the output parameter, it will be available in tEntityIdParam.Value after execution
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

    public async Task<Result<int>> InsertAsync(IncidentSource entity)
    {
        // Check for duplicate Incident Source Name
        if(entity.IncidentSourceName is not null && Exists(entity.IncidentSourceName))
            return Result<int>.Failure(
                $"Incident Source with name '{entity.IncidentSourceName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_IncidentSourceInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@IncidentSourceID");
            // If the stored procedure sets the output parameter, it will be available in tEntityIdParam.Value after execution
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

    public Task<Result<int>> Update(int id, IncidentSource entity)
    {
        // Fetch existing entity
        var tIncidentSource = GetById(id);

        if(tIncidentSource is null)
            return Task.FromResult(Result<int>.Failure(
                "Incident Source not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tIncidentSource.IncidentSourceID != entity.IncidentSourceID)
            return Task.FromResult(Result<int>.Failure(
                "Incident Source ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tIncidentSource.IncidentSourceName = entity.IncidentSourceName;
        tIncidentSource.Comments = entity.Comments;
        tIncidentSource.ManageNowIncidentSource = entity.ManageNowIncidentSource;
        tIncidentSource.Active = entity.Active;
        tIncidentSource.LastUpdated = entity.LastUpdated;
        tIncidentSource.UpdatedBy = entity.UpdatedBy;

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
                    "Incident Source not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, IncidentSource entity)
    {
        // Fetch existing tracked entity
        var tIncidentSource = await GetByIdAsync(id);

        if(tIncidentSource is null)
            return Result<int>.Failure(
                "Incident Source not found.",
                 ErrorCodes.NotFound);

        if(tIncidentSource.IncidentSourceID != entity.IncidentSourceID)
            return Result<int>.Failure(
                "Incident Source ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tIncidentSource.IncidentSourceName = entity.IncidentSourceName;
        tIncidentSource.Comments = entity.Comments;
        tIncidentSource.ManageNowIncidentSource = entity.ManageNowIncidentSource;
        tIncidentSource.Active = entity.Active;
        tIncidentSource.LastUpdated = entity.LastUpdated;
        tIncidentSource.UpdatedBy = entity.UpdatedBy;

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
                    "Incident Source not found.",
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
    /// Generates insert Sql Parameters for a new Incident Source
    /// </summary>
    /// <param name="incidentSource">Incident Source</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(IncidentSource incidentSource)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@IncidentSource", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = incidentSource.IncidentSourceName},
            new SqlParameter("@Comments", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = incidentSource.Comments ?? (object)DBNull.Value},
            new SqlParameter("@ManageNowIncidentSource", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incidentSource.ManageNowIncidentSource ?? (object)DBNull.Value},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = incidentSource.UpdatedBy},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = incidentSource.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incidentSource.Active},
            new SqlParameter("@IncidentSourceID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.IncidentSource.Any(e => e.IncidentSourceID == id);
    }

    private bool Exists(string incidentSourceName)
    {
        return mDbContext.IncidentSource.Any(e => EF.Functions.Like(e.IncidentSourceName, $"%{incidentSourceName}%"));
    }
    #endregion

    #endregion
}
