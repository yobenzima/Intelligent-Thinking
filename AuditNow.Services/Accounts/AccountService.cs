using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Data;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.Accounts;

public partial class AccountService : IEntityService<Account>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public AccountService(IEventPublisher eventPublisher, AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Account entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Account.Find(entity.AccountID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Account with ID {entity.AccountID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.AccountID != entity.AccountID)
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

    public async Task<Result<int>> DeleteAsync(Account entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Account.FindAsync(entity.AccountID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Account with ID {entity.AccountID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.AccountID != entity.AccountID)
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

    public IList<Account> GetAll()
    {
        var tQuery = mDbContext.Account
                     .OrderBy(act => act.AccountID)
                     .ThenBy(act => act.AccountName);

        var tAccounts = tQuery.ToList();

        return tAccounts;
    }

    public IPagedList<Account> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Account> tQuery = mDbContext.Account
                     .OrderBy(act => act.AccountID)
                     .ThenBy(act => act.AccountName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Account ORDER BY AccountID, AccountName
         */
        //var tAccounts = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Account WHERE Active = 1 ORDER BY AccountID, AccountName
         */
        if(!showHidden)
            tQuery = (IOrderedQueryable<Account>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Account>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IList<Account>> GetAllAsync()
    {
        var tQuery = mDbContext.Account
                     .OrderBy(act => act.AccountID)
                     .ThenBy(act => act.AccountName);

        var tAccounts = await tQuery.ToListAsync();

        return tAccounts;
    }

    public async Task<IPagedList<Account>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Account> tQuery = mDbContext.Account
                     .OrderBy(act => act.AccountID)
                     .ThenBy(act => act.AccountName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Account ORDER BY AccountID, AccountName
         */
        //var tAccounts = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Account WHERE Active = 1 ORDER BY AccountID, AccountName
         */
        if(!showHidden)
            tQuery = (IOrderedQueryable<Account>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Account>(tItems, pageIndex, pageSize, tTotal);
    }

    public Account? GetById(int id)
    {
        if(id <= 0)
            return null;

        return mDbContext.Account.Find(id);
    }

    public async Task<Account?> GetByIdAsync(int id)
    {
        if(id <= 0)
            return null;

        return await mDbContext.Account.FindAsync(id);
    }

    public IList<Account> GetByIds(int[] ids)
    {
        var tQuery = mDbContext.Account;
        return tQuery.Where(act => ids.Contains(act.AccountID)).ToList();
    }

    public async Task<IList<Account>> GetByIdsAsync(int[] ids)
    {
        var tQuery = mDbContext.Account;
        return tQuery.Where(act => ids.Contains(act.AccountID)).ToList();
    }

    public Task<Result<int>> Insert(Account entity)
    {
        // Check for duplicate name
        if(entity.AccountName is not null && Exists(entity.AccountName))
            return Task.FromResult(Result<int>.Failure(
                $"Account with name '{entity.AccountName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_AccountInsert {tFinalParams}";        

        try
        {
            _ = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@AccountID");
            int tEntityId = -1; // Execution failed, default value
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

    public async Task<Result<int>> InsertAsync(Account entity)
    {
        // Check for duplicate name
        if(entity.AccountName is not null && Exists(entity.AccountName))
            return Result<int>.Failure(
                $"Account with name '{entity.AccountName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_AccountInsert {tFinalParams}";

        try
        {
            _ = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@AccountID");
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

    public Task<Result<int>> Update(int id, Account entity)
    {
        var tAccount = GetById(id);

        if(tAccount is null)
            return Task.FromResult(Result<int>.Failure(
                "Account not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tAccount.AccountID != entity.AccountID)
            return Task.FromResult(Result<int>.Failure(
                "Account ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Indicate entity has been modified
        //mDbContext.Entry(entity).State = EntityState.Modified;
        // Update properties of the tracked entity
        tAccount.AccountName = entity.AccountName;
        tAccount.AccountID = entity.AccountID;
        tAccount.AccountGroupID = entity.AccountGroupID;
        tAccount.Active = entity.Active;
        tAccount.LastUpdated = entity.LastUpdated;
        tAccount.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            // Successful update if return value > 0 and publish event
            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "Account not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Account entity)
    {
        var tAccount = await GetByIdAsync(id);

        if(tAccount is null)
            return Result<int>.Failure(
                "Account not found.",
                 ErrorCodes.NotFound);

        if(tAccount.AccountID != entity.AccountID)
            return Result<int>.Failure(
                "Account ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Indicate entity has been modified
        //mDbContext.Entry(entity).State = EntityState.Modified;
        // Update properties of the tracked entity
        tAccount.AccountName = entity.AccountName;
        tAccount.AccountID = entity.AccountID;
        tAccount.AccountGroupID = entity.AccountGroupID;
        tAccount.Active = entity.Active;
        tAccount.LastUpdated = entity.LastUpdated;
        tAccount.UpdatedBy = entity.UpdatedBy;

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
                    "Account not found.",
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
    /// Generates insert Sql Parameters for a new account
    /// </summary>
    /// <param name="account">Audit</param>
    /// <returns>List of </returns>
    private List<SqlParameter> GenerateInsertParameter(Account account)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@AccountGroupID", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = account.AccountID},
            new SqlParameter("@AccountName", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = account.AccountName},
            new SqlParameter("@ParentAccountID", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = account.ParentAccountID},
            new SqlParameter("@Logo", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = account.Logo},
            new SqlParameter("@LogoPath", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = account.LogoPath},
            new SqlParameter("@Telephone", SqlDbType.Bit){ Direction = ParameterDirection.Input, Value = account.Telephone},
            new SqlParameter("@Fax", SqlDbType.Bit){ Direction = ParameterDirection.Input, Value = account.Fax},
            new SqlParameter("@Email", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = account.Email},
            new SqlParameter("@Website", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = account.Website},
            new SqlParameter("@Address1", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = account.Address1},
            new SqlParameter("@Address2", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = account.Address2},
            new SqlParameter("@Address3", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = account.Address3},
            new SqlParameter("@Address4", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = account.Address4},
            new SqlParameter("@PostCode", SqlDbType.VarChar){ Direction = ParameterDirection.Input, Value = account.PostCode},
            new SqlParameter("@DateRange", SqlDbType.Int){ Direction = ParameterDirection.Input, Value = account.DateRange},
            new SqlParameter("@UpdatedBy", SqlDbType.VarChar) { Direction = ParameterDirection.Input,  Value = account.UpdatedBy },
            new SqlParameter("@Active", SqlDbType.Bit) { Direction = ParameterDirection.Input, Value = account.Active },
            new SqlParameter("@AccountID", SqlDbType.Int) { Direction = ParameterDirection.Output},
        };

        return tParameters;
    }
    private string ParseParameters(string procedureName, List<SqlParameter> parameters)
    {
        string[] tParamsFragments = new string[parameters.Count];
        for(int i = 0; i < tParamsFragments.Length; i++)
            tParamsFragments[i] = string.Format("{{{0}}}", i);

        string tCmdString = string.Format("{0} {1}", procedureName, string.Join(", ", tParamsFragments));

        return tCmdString;
    }
    /// <summary>
    /// Check if specific entity exists
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private bool Exists(int id)
    {
        return mDbContext.Account.Any(e => e.AccountID == id);
    }

    private bool Exists(string accountName)
    {
        return mDbContext.Account.Any(e => EF.Functions.Like(e.AccountName, $"%{accountName}%"));
    }

    #endregion

    #endregion
}
