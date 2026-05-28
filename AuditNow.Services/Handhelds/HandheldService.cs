using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.Handhelds;

public class HandheldService : IEntityService<Handheld>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private static readonly Dictionary<string, SqlParameter[]> mParameterCache = new();
    #endregion

    #region Ctor
    public HandheldService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Handheld entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Handheld.Find(entity.HandheldID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Handheld with ID {entity.HandheldID} does not exist.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.HandheldID != entity.HandheldID)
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

    public async Task<Result<int>> DeleteAsync(Handheld entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Handheld.FindAsync(entity.HandheldID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Handheld with ID {entity.HandheldID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.HandheldID != entity.HandheldID)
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
        return Result<int>.Success(tRowsAffected , $"Handheld with name {entity.HandheldName} has been deactivated.");
    }

    public Handheld? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tHandheld = mDbContext.Handheld.Find(id);

        if(tHandheld is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tHandheld;
    }

    public async Task<Handheld?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tHandheld = await mDbContext.Handheld.FindAsync(id);

        if(tHandheld is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tHandheld;
    }

    public IList<Handheld> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<Handheld> tHandhelds = new();
        foreach(var tId in ids)
        {
            var tHandheld = mDbContext.Handheld.Find(tId);
            if(tHandheld is not null)
                tHandhelds.Add(tHandheld);
        }
        return tHandhelds;
    }

    public async Task<IList<Handheld>> GetAllAsync()
    {
        var tQuery = mDbContext.Handheld
                     .OrderBy(h => h.HandheldID)
                     .ThenBy(h => h.HandheldName);

        var tHandhelds = await tQuery.ToListAsync();

        return tHandhelds;
    }

    public IList<Handheld> GetAll()
    {
        var tQuery = mDbContext.Handheld
                     .OrderBy(h => h.HandheldID)
                     .ThenBy(h => h.HandheldName);

        var tHandhelds = tQuery.ToList();

        return tHandhelds;
    }

    public IPagedList<Handheld> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.Handheld
                     .OrderBy(h => h.HandheldID)
                     .ThenBy(h => h.HandheldName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Handheld ORDER BY HandheldID, HandheldName
         */
        //var tHandhelds = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Handheld WHERE Active = 1 ORDER BY HandheldID, HandheldName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Handheld>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Handheld>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Handheld>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Handheld> tQuery = mDbContext.Handheld
                     .OrderBy(h => h.HandheldID)
                     .ThenBy(h => h.HandheldName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Handheld ORDER BY HandheldID, HandheldName
         */
        //var tHandhelds = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Handheld WHERE Active = 1 ORDER BY HandheldID, HandheldName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Handheld>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Handheld>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Handheld entity)
    {
        // Check for duplicate Handheld Name
        if(entity.HandheldName is not null && Exists(entity.HandheldName))
            return Task.FromResult(Result<int>.Failure(
                $"Handheld with name '{entity.HandheldName}' already exists.",
                ErrorCodes.DuplicateName));

        #region Reference Old Code
        /* Old way of doing it, hardcoding the parameters and their order which is error prone and can get out of sync with the stored procedure
         * Also if the stored procedure changes and we forget to update the code, it can lead to runtime errors that are hard to debug
         * 
         * SQL Executed: EXEC sproc_InsertHandheld @Handheld OUTPUT, @SQLUser, @SQLPassword, @UpdatedBy, @Active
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
        string tInsertSQL = $"EXEC {tProcedureName} @HandheldID OUTPUT, @Handheld, @SQLUser, @SQLPassword, @UpdatedBy, @Active";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@HandheldID");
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

            return Task.FromResult(Result<int>.Success(tEntityId, $"Handheld with name '{entity.HandheldName}' successfully created."));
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

    public async Task<Result<int>> InsertAsync(Handheld entity)
    {
        // Check for duplicate Handheld Name
        if(entity.HandheldName is not null && Exists(entity.HandheldName))
            return Result<int>.Failure(
                $"Handheld with name '{entity.HandheldName}' already exists.",
                ErrorCodes.DuplicateName);

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_InsertHandheld";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName); // GenerateInsertParameter(entity);      
        var  tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @HandheldID OUTPUT, @Handheld, @SQLUser, @SQLPassword, @UpdatedBy, @Active";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tInsertParameters.FirstOrDefault(p => p.ParameterName == "@HandheldID");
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

            return Result<int>.Success(tEntityId, $"Handheld with name '{entity.HandheldName}' successfully created.");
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

    public Task<Result<int>> Update(int id, Handheld entity)
    {
        // Fetch existing entity
        var tHandheld = GetById(id);

        if(tHandheld is null)
            return Task.FromResult(Result<int>.Failure(
                "Handheld not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tHandheld.HandheldID != entity.HandheldID)
            return Task.FromResult(Result<int>.Failure(
                "Handheld ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tHandheld.HandheldName = entity.HandheldName;
        tHandheld.SQLUser = entity.SQLUser;
        tHandheld.SQLPassword = entity.SQLPassword;
        tHandheld.Active = entity.Active;
        tHandheld.LastUpdated = entity.LastUpdated;
        tHandheld.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue, $"Handheld updated {tHandheld.HandheldName} successfully."));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "Handheld not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Handheld entity)
    {
        // Fetch existing tracked entity
        var tHandheld = await GetByIdAsync(id);

        if(tHandheld is null)
            return Result<int>.Failure(
                "Handheld not found.",
                 ErrorCodes.NotFound);

        if(tHandheld.HandheldID != entity.HandheldID)
            return Result<int>.Failure(
                "Handheld ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tHandheld.HandheldName = entity.HandheldName;
        tHandheld.SQLUser = entity.SQLUser;
        tHandheld.SQLPassword = entity.SQLPassword;
        tHandheld.ConfigFile = entity.ConfigFile;
        tHandheld.ConfigTimestamp = entity.ConfigTimestamp;
        tHandheld.Active = entity.Active;
        tHandheld.LastUpdated = entity.LastUpdated;
        tHandheld.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"Handheld updated {tHandheld.HandheldName} successfully.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "Handheld not found.",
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
    private static SqlParameter[] PopulateParameters(Handheld entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@HandheldID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@Handheld":
                    tParameter.Value = entity.HandheldName;
                    break;

                case "@SQLUser":
                    tParameter.Value = (object?)entity.SQLUser ?? DBNull.Value;
                    break;

                case "@SQLPassword":
                    tParameter.Value = (object?)entity.SQLPassword ?? DBNull.Value;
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
    /// Generates insert Sql Parameters for a new Handheld
    /// </summary>
    /// <param name="handheld">Handheld</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Handheld handheld)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@HandheldID", SqlDbType.Int){ Direction = ParameterDirection.Output },
            new SqlParameter("@Handheld", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = handheld.HandheldName},
            new SqlParameter("@SQLUser", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = (object?)handheld.SQLUser ?? DBNull.Value},
            new SqlParameter("@SQLPassword", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = (object?)handheld.SQLPassword ?? DBNull.Value},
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
        return mDbContext.Handheld.Any(e => e.HandheldID == id);
    }

    private bool Exists(string handheldName)
    {
        return mDbContext.Handheld.Any(e => EF.Functions.Like(e.HandheldName, $"%{handheldName}%"));
    }
    #endregion

    #endregion
}