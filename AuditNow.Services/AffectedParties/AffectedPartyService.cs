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

namespace AuditNow.Services.AffectedParties;

public class AffectedPartyService : IEntityService<AffectedParty>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public AffectedPartyService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(AffectedParty entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.AffectedParty.Find(entity.AffectedPartyID);

        // If not found, return failure
        if (tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Affected Party with ID {entity.AffectedPartyID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if (tExistingEntity.AffectedPartyID != entity.AffectedPartyID)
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

    public async Task<Result<int>> DeleteAsync(AffectedParty entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.AffectedParty.FindAsync(entity.AffectedPartyID);

        // If not found, return failure
        if (tExistingEntity == null)
            return Result<int>.Failure(
                $"Affected Party with ID {entity.AffectedPartyID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if (tExistingEntity.AffectedPartyID != entity.AffectedPartyID)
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

    public AffectedParty? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tAffectedParty = mDbContext.AffectedParty.Find(id);

        if (tAffectedParty is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tAffectedParty;
    }

    public async Task<AffectedParty?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tAffectedParty = await mDbContext.AffectedParty.FindAsync(id);

        if (tAffectedParty is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tAffectedParty;
    }

    public IList<AffectedParty> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<AffectedParty> tAffectedParties = new();
        foreach (var tId in ids)
        {
            var tAffectedParty = mDbContext.AffectedParty.Find(tId);
            if (tAffectedParty is not null)
                tAffectedParties.Add(tAffectedParty);
        }
        return tAffectedParties;
    }

    public async Task<IList<AffectedParty>> GetAllAsync()
    {
        var tQuery = mDbContext.AffectedParty
                     .OrderBy(ap => ap.AffectedPartyID)
                     .ThenBy(ap => ap.AffectedPartyName);

        var tAffectedParties = await tQuery.ToListAsync();

        return tAffectedParties;
    }

    public IList<AffectedParty> GetAll()
    {
        var tQuery = mDbContext.AffectedParty
                     .OrderBy(ap => ap.AffectedPartyID)
                     .ThenBy(ap => ap.AffectedPartyName);

        var tAffectedParties = tQuery.ToList();

        return tAffectedParties;
    }

    public IPagedList<AffectedParty> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.AffectedParty
                     .OrderBy(ap => ap.AffectedPartyID)
                     .ThenBy(ap => ap.AffectedPartyName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM AffectedParty ORDER BY AffectedPartyID, AffectedPartyName
         */
        //var tAffectedParties = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM AffectedParty WHERE Active = 1 ORDER BY AffectedPartyID, AffectedPartyName
         */
        if (!showInActive)
            tQuery = (IOrderedQueryable<AffectedParty>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<AffectedParty>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<AffectedParty>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<AffectedParty> tQuery = mDbContext.AffectedParty
                     .OrderBy(ap => ap.AffectedPartyID)
                     .ThenBy(ap => ap.AffectedPartyName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM AffectedParty ORDER BY AffectedPartyID, AffectedPartyName
         */
        //var tAffectedParties = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM AffectedParty WHERE Active = 1 ORDER BY AffectedPartyID, AffectedPartyName
         */
        if (!showInActive)
            tQuery = (IOrderedQueryable<AffectedParty>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<AffectedParty>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(AffectedParty entity)
    {
        // Check for duplicate Affected Party Name
        if (entity.AffectedPartyName is not null && Exists(entity.AffectedPartyName))
            return Task.FromResult(Result<int>.Failure(
                "Affected Party name already exists.",
                ErrorCodes.DuplicateName,
                $"Duplicate name '{entity.AffectedPartyName}' detected during insert."));

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_AffectedPartyInsert";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        _ = PopulateParameters(entity, tParameters);

        try
        {
            _ = tHelper.ExecuteStoredProcedure(tProcedureName, tParameters);
            int tEntityId = SqlParameterHelper.GetOutputInt(tParameters, "@AffectedPartyID");

            // Check if insert was successful
            if (tEntityId <= 0)
                return Task.FromResult(Result<int>.Failure(
                    "Unable to create affected party.",
                    ErrorCodes.InsertFailed,
                    "Insert stored procedure completed without returning a valid ID."));

            //if(tEntityId > 0)
            //    mEventPublisher?.EntityInserted(entity);

            return Task.FromResult(Result<int>.Success(
                tEntityId,
                $"Affected Party '{entity.AffectedPartyName}' created successfully."));
        }
        catch (SqlException ex)
        {
            return Task.FromResult(Result<int>.Failure(
                "Unable to create affected party due to a database error.",
                ErrorCodes.DatabaseError,
                ex.Message));
        }
        catch (DbUpdateException ex)
        {
            return Task.FromResult(Result<int>.Failure(
                "Unable to create affected party due to a database update error.",
                ErrorCodes.DBUpdateError,
                ex.Message));
        }
        catch (Exception ex)
        {
            return Task.FromResult(Result<int>.Failure(
                "Unable to create affected party.",
                ErrorCodes.InsertFailed,
                ex.Message));
        }
    }

    public async Task<Result<int>> InsertAsync(AffectedParty entity)
    {
        // Check for duplicate Affected Party Name
        if (entity.AffectedPartyName is not null && Exists(entity.AffectedPartyName))
            return Result<int>.Failure(
                "Affected Party name already exists.",
                ErrorCodes.DuplicateName,
                $"Duplicate name '{entity.AffectedPartyName}' detected during insert.");

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_AffectedPartyInsert";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName);
        _ = PopulateParameters(entity, tParameters);

        try
        {
            _ = await tHelper.ExecuteStoredProcedureAsync(tProcedureName, tParameters);
            int tEntityId = SqlParameterHelper.GetOutputInt(tParameters, "@AffectedPartyID");

            // Check if insert was successful
            if (tEntityId <= 0)
                return Result<int>.Failure(
                    "Unable to create affected party.",
                    ErrorCodes.InsertFailed,
                    "Insert stored procedure completed without returning a valid ID.");

            //if(tEntityId > 0)
            //    mEventPublisher?.EntityInserted(entity);

            return Result<int>.Success(
                tEntityId,
                $"Affected Party '{entity.AffectedPartyName}' created successfully.");
        }
        catch (SqlException ex)
        {
            return Result<int>.Failure(
                "Unable to create affected party due to a database error.",
                ErrorCodes.DatabaseError,
                ex.Message);
        }
        catch (DbUpdateException ex)
        {
            return Result<int>.Failure(
                "Unable to create affected party due to a database update error.",
                ErrorCodes.DBUpdateError,
                ex.Message);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure(
                "Unable to create affected party.",
                ErrorCodes.InsertFailed,
                ex.Message);
        }
    }

    public Task<Result<int>> Update(int id, AffectedParty entity)
    {
        // Fetch existing entity
        var tAffectedParty = GetById(id);

        if (tAffectedParty is null)
            return Task.FromResult(Result<int>.Failure(
                "Affected Party not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if (tAffectedParty.AffectedPartyID != entity.AffectedPartyID)
            return Task.FromResult(Result<int>.Failure(
                "Affected Party ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tAffectedParty.AffectedPartyName = entity.AffectedPartyName;
        tAffectedParty.Comments = entity.Comments;
        tAffectedParty.Active = entity.Active;
        tAffectedParty.LastUpdated = entity.LastUpdated;
        tAffectedParty.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue));
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "Affected Party not found.",
                     ErrorCodes.NotFound));
            else
                return Task.FromResult(Result<int>.Failure(
                    $"Concurrency error: {ex.Message}",
                    ErrorCodes.ConcurrencyError));
        }
        catch (Exception ex)
        {
            return Task.FromResult(Result<int>.Failure(
                $"Update failed: {ex.Message}",
                ErrorCodes.UpdateFailed));
        }
    }

    public async Task<Result<int>> UpdateAsync(int id, AffectedParty entity)
    {
        // Fetch existing tracked entity
        var tAffectedParty = await GetByIdAsync(id);

        if (tAffectedParty is null)
            return Result<int>.Failure(
                "Affected Party not found.",
                 ErrorCodes.NotFound);

        if (tAffectedParty.AffectedPartyID != entity.AffectedPartyID)
            return Result<int>.Failure(
                "Affected Party ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tAffectedParty.AffectedPartyName = entity.AffectedPartyName;
        tAffectedParty.Comments = entity.Comments;
        tAffectedParty.Active = entity.Active;
        tAffectedParty.LastUpdated = entity.LastUpdated;
        tAffectedParty.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!Exists(id))
                return Result<int>.Failure(
                    "Affected Party not found.",
                     ErrorCodes.NotFound);
            else
                return Result<int>.Failure(
                    $"Concurrency error: {ex.Message}",
                    ErrorCodes.ConcurrencyError);
        }
        catch (Exception ex)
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
    /// <param name="entity">The affected party entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(AffectedParty entity, SqlParameter[] tParameters)
    {
        foreach (var tParameter in tParameters)
        {
            switch (tParameter.ParameterName)
            {
                case "@AffectedPartyID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@AffectedParty":
                    tParameter.Value = entity.AffectedPartyName;
                    break;

                case "@Comments":
                    tParameter.Value = (object?)entity.Comments ?? DBNull.Value;
                    break;

                case "@UpdatedBy":
                    tParameter.Value = entity.UpdatedBy;
                    break;

                case "@LastUpdated":
                    tParameter.Value = entity.LastUpdated;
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
    /// Generates insert Sql Parameters for a new AffectedParty
    /// </summary>
    /// <param name="affectedParty">AffectedParty</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(AffectedParty affectedParty)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@AffectedParty", System.Data.SqlDbType.NVarChar, 100) { Direction = System.Data.ParameterDirection.Input, Value = (object?)affectedParty.AffectedPartyName ?? DBNull.Value },
            new SqlParameter("@Comments", System.Data.SqlDbType.NVarChar, 200) { Direction = System.Data.ParameterDirection.Input, Value = (object?)affectedParty.Comments ?? DBNull.Value },
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.NVarChar, 100) { Direction = System.Data.ParameterDirection.Input, Value = (object?)affectedParty.UpdatedBy ?? DBNull.Value },
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = affectedParty.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = affectedParty.Active},
            new SqlParameter("@AffectedPartyID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.AffectedParty.Any(e => e.AffectedPartyID == id);
    }

    private bool Exists(string affectedPartyName)
    {
        return mDbContext.AffectedParty.Any(e => EF.Functions.Like(e.AffectedPartyName, $"%{affectedPartyName}%"));
    }
    #endregion

    #endregion
}
