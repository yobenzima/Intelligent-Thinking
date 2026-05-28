using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.Locations;

public class LocationService : IEntityService<Location>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public LocationService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Location entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Location.Find(entity.LocationID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Location with ID {entity.LocationID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.LocationID != entity.LocationID)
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

    public async Task<Result<int>> DeleteAsync(Location entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Location.FindAsync(entity.LocationID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Location with ID {entity.LocationID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.LocationID != entity.LocationID)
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

    public Location? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tLocation = mDbContext.Location.Find(id);

        if(tLocation is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tLocation;
    }

    public async Task<Location?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tLocation = await mDbContext.Location.FindAsync(id);

        if(tLocation is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tLocation;
    }

    public IList<Location> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<Location> tLocations = new();
        foreach(var tId in ids)
        {
            var tLocation = mDbContext.Location.Find(tId);
            if(tLocation is not null)
                tLocations.Add(tLocation);
        }
        return tLocations;
    }

    public async Task<IList<Location>> GetAllAsync()
    {
        var tQuery = mDbContext.Location
                     .OrderBy(l => l.LocationID)
                     .ThenBy(l => l.LocationName);

        var tLocations = await tQuery.ToListAsync();

        return tLocations;
    }

    public IList<Location> GetAll()
    {
        var tQuery = mDbContext.Location
                     .OrderBy(l => l.LocationID)
                     .ThenBy(l => l.LocationName);

        var tLocations = tQuery.ToList();

        return tLocations;
    }

    public IPagedList<Location> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.Location
                     .OrderBy(l => l.LocationID)
                     .ThenBy(l => l.LocationName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Location ORDER BY LocationID, LocationName
         */
        //var tLocations = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Location WHERE Active = 1 ORDER BY LocationID, LocationName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Location>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Location>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Location>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Location> tQuery = mDbContext.Location
                     .OrderBy(l => l.LocationID)
                     .ThenBy(l => l.LocationName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Location ORDER BY LocationID, LocationName
         */
        //var tLocations = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Location WHERE Active = 1 ORDER BY LocationID, LocationName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Location>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Location>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Location entity)
    {
        // Check for duplicate Location Name
        if(entity.LocationName is not null && Exists(entity.LocationName))
            return Task.FromResult(Result<int>.Failure(
                $"Location with name '{entity.LocationName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_LocationInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            // After execution, retrieve the output parameter value
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@LocationID");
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

    public async Task<Result<int>> InsertAsync(Location entity)
    {
        // Check for duplicate Location Name
        if(entity.LocationName is not null && Exists(entity.LocationName))
            return Result<int>.Failure(
                $"Location with name '{entity.LocationName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_LocationInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            // After execution, retrieve the output parameter value
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@LocationID");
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

    public Task<Result<int>> Update(int id, Location entity)
    {
        // Fetch existing entity
        var tLocation = GetById(id);

        if(tLocation is null)
            return Task.FromResult(Result<int>.Failure(
                "Location not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tLocation.LocationID != entity.LocationID)
            return Task.FromResult(Result<int>.Failure(
                "Location ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tLocation.LocationName = entity.LocationName;
        tLocation.SiteID = entity.SiteID;
        tLocation.ParentLocationId = entity.ParentLocationId;
        tLocation.OrderBy = entity.OrderBy;
        tLocation.Active = entity.Active;
        tLocation.LastUpdated = entity.LastUpdated;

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
                    "Location not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Location entity)
    {
        // Fetch existing tracked entity
        var tLocation = await GetByIdAsync(id);

        if(tLocation is null)
            return Result<int>.Failure(
                "Location not found.",
                 ErrorCodes.NotFound);

        if(tLocation.LocationID != entity.LocationID)
            return Result<int>.Failure(
                "Location ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tLocation.LocationName = entity.LocationName;
        tLocation.SiteID = entity.SiteID;
        tLocation.ParentLocationId = entity.ParentLocationId;
        tLocation.OrderBy = entity.OrderBy;
        tLocation.Active = entity.Active;
        tLocation.LastUpdated = entity.LastUpdated;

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
                    "Location not found.",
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
    /// Generates insert Sql Parameters for a new Location
    /// </summary>
    /// <param name="entity">Location</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Location entity)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@LocationName", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = entity.LocationName},
            new SqlParameter("@SiteID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = entity.SiteID},
            new SqlParameter("@ParentLocationID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = entity.ParentLocationId ?? (object)DBNull.Value},
            new SqlParameter("@OrderBy", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = entity.OrderBy ?? (object)DBNull.Value},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = entity.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = entity.Active},
            new SqlParameter("@LocationID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.Location.Any(e => e.LocationID == id);
    }

    private bool Exists(string locationName)
    {
        return mDbContext.Location.Any(e => EF.Functions.Like(e.LocationName, $"%{locationName}%"));
    }
    #endregion


    #endregion
}