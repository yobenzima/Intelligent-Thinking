using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AuditNow.Services.AuditGroups;

public class AuditGroupService : IEntityService<AuditGroup>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public AuditGroupService(IEventPublisher eventPublisher, AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(AuditGroup entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.AuditGroup.Find(entity.AuditGroupID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Audit Group with ID {entity.AuditGroupID} does not exist.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.AuditGroupID != entity.AuditGroupID)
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

    public async Task<Result<int>> DeleteAsync(AuditGroup entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.AuditGroup.FindAsync(entity.AuditGroupID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Audit Group with ID {entity.AuditGroupID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.AuditGroupID != entity.AuditGroupID)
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

    public AuditGroup? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tAuditGroup = mDbContext.AuditGroup.Find(id);

        if(tAuditGroup is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tAuditGroup;
    }

    public async Task<AuditGroup?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tAuditGroup = await mDbContext.AuditGroup.FindAsync(id);

        if(tAuditGroup is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tAuditGroup;
    }

    public IList<AuditGroup> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<AuditGroup> tAuditGroups = new();
        foreach(var tId in ids)
        {
            var tAuditGroup = mDbContext.AuditGroup.Find(tId);
            if(tAuditGroup is not null)
                tAuditGroups.Add(tAuditGroup);
        }
        return tAuditGroups;
    }

    public async Task<IList<AuditGroup>> GetByIdsAsync(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<AuditGroup> tAuditGroups = new();
        foreach(var tId in ids)
        {
            var tAuditGroup = await mDbContext.AuditGroup.FindAsync(tId);
            if(tAuditGroup is not null)
                tAuditGroups.Add(tAuditGroup);
        }
        return tAuditGroups;
    }

    public async Task<IList<AuditGroup>> GetAllAsync()
    {
        var tQuery = mDbContext.AuditGroup
                     .OrderBy(adg => adg.AuditGroupID)
                     .ThenBy(adg => adg.AuditGroupName);

        var tAuditGroups = await tQuery.ToListAsync();

        return tAuditGroups;
    }

    public IList<AuditGroup> GetAll()
    {
        var tQuery = mDbContext.AuditGroup
                     .OrderBy(adg => adg.AuditGroupID)
                     .ThenBy(adg => adg.AuditGroupName);

        var tAuditGroups = tQuery.ToList();

        return tAuditGroups;
    }

    public IPagedList<AuditGroup> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.AuditGroup
                     .OrderBy(adg=> adg.AuditGroupID)
                     .ThenBy(adg => adg.AuditGroupName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM AuditGroupName ORDER BY AuditGroupID, AuditGroupName
         */
        //var tAuditGroups = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM AuditGroupName WHERE Active = 1 ORDER BY AuditGroupID, AuditGroupName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<AuditGroup>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<AuditGroup>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<AuditGroup>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<AuditGroup> tQuery = mDbContext.AuditGroup
                     .OrderBy(adg => adg.AuditGroupID)
                     .ThenBy(adg => adg.AuditGroupName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM AuditGroupName ORDER BY AuditGroupID, AuditGroupName
         */
        //var tCoverLetters = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM AuditGroupName WHERE Active = 1 ORDER BY AuditGroupID, AuditGroupName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<AuditGroup>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<AuditGroup>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(AuditGroup entity)
    {
        // Check for duplicate Audit Group Name
        if(entity.AuditGroupName is not null && Exists(entity.AuditGroupName))
            return Task.FromResult(Result<int>.Failure(
                $"Audit Group with name '{entity.AuditGroupName}' already exists.",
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

        string tInsertSQL = $"EXEC sproc_AuditGroupInsert {tFinalParams}";

        try
        {
            _ = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@AuditGroupID");
            int tEntityId = -1; // Execution failed, default value
            if(tEntityIdParam != null && tEntityIdParam.Value != DBNull.Value)
                tEntityId = (int)tEntityIdParam.Value;

            // Check if insert was successful
            if(tEntityId <= 0)
                return Task.FromResult(Result<int>.Failure(
                    "Insert failed. No ID returned from database.",
                    ErrorCodes.InsertFailed));

            if(tEntityId > 0)
                mEventPublisher?.EntityInserted(entity);

            return Task.FromResult(Result<int>.Success(tEntityId, $"Audit Group with name '{entity.AuditGroupName}' successfully created."));
        }
        catch(SqlException ex)
        {
            return Task.FromResult(Result<int>.Failure(
                "Database error during insert",
                ErrorCodes.DatabaseError, 
                ex.Message));
        }
        catch(DbUpdateException ex)
        {
            return Task.FromResult(Result<int>.Failure(
                "Database error during update",
                ErrorCodes.DatabaseError, 
                ex.Message));
        }
        catch(Exception ex)
        {
            return Task.FromResult(Result<int>.Failure(
                "Insert failed",
                ErrorCodes.InsertFailed, 
                ex.Message));
        }
    }

    public async Task<Result<int>> InsertAsync(AuditGroup entity)
    {
        // Check for duplicate Audit Group Name
        if(entity.AuditGroupName is not null && Exists(entity.AuditGroupName))
            return Result<int>.Failure(
                $"Audit Group with name '{entity.AuditGroupName}' already exists.", 
                ErrorCodes.DuplicateName);        


        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_AuditGroupInsert";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName); // GenerateInsertParameter(entity);      
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @AuditGroup, @AuditGroupDescription, @LastUpdated, @UpdatedBy, @Active, @AuditGroupID OUTPUT";
        //@AuditGroupDescription
        try
        {
            _ = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@AuditGroupID");
            int tEntityId = -1; // Execution failed, default value
            if(tEntityIdParam != null && tEntityIdParam.Value != DBNull.Value)
                tEntityId = (int)tEntityIdParam.Value;

            // Check if insert was successful
            if(tEntityId <= 0)
                return Result<int>.Failure(
                    "Insert failed. No ID returned from database.",
                     ErrorCodes.InsertFailed);

            //if(tEntityId > 0)
            //    mEventPublisher?.EntityInserted(entity);

            return Result<int>.Success(tEntityId,
                $"Audit Group with name '{entity.AuditGroupName}' successfully created.");
        }
        catch(SqlException ex)
        {
            return Result<int>.Failure(
                "Database error during insert",
                ErrorCodes.DatabaseError,
                ex.Message);
        }
        catch(DbUpdateException ex)
        {
            return Result<int>.Failure(
                "Database error during update",
                ErrorCodes.DatabaseError,
                ex.Message);
        }
        catch(Exception ex)
        {
            return Result<int>.Failure(
                "Insert failed",
                ErrorCodes.InsertFailed,
                ex.Message);
        }
    }

    public Task<Result<int>> Update(int id, AuditGroup entity)
    {
        // Fetch existing entity
        var tAuditGroup = GetById(id);

        if(tAuditGroup is null)
            return Task.FromResult(Result<int>.Failure(
                "Audit Group not found.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tAuditGroup.AuditGroupID != entity.AuditGroupID)
            return Task.FromResult(Result<int>.Failure(
                "Audit Group ID URL does not match the ID in request body.",
                ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tAuditGroup.AuditGroupName = entity.AuditGroupName;
        tAuditGroup.Comments = entity.Comments;
        tAuditGroup.Active = entity.Active;
        tAuditGroup.LastUpdated = entity.LastUpdated;
        tAuditGroup.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue, $"Audit Group with name '{entity.AuditGroupName}' successfully updated."));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "Audit Group not found.",
                    ErrorCodes.NotFound));
            else
                return Task.FromResult(Result<int>.Failure(
                    "Concurrency error occurred",
                    ErrorCodes.ConcurrencyError, 
                    ex.Message));
        }
        catch(Exception ex)
        {
            return Task.FromResult(Result<int>.Failure(
                "Update failed",
                ErrorCodes.UpdateFailed,
                ex.Message));
        }
    }

    public async Task<Result<int>> UpdateAsync(int id, AuditGroup entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Fetch existing tracked entity
        var tAuditGroup = await GetByIdAsync(id);

        if(tAuditGroup is null)
            return Result<int>.Failure(
                "Audit Group not found.",
                ErrorCodes.NotFound);

        if(tAuditGroup.AuditGroupID != entity.AuditGroupID)
            return Result<int>.Failure(
                "Audit Group ID URL does not match the ID in request body.",
                ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tAuditGroup.AuditGroupName = entity.AuditGroupName;
        tAuditGroup.Comments = entity.Comments;
        tAuditGroup.Active = entity.Active;
        tAuditGroup.LastUpdated = entity.LastUpdated;
        tAuditGroup.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"Audit Group with name '{entity.AuditGroupName}' successfully updated.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "Audit Group not found.",
                    ErrorCodes.NotFound);
            else
                return Result<int>.Failure(
                    "Concurrency error occurred",
                    ErrorCodes.ConcurrencyError,
                    ex.Message);
        }
        catch(Exception ex)
        {
            return Result<int>.Failure(
                "Update failed",
                ErrorCodes.UpdateFailed,
                ex.Message);
        }
    }

    #region Helpers
    /// <summary>
    /// Populates the parameters for the stored procedure based on the entity properties and the parameter definitions
    /// </summary>
    /// <param name="entity">The audit group entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(AuditGroup entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@AuditGroupID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@AuditGroup":
                    tParameter.Value = entity.AuditGroupName;
                    break;

                case "@Comments":
                    tParameter.Value = entity.Comments;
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
    /// Generates insert Sql Parameters for a new AuditGroupName
    /// </summary>
    /// <param name="auditGroup">AuditGroupName</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(AuditGroup auditGroup)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@AuditGroupName", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = auditGroup.AuditGroupName},
            new SqlParameter("@Comments", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = auditGroup.Comments},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = DateTime.Now},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = auditGroup.UpdatedBy},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = auditGroup.Active},
            new SqlParameter("@AuditGroupID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.AuditGroup.Any(e => e.AuditGroupID == id);
    }

    private bool Exists(string auditGroupName)
    {
        return mDbContext.AuditGroup.Any(e => EF.Functions.Like(e.AuditGroupName, $"%{auditGroupName}%"));
    }
    #endregion

    #endregion
}
