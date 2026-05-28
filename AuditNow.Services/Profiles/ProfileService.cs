using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.Profiles;

public class ProfileService : IEntityService<Profile>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private static readonly Dictionary<string, SqlParameter[]> mParameterCache = new();
    #endregion

    #region Ctor
    public ProfileService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Profile entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Profile.Find(entity.ProfileID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Profile with ID {entity.ProfileID} does not exist.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.ProfileID != entity.ProfileID)
            return Task.FromResult(Result<int>.Failure(
                "Entity ID mismatch.",
                ErrorCodes.IDMismatch));

        int tRowsAffected = mDbContext.SaveChanges();

        // Event notification
        //if(tRowsAffected > 0 && mEventPublisher != null)
        //    mEventPublisher.EntityUpdated(entity);

        return Task.FromResult(Result<int>.Success(tRowsAffected));
    }

    public async Task<Result<int>> DeleteAsync(Profile entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Profile.FindAsync(entity.ProfileID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Profile with ID {entity.ProfileID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.ProfileID != entity.ProfileID)
            return Result<int>.Failure(
                "Entity ID mismatch.",
                 ErrorCodes.IDMismatch);

        // There is no flag for soft delete in the Profile entity, so we will just update the UpdatedBy field to indicated it was updated..
        tExistingEntity.UpdatedBy = entity.UpdatedBy;
        int tRowsAffected = await mDbContext.SaveChangesAsync();

        // Event notification
        //if(tRowsAffected > 0 && mEventPublisher != null)
        //    mEventPublisher.EntityUpdated(entity);
        return Result<int>.Success(tRowsAffected, $"Profile with name {entity.ProfileName} has been deactivated.");
    }

    public Profile? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tProfile = mDbContext.Profile.Find(id);

        if(tProfile is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tProfile;
    }

    public async Task<Profile?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tProfile = await mDbContext.Profile.FindAsync(id);

        if(tProfile is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tProfile;
    }

    public IList<Profile> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<Profile> tProfiles = new();
        foreach(var tId in ids)
        {
            var tProfile = mDbContext.Profile.Find(tId);
            if(tProfile is not null)
                tProfiles.Add(tProfile);
        }
        return tProfiles;
    }

    public async Task<IList<Profile>> GetAllAsync()
    {
        var tQuery = mDbContext.Profile
                     .OrderBy(h => h.ProfileID)
                     .ThenBy(h => h.ProfileName);

        var tProfiles = await tQuery.ToListAsync();

        return tProfiles;
    }

    public IList<Profile> GetAll()
    {
        var tQuery = mDbContext.Profile
                     .OrderBy(h => h.ProfileID)
                     .ThenBy(h => h.ProfileName);

        var tProfiles = tQuery.ToList();

        return tProfiles;
    }

    public IPagedList<Profile> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.Profile
                     .OrderBy(h => h.ProfileID)
                     .ThenBy(h => h.ProfileName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Profile ORDER BY ProfileID, ProfileName
         */
        //var tProfiles = tQuery.AsEnumerable(); 

        ///*
        // * This is still a query, it applies the filter
        // * before it executes therefore faster
        // * If the table has 100,000 records, but only 10,000 are Active,
        // * it only pulls those 10,000 active records
        // * 
        // * SQL Executed: SELECT * FROM Profile WHERE Active = 1 ORDER BY ProfileID, ProfileName
        // */
        //if(!showInActive)
        //    tQuery = (IOrderedQueryable<Profile>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Profile>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Profile>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Profile> tQuery = mDbContext.Profile
                     .OrderBy(h => h.ProfileID)
                     .ThenBy(h => h.ProfileName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Profile ORDER BY ProfileID, ProfileName
         */
        //var tProfiles = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Profile WHERE Active = 1 ORDER BY Profile_ID, ProfileName
         */
        //if(!showInActive)
        //    tQuery = (IOrderedQueryable<Profile>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Profile>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Profile entity)
    {
        // Check for duplicate Profile Name
        if(entity.ProfileName is not null && Exists(entity.ProfileName))
            return Task.FromResult(Result<int>.Failure(
                $"Profile with name '{entity.ProfileName}' already exists.",
                ErrorCodes.DuplicateName));

        #region Reference Old Code
        /* Old way of doing it, hardcoding the parameters and their order which is error prone and can get out of sync with the stored procedure
         * Also if the stored procedure changes and we forget to update the code, it can lead to runtime errors that are hard to debug
         * 
         * SQL Executed: EXEC sproc_ProfileInsert @Profile OUTPUT, @SQLUser, @SQLPassword, @UpdatedBy, @Active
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
        string tInsertSQL = $"EXEC sproc_ProfileInsert {tFinalParams}";
        */
        #endregion

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_ProfileInsert";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @profile_name, @profile_comments, @profile_date, @updated_by, @Profile_ID OUTPUT";
        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@Profile_ID");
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

            return Task.FromResult(Result<int>.Success(tEntityId, $"Profile with name '{entity.ProfileName}' successfully created."));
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

    public async Task<Result<int>> InsertAsync(Profile entity)
    {
        // Check for duplicate Profile Name
        if(entity.ProfileName is not null && Exists(entity.ProfileName))
            return Result<int>.Failure(
                $"Profile with name '{entity.ProfileName}' already exists.",
                ErrorCodes.DuplicateName);

        #region Reference Old Code
        /* Old way of doing it, hardcoding the parameters and their order which is error prone and can get out of sync with the stored procedure
         * Also if the stored procedure changes and we forget to update the code, it can lead to runtime errors that are hard to debug
         * 
         * SQL Executed: EXEC sproc_ProfileInsert @Profile OUTPUT, @SQLUser, @SQLPassword, @UpdatedBy, @Active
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
        string tInsertSQL = $"EXEC sproc_ProfileInsert {tFinalParams}";
        */
        #endregion

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_ProfileInsert";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName); // GenerateInsertParameter(entity);      
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @profile_name, @profile_comments, @profile_date, @updated_by, @Profile_ID OUTPUT";
        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tInsertParameters.FirstOrDefault(p => p.ParameterName == "@Profile_ID");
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

            return Result<int>.Success(tEntityId, $"Profile with name '{entity.ProfileName}' successfully created.");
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

    public Task<Result<int>> Update(int id, Profile entity)
    {
        // Fetch existing entity
        var tProfile = GetById(id);

        if(tProfile is null)
            return Task.FromResult(Result<int>.Failure(
                "Profile not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tProfile.ProfileID != entity.ProfileID)
            return Task.FromResult(Result<int>.Failure(
                "Profile ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tProfile.ProfileName = entity.ProfileName;
        tProfile.ProfileComments = entity.ProfileComments;
        tProfile.ProfileDate = entity.ProfileDate;
        tProfile.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue, $"Profile updated {tProfile.ProfileName} successfully."));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "Profile not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Profile entity)
    {
        // Fetch existing tracked entity
        var tProfile = await GetByIdAsync(id);

        if(tProfile is null)
            return Result<int>.Failure(
                "Profile not found.",
                 ErrorCodes.NotFound);

        if(tProfile.ProfileID != entity.ProfileID)
            return Result<int>.Failure(
                "Profile ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity  
        tProfile.ProfileName = entity.ProfileName;
        tProfile.ProfileComments = entity.ProfileComments;
        tProfile.ProfileDate = entity.ProfileDate;
        tProfile.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"Profile updated {tProfile.ProfileName} successfully.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "Profile not found.",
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
    /// <param name="entity">The profile entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(Profile entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@Profile_ID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@profile_name":
                    tParameter.Value = entity.ProfileName;
                    break;

                case "@profile_comments":
                    tParameter.Value = (object?)entity.ProfileComments ?? DBNull.Value;
                    break;

                case "@profile_date":
                    tParameter.Value = (object?)entity.ProfileDate ?? DBNull.Value;
                    break;

                case "@updated_by":
                    tParameter.Value = entity.UpdatedBy;
                    break;

                default:
                    break;
            }
        }

        return tParameters;
    }

    /// <summary>
    /// Generates insert Sql Parameters for a new Profile
    /// </summary>
    /// <param name="profile">Profile</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Profile profile)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@profile_ID", SqlDbType.Int){ Direction = ParameterDirection.Output },
            new SqlParameter("@profile_name", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = profile.ProfileName},
            new SqlParameter("@profile_cComments", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = (object?)profile.ProfileComments ?? DBNull.Value},
            new SqlParameter("@profile_date", SqlDbType.DateTime){ Direction = ParameterDirection.Input, Value = (object?)profile.ProfileDate ?? DBNull.Value},
            new SqlParameter("@updated_by", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = profile.UpdatedBy},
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
        return mDbContext.Profile.Any(e => e.ProfileID == id);
    }

    private bool Exists(string handheldName)
    {
        return mDbContext.Profile.Any(e => EF.Functions.Like(e.ProfileName, $"%{handheldName}%"));
    }
    #endregion

    #endregion
}