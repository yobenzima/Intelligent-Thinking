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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Accounts;

public class AccountGroupService : IEntityService<AccountGroup>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public AccountGroupService(IEventPublisher eventPublisher, AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(AccountGroup entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.AccountGroup.Find(entity.AccountGroupID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Account Group with ID {entity.AccountGroupID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.AccountGroupID != entity.AccountGroupID)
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

    public async Task<Result<int>> DeleteAsync(AccountGroup entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.AccountGroup.FindAsync(entity.AccountGroupID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Account Group with ID {entity.AccountGroupID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.AccountGroupID != entity.AccountGroupID)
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

    public IList<AccountGroup> GetAll()
    {
        var tQuery = mDbContext.AccountGroup
                     .OrderBy(acg => acg.AccountGroupID)
                     .ThenBy(acg => acg.AccountGroupName);

        var tAccountGroups = tQuery.ToList();

        return tAccountGroups;
    }

    public IPagedList<AccountGroup> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<AccountGroup> tQuery = mDbContext.AccountGroup
                     .OrderBy(acg => acg.AccountGroupID)
                     .ThenBy(acg => acg.AccountGroupName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM AccountGroup ORDER BY AccountGroupID, AccountGroupName
         */
        //var tAccountGroups = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM AccountGroup WHERE Active = 1 ORDER BY AccountGroupID, AccountGroupName
         */
        if(!showHidden)
            tQuery = (IOrderedQueryable<AccountGroup>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<AccountGroup>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IList<AccountGroup>> GetAllAsync()
    {
        var tQuery = mDbContext.AccountGroup
                     .OrderBy(acg => acg.AccountGroupID)
                     .ThenBy(acg => acg.AccountGroupName);

        var tAccountGroups = await tQuery.ToListAsync();

        return tAccountGroups;
    }

    public async Task<IPagedList<AccountGroup>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<AccountGroup> tQuery = mDbContext.AccountGroup
                     .OrderBy(acg => acg.AccountGroupID)
                     .ThenBy(acg => acg.AccountGroupName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM AccountGroup ORDER BY AccountGroupID, AccountGroupName
         */
        //var tAccountGroups = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM AccountGroup WHERE Active = 1 ORDER BY AccountGroupID, AccountGroupName
         */
        if(!showHidden)
            tQuery = (IOrderedQueryable<AccountGroup>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<AccountGroup>(tItems, pageIndex, pageSize, tTotal);
    }

    public AccountGroup? GetById(int id)
    {
        if(id <= 0)
            return null;

        return mDbContext.AccountGroup.Find(id);
    }

    public async Task<AccountGroup?> GetByIdAsync(int id)
    {
        if(id <= 0)
            return null;

        return await mDbContext.AccountGroup.FindAsync(id);
    }

    public IList<AccountGroup> GetByIds(int[] ids)
    {
        var tQuery = mDbContext.AccountGroup.AsQueryable();
        return tQuery.Where(acg => ids.Contains(acg.AccountGroupID)).ToList();
    }

    public Task<Result<int>> Insert(AccountGroup entity)
    {
        // Check for duplicate Account Group Name
        if(entity.AccountGroupName is not null && Exists(entity.AccountGroupName))
            return Task.FromResult(Result<int>.Failure(
                $"Account Group with name '{entity.AccountGroupName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_AccountGroupInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@AccountGroupID");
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

    public async Task<Result<int>> InsertAsync(AccountGroup entity)
    {
        // Check for duplicate Account Group Name
        if(entity.AccountGroupName is not null && Exists(entity.AccountGroupName))
            return Result<int>.Failure(
                $"Account Group with name '{entity.AccountGroupName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_AccountGroupInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@AccountGroupID");
            // If the stored procedure is designed to return the new ID as an output parameter, we need to retrieve it after execution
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

    public Task<Result<int>> Update(int id, AccountGroup entity)
    {
        // Fetch existing entity
        var tAccountGroup = GetById(id);

        if(tAccountGroup is null)
            return Task.FromResult(Result<int>.Failure(
                "Account Group not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tAccountGroup.AccountGroupID != entity.AccountGroupID)
            return Task.FromResult(Result<int>.Failure(
                "Account Group ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tAccountGroup.AccountGroupName = entity.AccountGroupName;
        tAccountGroup.Comments = entity.Comments;
        tAccountGroup.Active = entity.Active;
        tAccountGroup.LastUpdated = entity.LastUpdated;
        tAccountGroup.UpdatedBy = entity.UpdatedBy;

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
                    "Account Group not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, AccountGroup entity)
    {
        // Fetch existing tracked entity
        var tAccountGroup = await GetByIdAsync(id);

        if(tAccountGroup is null)
            return Result<int>.Failure(
                "Account Group not found.",
                 ErrorCodes.NotFound);

        if(tAccountGroup.AccountGroupID != entity.AccountGroupID)
            return Result<int>.Failure(
                "Account Group ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tAccountGroup.AccountGroupName = entity.AccountGroupName;
        tAccountGroup.Comments = entity.Comments;
        tAccountGroup.Active = entity.Active;
        tAccountGroup.LastUpdated = entity.LastUpdated;
        tAccountGroup.UpdatedBy = entity.UpdatedBy;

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
                    "Account Group not found.",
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
    /// Generates insert Sql Parameters for a new AccountGroup
    /// </summary>
    /// <param name="accountGroup">AccountGroup</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(AccountGroup accountGroup)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@AccountGroupName", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = accountGroup.AccountGroupName},
            new SqlParameter("@Comments", SqlDbType.VarChar) { Direction = ParameterDirection.Input, Value = accountGroup.Comments },
            new SqlParameter("@UpdatedBy", SqlDbType.VarChar) { Direction = ParameterDirection.Input,  Value = accountGroup.UpdatedBy },
            new SqlParameter("@LastUpdated", SqlDbType.DateTime) { Direction = ParameterDirection.Input, Value = accountGroup.LastUpdated },
            new SqlParameter("@Active", SqlDbType.Bit) { Direction = ParameterDirection.Input, Value = accountGroup.Active },
            new SqlParameter("@AccountGroupID", SqlDbType.Int) { Direction = ParameterDirection.Output},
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
        return mDbContext.AccountGroup.Any(e => e.AccountGroupID == id);
    }

    private bool Exists(string accountGroupName)
    {
        return mDbContext.AccountGroup.Any(e => EF.Functions.Like(e.AccountGroupName, $"%{accountGroupName}%"));
    }
    #endregion

    #endregion
}
