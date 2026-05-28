using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.MergeFields;

public class MergeFieldService : IEntityService<MergeField>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private static readonly Dictionary<string, SqlParameter[]> mParameterCache = new();
    #endregion

    #region Ctor
    public MergeFieldService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(MergeField entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.MergeField.Find(entity.MergeFieldID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"MergeField with ID {entity.MergeFieldID} does not exist.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.MergeFieldID != entity.MergeFieldID)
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

    public async Task<Result<int>> DeleteAsync(MergeField entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.MergeField.FindAsync(entity.MergeFieldID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"MergeField with ID {entity.MergeFieldID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.MergeFieldID != entity.MergeFieldID)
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
        return Result<int>.Success(tRowsAffected, $"MergeField with name {entity.MergeFieldName} has been deactivated.");
    }

    public MergeField? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tMergeField = mDbContext.MergeField.Find(id);

        if(tMergeField is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tMergeField;
    }

    public async Task<MergeField?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tMergeField = await mDbContext.MergeField.FindAsync(id);

        if(tMergeField is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tMergeField;
    }

    public IList<MergeField> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<MergeField> tMergeFields = new();
        foreach(var tId in ids)
        {
            var tMergeField = mDbContext.MergeField.Find(tId);
            if(tMergeField is not null)
                tMergeFields.Add(tMergeField);
        }
        return tMergeFields;
    }

    public async Task<IList<MergeField>> GetAllAsync()
    {
        var tQuery = mDbContext.MergeField
                     .OrderBy(h => h.MergeFieldID)
                     .ThenBy(h => h.MergeFieldName);

        var tMergeFields = await tQuery.ToListAsync();

        return tMergeFields;
    }

    public IList<MergeField> GetAll()
    {
        var tQuery = mDbContext.MergeField
                     .OrderBy(h => h.MergeFieldID)
                     .ThenBy(h => h.MergeFieldName);

        var tMergeFields = tQuery.ToList();

        return tMergeFields;
    }

    public IPagedList<MergeField> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.MergeField
                     .OrderBy(h => h.MergeFieldID)
                     .ThenBy(h => h.MergeFieldName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM MergeField ORDER BY MergeFieldID, MergeFieldName
         */
        //var tMergeFields = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM MergeField WHERE Active = 1 ORDER BY MergeFieldID, MergeFieldName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<MergeField>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<MergeField>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<MergeField>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<MergeField> tQuery = mDbContext.MergeField
                     .OrderBy(h => h.MergeFieldID)
                     .ThenBy(h => h.MergeFieldName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM MergeField ORDER BY MergeFieldID, MergeFieldName
         */
        //var tMergeFields = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM MergeField WHERE Active = 1 ORDER BY MergeFieldID, MergeFieldName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<MergeField>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<MergeField>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(MergeField entity)
    {
        // Check for duplicate MergeField Name
        if(entity.MergeFieldName is not null && Exists(entity.MergeFieldName))
            return Task.FromResult(Result<int>.Failure(
                $"MergeField with name '{entity.MergeFieldName}' already exists.",
                ErrorCodes.DuplicateName));

        #region Reference Old Code
        /* Old way of doing it, hardcoding the parameters and their order which is error prone and can get out of sync with the stored procedure
         * Also if the stored procedure changes and we forget to update the code, it can lead to runtime errors that are hard to debug
         * 
         * SQL Executed: EXEC sp_InsertMergeField @MergeField OUTPUT, @SQLUser, @SQLPassword, @UpdatedBy, @Active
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
        string tInsertSQL = $"EXEC sp_InsertMergeField {tFinalParams}";
        */
        #endregion

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sp_InsertMergeField";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @MergeFieldName, @Table, @Field, @Query, @LastUpdated, @MergeFieldID OUTPUT";
        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@MergeFieldID");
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

            return Task.FromResult(Result<int>.Success(tEntityId, $"MergeField with name '{entity.MergeFieldName}' successfully created."));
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

    public async Task<Result<int>> InsertAsync(MergeField entity)
    {
        // Check for duplicate MergeField Name
        if(entity.MergeFieldName is not null && Exists(entity.MergeFieldName))
            return Result<int>.Failure(
                $"MergeField with name '{entity.MergeFieldName}' already exists.",
                ErrorCodes.DuplicateName);

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sp_InsertMergeField";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName);     
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @MergeFieldName, @Table, @Field, @Query, @Active, @MergeFieldID OUTPUT";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tInsertParameters.FirstOrDefault(p => p.ParameterName == "@MergeFieldID");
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

            return Result<int>.Success(tEntityId, $"MergeField with name '{entity.MergeFieldName}' successfully created.");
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

    public Task<Result<int>> Update(int id, MergeField entity)
    {
        // Fetch existing entity
        var tMergeField = GetById(id);

        if(tMergeField is null)
            return Task.FromResult(Result<int>.Failure(
                "MergeField not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tMergeField.MergeFieldID != entity.MergeFieldID)
            return Task.FromResult(Result<int>.Failure(
                "MergeField ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tMergeField.MergeFieldName = entity.MergeFieldName;
        tMergeField.Table = entity.Table;
        tMergeField.Field = entity.Field;
        tMergeField.Query = entity.Query;
        tMergeField.Active = entity.Active;
        tMergeField.LastUpdated = entity.LastUpdated;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue, $"MergeField updated {tMergeField.MergeFieldName} successfully."));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "MergeField not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, MergeField entity)
    {
        // Fetch existing tracked entity
        var tMergeField = await GetByIdAsync(id);

        if(tMergeField is null)
            return Result<int>.Failure(
                "MergeField not found.",
                 ErrorCodes.NotFound);

        if(tMergeField.MergeFieldID != entity.MergeFieldID)
            return Result<int>.Failure(
                "MergeField ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tMergeField.MergeFieldName = entity.MergeFieldName;
        tMergeField.Table = entity.Table;
        tMergeField.Field = entity.Field;
        tMergeField.Query = entity.Query;
        tMergeField.Active = entity.Active;
        tMergeField.LastUpdated = entity.LastUpdated;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"MergeField updated {tMergeField.MergeFieldName} successfully.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "MergeField not found.",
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
    /// <param name="entity">The merge field entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(MergeField entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@MergeFieldID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@MergeFieldName":
                    tParameter.Value = entity.MergeFieldName;
                    break;

                case "@Table":
                    tParameter.Value = entity.Table;
                    break;

                case "@Field":
                    tParameter.Value = entity.Field;
                    break;

                case "@Query":
                    tParameter.Value = (object?)entity.Query;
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
    /// Generates insert Sql Parameters for a new MergeField
    /// </summary>
    /// <param name="merge field">MergeField</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(MergeField mergefield)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@MergeFieldName", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = mergefield.MergeFieldName},
            new SqlParameter("@Table", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = mergefield.Table},
            new SqlParameter("@Field", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = mergefield.Field},
            new SqlParameter("@Query", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = (object?)mergefield.Query ?? DBNull.Value},
            new SqlParameter("@LastUpdated", SqlDbType.DateTime){ Direction = ParameterDirection.Input, Value = mergefield.LastUpdated},
            new SqlParameter("@IsActive", SqlDbType.Bit){ Direction = ParameterDirection.Input, Value = mergefield.Active},
            new SqlParameter("@MergeFieldID", SqlDbType.Int){ Direction = ParameterDirection.Output },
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
        return mDbContext.MergeField.Any(e => e.MergeFieldID == id);
    }

    private bool Exists(string mergeFieldName)
    {
        return mDbContext.MergeField.Any(e => EF.Functions.Like(e.MergeFieldName, $"%{mergeFieldName}%"));
    }
    #endregion

    #endregion
}