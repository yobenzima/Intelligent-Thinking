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
using System.Text;

namespace AuditNow.Services.Security;

public class UserProfileService : IEntityService<UserProfile>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private static readonly Dictionary<string, SqlParameter[]> mParameterCache = new();
    #endregion

    #region Ctor
    public UserProfileService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(UserProfile entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.UserProfile.Find(entity.UserProfileID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"UserProfile with ID {entity.UserProfileID} does not exist.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.UserProfileID != entity.UserProfileID)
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

    public async Task<Result<int>> DeleteAsync(UserProfile entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.UserProfile.FindAsync(entity.UserProfileID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"UserProfile with ID {entity.UserProfileID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.UserProfileID != entity.UserProfileID)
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
        return Result<int>.Success(tRowsAffected, $"UserProfile with name {entity.UserProfileName} has been deactivated.");
    }

    public UserProfile? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tUserProfile = mDbContext.UserProfile.Find(id);

        if(tUserProfile is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tUserProfile;
    }

    public async Task<UserProfile?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tUserProfile = await mDbContext.UserProfile.FindAsync(id);

        if(tUserProfile is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tUserProfile;
    }

    public IList<UserProfile> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<UserProfile> tUserProfiles = new();
        foreach(var tId in ids)
        {
            var tUserProfile = mDbContext.UserProfile.Find(tId);
            if(tUserProfile is not null)
                tUserProfiles.Add(tUserProfile);
        }
        return tUserProfiles;
    }

    public async Task<IList<UserProfile>> GetAllAsync()
    {
        var tQuery = mDbContext.UserProfile
                     .OrderBy(h => h.UserProfileID)
                     .ThenBy(h => h.UserProfileName);

        var tUserProfiles = await tQuery.ToListAsync();

        return tUserProfiles;
    }

    public IList<UserProfile> GetAll()
    {
        var tQuery = mDbContext.UserProfile
                     .OrderBy(h => h.UserProfileID)
                     .ThenBy(h => h.UserProfileName);

        var tUserProfiles = tQuery.ToList();

        return tUserProfiles;
    }

    public IPagedList<UserProfile> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.UserProfile
                     .OrderBy(h => h.UserProfileID)
                     .ThenBy(h => h.UserProfileName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM UserProfile ORDER BY UserProfileID, UserProfileName
         */
        //var tUserProfiles = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM UserProfile WHERE Active = 1 ORDER BY UserProfileID, UserProfileName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<UserProfile>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<UserProfile>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<UserProfile>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<UserProfile> tQuery = mDbContext.UserProfile
                     .OrderBy(h => h.UserProfileID)
                     .ThenBy(h => h.UserProfileName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM UserProfile ORDER BY UserProfileID, UserProfileName
         */
        //var tUserProfiles = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM UserProfile WHERE Active = 1 ORDER BY UserProfileID, UserProfileName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<UserProfile>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<UserProfile>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(UserProfile entity)
    {
        // Check for duplicate UserProfile Name
        if(entity.UserProfileName is not null && Exists(entity.UserProfileName))
            return Task.FromResult(Result<int>.Failure(
                $"UserProfile with name '{entity.UserProfileName}' already exists.",
                ErrorCodes.DuplicateName));

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_InsertUserProfile";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @UserProfileID OUTPUT, @UserProfile, @SQLUser, @SQLPassword, @UpdatedBy, @Active";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@UserProfileID");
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

            return Task.FromResult(Result<int>.Success(tEntityId, $"UserProfile with name '{entity.UserProfileName}' successfully created."));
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

    public async Task<Result<int>> InsertAsync(UserProfile entity)
    {
        // Check for duplicate UserProfile Name
        if(entity.UserProfileName is not null && Exists(entity.UserProfileName))
            return Result<int>.Failure(
                $"UserProfile with name '{entity.UserProfileName}' already exists.",
                ErrorCodes.DuplicateName);

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_InsertUserProfile";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName); // GenerateInsertParameter(entity);      
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @UserProfileID OUTPUT, @UserProfile, @SQLUser, @SQLPassword, @UpdatedBy, @Active";
        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tInsertParameters.FirstOrDefault(p => p.ParameterName == "@UserProfileID");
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

            return Result<int>.Success(tEntityId, $"UserProfile with name '{entity.UserProfileName}' successfully created.");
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

    public Task<Result<int>> Update(int id, UserProfile entity)
    {
        // Fetch existing entity
        var tUserProfile = GetById(id);

        if(tUserProfile is null)
            return Task.FromResult(Result<int>.Failure(
                "UserProfile not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tUserProfile.UserProfileID != entity.UserProfileID)
            return Task.FromResult(Result<int>.Failure(
                "UserProfile ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tUserProfile.UserProfileName = entity.UserProfileName;
        tUserProfile.Active = entity.Active;
        tUserProfile.LastUpdated = entity.LastUpdated;
        tUserProfile.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue, $"UserProfile updated {tUserProfile.UserProfileName} successfully."));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "UserProfile not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, UserProfile entity)
    {
        // Fetch existing tracked entity
        var tUserProfile = await GetByIdAsync(id);

        if(tUserProfile is null)
            return Result<int>.Failure(
                "UserProfile not found.",
                 ErrorCodes.NotFound);

        if(tUserProfile.UserProfileID != entity.UserProfileID)
            return Result<int>.Failure(
                "UserProfile ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tUserProfile.UserProfileName = entity.UserProfileName;

        tUserProfile.Active = entity.Active;
        tUserProfile.LastUpdated = entity.LastUpdated;
        tUserProfile.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"UserProfile updated {tUserProfile.UserProfileName} successfully.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "UserProfile not found.",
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
    /// <param name="entity">The userProfile entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(UserProfile entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@UserProfileID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@UserProfile":
                    tParameter.Value = entity.UserProfileName;
                    break;

                case "@Description":
                    tParameter.Value = (object?)entity.Description ?? DBNull.Value;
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
    /// Generates insert Sql Parameters for a new UserProfile
    /// </summary>
    /// <param name="userProfile">UserProfile</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(UserProfile userProfile)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@UserProfileID", SqlDbType.Int){ Direction = ParameterDirection.Output },
            new SqlParameter("@UserProfile", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = userProfile.UserProfileName},
            new SqlParameter("@Description", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = (object?)userProfile.Description ?? DBNull.Value},
            new SqlParameter("@UpdatedBy", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = userProfile.UpdatedBy},
            new SqlParameter("@IsActive", SqlDbType.Bit){ Direction = ParameterDirection.Input, Value = userProfile.Active},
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
        return mDbContext.UserProfile.Any(e => e.UserProfileID == id);
    }

    private bool Exists(string userProfileName)
    {
        return mDbContext.UserProfile.Any(e => EF.Functions.Like(e.UserProfileName, $"%{userProfileName}%"));
    }
    #endregion

    #endregion
}