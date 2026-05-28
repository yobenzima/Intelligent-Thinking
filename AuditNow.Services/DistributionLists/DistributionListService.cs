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

namespace AuditNow.Services.DistributionLists;

public class DistributionListService : IEntityService<DistributionList>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public DistributionListService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(DistributionList entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.DistributionList.Find(entity.DistributionListID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Distribution List with ID {entity.DistributionListID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.DistributionListID != entity.DistributionListID)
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

    public async Task<Result<int>> DeleteAsync(DistributionList entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.DistributionList.FindAsync(entity.DistributionListID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Distribution List with ID {entity.DistributionListID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.DistributionListID != entity.DistributionListID)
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

    public DistributionList? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tDistributionList = mDbContext.DistributionList.Find(id);

        if(tDistributionList is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tDistributionList;
    }

    public async Task<DistributionList?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tDistributionList = await mDbContext.DistributionList.FindAsync(id);

        if(tDistributionList is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tDistributionList;
    }

    public IList<DistributionList> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<DistributionList> tDistributionLists = new();
        foreach(var tId in ids)
        {
            var tDistributionList = mDbContext.DistributionList.Find(tId);
            if(tDistributionList is not null)
                tDistributionLists.Add(tDistributionList);
        }
        return tDistributionLists;
    }

    public async Task<IList<DistributionList>> GetAllAsync()
    {
        var tQuery = mDbContext.DistributionList
                     .OrderBy(dl => dl.DistributionListID)
                     .ThenBy(dl => dl.DistributionListName);

        var tDistributionLists = await tQuery.ToListAsync();

        return tDistributionLists;
    }

    public IList<DistributionList> GetAll()
    {
        var tQuery = mDbContext.DistributionList
                     .OrderBy(dl => dl.DistributionListID)
                     .ThenBy(dl => dl.DistributionListName);

        var tDistributionLists = tQuery.ToList();

        return tDistributionLists;
    }

    public IPagedList<DistributionList> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.DistributionList
                     .OrderBy(dl => dl.DistributionListID)
                     .ThenBy(dl => dl.DistributionListName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM DistributionList ORDER BY DistributionListID, DistributionListName
         */
        //var tDistributionLists = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM DistributionList WHERE Active = 1 ORDER BY DistributionListID, DistributionListName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<DistributionList>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<DistributionList>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<DistributionList>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<DistributionList> tQuery = mDbContext.DistributionList
                     .OrderBy(dl => dl.DistributionListID)
                     .ThenBy(dl => dl.DistributionListName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM DistributionList ORDER BY DistributionListID, DistributionListName
         */
        //var tDistributionLists = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM DistributionList WHERE Active = 1 ORDER BY DistributionListID, DistributionListName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<DistributionList>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<DistributionList>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(DistributionList entity)
    {
        // Check for duplicate Distribution List Name
        if(entity.DistributionListName is not null && Exists(entity.DistributionListName))
            return Task.FromResult(Result<int>.Failure(
                $"Distribution List with name '{entity.DistributionListName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_InsertDistributionList {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@DistributionListID");
            // If the stored procedure is designed to return the new ID as an output parameter, we need to retrieve it after execution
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

    public async Task<Result<int>> InsertAsync(DistributionList entity)
    {
        // Check for duplicate Distribution List Name
        if(entity.DistributionListName is not null && Exists(entity.DistributionListName))
            return Result<int>.Failure(
                $"Distribution List with name '{entity.DistributionListName}' already exists.",
                ErrorCodes.DuplicateName);

        var tProcedureName = "sproc_InsertDistributionList";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName);       
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @DistributionListID OUTPUT, @DistributionList, @Description, @UpdatedBy, @Active";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@DistributionListID");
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

    public Task<Result<int>> Update(int id, DistributionList entity)
    {
        // Fetch existing entity
        var tDistributionList = GetById(id);

        if(tDistributionList is null)
            return Task.FromResult(Result<int>.Failure(
                "Distribution List not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tDistributionList.DistributionListID != entity.DistributionListID)
            return Task.FromResult(Result<int>.Failure(
                "Distribution List ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tDistributionList.DistributionListName = entity.DistributionListName;
        tDistributionList.Description = entity.Description;
        tDistributionList.Active = entity.Active;
        tDistributionList.LastUpdated = entity.LastUpdated;
        tDistributionList.UpdatedBy = entity.UpdatedBy;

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
                    "Distribution List not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, DistributionList entity)
    {
        // Fetch existing tracked entity
        var tDistributionList = await GetByIdAsync(id);

        if(tDistributionList is null)
            return Result<int>.Failure(
                "Distribution List not found.",
                 ErrorCodes.NotFound);

        if(tDistributionList.DistributionListID != entity.DistributionListID)
            return Result<int>.Failure(
                "Distribution List ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tDistributionList.DistributionListName = entity.DistributionListName;
        tDistributionList.Description = entity.Description;
        tDistributionList.Active = entity.Active;
        tDistributionList.LastUpdated = entity.LastUpdated;
        tDistributionList.UpdatedBy = entity.UpdatedBy;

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
                    "Distribution List not found.",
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
    /// <param name="entity">The distribution list entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(DistributionList entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@DistributionListID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@DistributionList":
                    tParameter.Value = (object?)entity.DistributionListName ?? DBNull.Value;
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
    /// Generates insert Sql Parameters for a new DistributionList
    /// </summary>
    /// <param name="distributionList">DistributionList</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(DistributionList distributionList)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@DistributionList", System.Data.SqlDbType.VarChar, 200) { Direction = System.Data.ParameterDirection.Input, Value = distributionList.DistributionListName },
            new SqlParameter("@Description", System.Data.SqlDbType.VarChar, 500) { Direction = System.Data.ParameterDirection.Input, Value = (object?)distributionList.Description ?? DBNull.Value },
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime) { Direction = System.Data.ParameterDirection.Input, Value = distributionList.LastUpdated },
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar, 25) { Direction = System.Data.ParameterDirection.Input, Value = (object?)distributionList.UpdatedBy ?? DBNull.Value },
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = distributionList.Active },
            new SqlParameter("@DistributionListID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.DistributionList.Any(e => e.DistributionListID == id);
    }

    private bool Exists(string distributionListName)
    {
        return mDbContext.DistributionList.Any(e => EF.Functions.Like(e.DistributionListName, $"%{distributionListName}%"));
    }
    #endregion

    #endregion
}
