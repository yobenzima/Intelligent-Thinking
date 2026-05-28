using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.CoverLetters;

public class CoverLetterService : IEntityService<CoverLetter>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private static readonly Dictionary<string, SqlParameter[]> mParameterCache = new();
    #endregion

    #region Ctor
    public CoverLetterService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(CoverLetter entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.CoverLetter.Find(entity.CoverLetterID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"CoverLetter with ID {entity.CoverLetterID} does not exist.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.CoverLetterID != entity.CoverLetterID)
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

    public async Task<Result<int>> DeleteAsync(CoverLetter entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.CoverLetter.FindAsync(entity.CoverLetterID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"CoverLetter with ID {entity.CoverLetterID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.CoverLetterID != entity.CoverLetterID)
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
        return Result<int>.Success(tRowsAffected, $"CoverLetter with name {entity.CoverLetterName} has been deactivated.");
    }

    public CoverLetter? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tCoverLetter = mDbContext.CoverLetter.Find(id);

        if(tCoverLetter is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tCoverLetter;
    }

    public async Task<CoverLetter?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tCoverLetter = await mDbContext.CoverLetter.FindAsync(id);

        if(tCoverLetter is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tCoverLetter;
    }

    public IList<CoverLetter> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<CoverLetter> tHandhelds = new();
        foreach(var tId in ids)
        {
            var tCoverLetter = mDbContext.CoverLetter.Find(tId);
            if(tCoverLetter is not null)
                tHandhelds.Add(tCoverLetter);
        }
        return tHandhelds;
    }

    public async Task<IList<CoverLetter>> GetAllAsync()
    {
        var tQuery = mDbContext.CoverLetter
                     .OrderBy(h => h.CoverLetterID)
                     .ThenBy(h => h.CoverLetterName);

        var tHandhelds = await tQuery.ToListAsync();

        return tHandhelds;
    }

    public IList<CoverLetter> GetAll()
    {
        var tQuery = mDbContext.CoverLetter
                     .OrderBy(h => h.CoverLetterID)
                     .ThenBy(h => h.CoverLetterName);

        var tHandhelds = tQuery.ToList();

        return tHandhelds;
    }

    public IPagedList<CoverLetter> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.CoverLetter
                     .OrderBy(h => h.CoverLetterID)
                     .ThenBy(h => h.CoverLetterName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM CoverLetter ORDER BY CoverLetterID, CoverLetterName
         */
        //var tHandhelds = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM CoverLetter WHERE Active = 1 ORDER BY CoverLetterID, CoverLetterName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<CoverLetter>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<CoverLetter>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<CoverLetter>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<CoverLetter> tQuery = mDbContext.CoverLetter
                     .OrderBy(h => h.CoverLetterID)
                     .ThenBy(h => h.CoverLetterName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM CoverLetter ORDER BY CoverLetterID, CoverLetterName
         */
        //var tHandhelds = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM CoverLetter WHERE Active = 1 ORDER BY CoverLetterID, CoverLetterName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<CoverLetter>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<CoverLetter>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(CoverLetter entity)
    {
        // Check for duplicate CoverLetter Name
        if(entity.CoverLetterName is not null && Exists(entity.CoverLetterName))
            return Task.FromResult(Result<int>.Failure(
                $"CoverLetter with name '{entity.CoverLetterName}' already exists.",
                ErrorCodes.DuplicateName));

        #region Reference Old Code
        /* Old way of doing it, hardcoding the parameters and their order which is error prone and can get out of sync with the stored procedure
         * Also if the stored procedure changes and we forget to update the code, it can lead to runtime errors that are hard to debug
         * 
         * SQL Executed: EXEC sproc_CoverLetterInsert @CoverLetter OUTPUT, @SQLUser, @SQLPassword, @UpdatedBy, @Active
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
        string tInsertSQL = $"EXEC sproc_CoverLetterInsert {tFinalParams}";
        */
        #endregion

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_CoverLetterInsert";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @CoverLetterName, @CoverLetterText, @UpdatedBy, @LastUpdated, @Active, @CoverLetterID OUTPUT";
        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@CoverLetterID");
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

            return Task.FromResult(Result<int>.Success(tEntityId, $"CoverLetter with name '{entity.CoverLetterName}' successfully created."));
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

    public async Task<Result<int>> InsertAsync(CoverLetter entity)
    {
        // Check for duplicate CoverLetter Name
        if(entity.CoverLetterName is not null && Exists(entity.CoverLetterName))
            return Result<int>.Failure(
                $"CoverLetter with name '{entity.CoverLetterName}' already exists.",
                ErrorCodes.DuplicateName);

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_CoverLetterInsert";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName); // GenerateInsertParameter(entity);      
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @CoverLetterName, @CoverLetterText, @UpdatedBy, @LastUpdated, @Active, @CoverLetterID OUTPUT";
        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tInsertParameters.FirstOrDefault(p => p.ParameterName == "@CoverLetterID");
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

            return Result<int>.Success(tEntityId, $"CoverLetter with name '{entity.CoverLetterName}' successfully created.");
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

    public Task<Result<int>> Update(int id, CoverLetter entity)
    {
        // Fetch existing entity
        var tCoverLetter = GetById(id);

        if(tCoverLetter is null)
            return Task.FromResult(Result<int>.Failure(
                "CoverLetter not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tCoverLetter.CoverLetterID != entity.CoverLetterID)
            return Task.FromResult(Result<int>.Failure(
                "CoverLetter ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tCoverLetter.CoverLetterName = entity.CoverLetterName;
        tCoverLetter.CoverLetterText = entity.CoverLetterText;
        tCoverLetter.Active = entity.Active;
        tCoverLetter.LastUpdated = entity.LastUpdated;
        tCoverLetter.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue, $"CoverLetter updated {tCoverLetter.CoverLetterName} successfully."));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "CoverLetter not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, CoverLetter entity)
    {
        // Fetch existing tracked entity
        var tCoverLetter = await GetByIdAsync(id);

        if(tCoverLetter is null)
            return Result<int>.Failure(
                "CoverLetter not found.",
                 ErrorCodes.NotFound);

        if(tCoverLetter.CoverLetterID != entity.CoverLetterID)
            return Result<int>.Failure(
                "CoverLetter ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tCoverLetter.CoverLetterName = entity.CoverLetterName;
        tCoverLetter.CoverLetterText = entity.CoverLetterText;
        tCoverLetter.Active = entity.Active;
        tCoverLetter.LastUpdated = entity.LastUpdated;
        tCoverLetter.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"CoverLetter updated {tCoverLetter.CoverLetterName} successfully.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "CoverLetter not found.",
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
    private static SqlParameter[] PopulateParameters(CoverLetter entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@CoverLetterID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@CoverLetterName":
                    tParameter.Value = entity.CoverLetterName;
                    break;

                case "@CoverLetterText":
                    tParameter.Value = entity.CoverLetterText;
                    break;

                case "@LastUpdated":
                    tParameter.Value = (object?)entity.LastUpdated ?? DBNull.Value;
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
    /// Generates insert Sql Parameters for a new CoverLetter
    /// </summary>
    /// <param name="handheld">CoverLetter</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(CoverLetter handheld)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@CoverLetterName", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = handheld.CoverLetterName},
            new SqlParameter("@CoverLetterText", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = handheld.CoverLetterText},
            new SqlParameter("@UpdatedBy", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = handheld.UpdatedBy},
            new SqlParameter("@Active", SqlDbType.Bit){ Direction = ParameterDirection.Input, Value = handheld.Active},
            new SqlParameter("@LastUpdated", SqlDbType.DateTime){ Direction = ParameterDirection.Input, Value = (object?)handheld.LastUpdated ?? DBNull.Value},
            new SqlParameter("@CoverLetterID", SqlDbType.Int){ Direction = ParameterDirection.Output },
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
        return mDbContext.CoverLetter.Any(e => e.CoverLetterID == id);
    }

    private bool Exists(string coverLetterName)
    {
        return mDbContext.CoverLetter.Any(e => EF.Functions.Like(e.CoverLetterName, $"%{coverLetterName}%"));
    }
    #endregion

    #endregion
}
