using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.Security;

public class UserService : IEntityService<User>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private static readonly Dictionary<string, SqlParameter[]> mParameterCache = new();
    #endregion

    #region Ctor
    public UserService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(User entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.User.Find(entity.UserID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"User with ID {entity.UserID} does not exist.",
                ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.UserID != entity.UserID)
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

    public async Task<Result<int>> DeleteAsync(User entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.User.FindAsync(entity.UserID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"User with ID {entity.UserID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.UserID != entity.UserID)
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
        return Result<int>.Success(tRowsAffected, $"User with name {entity.UserName} has been deactivated.");
    }

    public User? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tUser = mDbContext.User.Find(id);

        if(tUser is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tUser;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tUser = await mDbContext.User.FindAsync(id);

        if(tUser is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tUser;
    }

    public IList<User> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<User> tUsers = new();
        foreach(var tId in ids)
        {
            var tUser = mDbContext.User.Find(tId);
            if(tUser is not null)
                tUsers.Add(tUser);
        }
        return tUsers;
    }

    public async Task<IList<User>> GetAllAsync()
    {
        var tQuery = mDbContext.User
                     .OrderBy(h => h.FirstName + " " + h.LastName)
                     .ThenBy(h => h.UserID);

        var tUsers = await tQuery.ToListAsync();

        return tUsers;
    }

    public IList<User> GetAll()
    {
        var tQuery = mDbContext.User
                     .OrderBy(h => h.FirstName + " " + h.LastName)
                     .ThenBy(h => h.UserID);

        var tUsers = tQuery.ToList();

        return tUsers;
    }

    public IPagedList<User> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.User
                     .OrderBy(h => h.FirstName + " " + h.LastName)
                     .ThenBy(h => h.UserID);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM User ORDER BY UserID, Name
         */
        //var tUsers = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM User WHERE Active = 1 ORDER BY FirstName + ' ' + LastName, UserID
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<User>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<User>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<User>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<User> tQuery = mDbContext.User
                     .OrderBy(h => h.FirstName + " " + h.LastName)
                     .ThenBy(h => h.UserID);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM User ORDER BY UserID, Name
         */
        //var tUsers = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM User WHERE Active = 1 ORDER BY UserID, Name
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<User>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<User>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(User entity)
    {
        // Check for duplicate User Name
        if(entity.Email is not null && Exists(entity.Email))
            return Task.FromResult(Result<int>.Failure(
                $"User with email '{entity.Email}' already exists.",
                ErrorCodes.DuplicateName));

        #region Reference Old Code
        /* Old way of doing it, hardcoding the parameters and their order which is error prone and can get out of sync with the stored procedure
         * Also if the stored procedure changes and we forget to update the code, it can lead to runtime errors that are hard to debug
         * 
         * SQL Executed: EXEC sproc_InsertUser @User OUTPUT, @SQLUser, @SQLPassword, @UpdatedBy, @Active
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
        string tInsertSQL = $"EXEC sproc_InsertUser {tFinalParams}";
        */
        #endregion

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_InsertUser";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @UserID OUTPUT, @User, @SQLUser, @SQLPassword, @UpdatedBy, @Active";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@UserID");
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

            return Task.FromResult(Result<int>.Success(tEntityId, $"User with name '{entity.UserName}' successfully created."));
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

    public async Task<Result<int>> InsertAsync(User entity)
    {
        // Check for duplicate User Name
        if(entity.Email is not null && Exists(entity.Email))
            return Result<int>.Failure(
                $"User with email '{entity.Email}' already exists.",
                ErrorCodes.DuplicateName);

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sproc_UserInsert";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName); // GenerateInsertParameter(entity);      
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} {$"@UserName, @Password, @Hint, @Salutation, @FirstName, @LastName," +
            $"@JobTitle, @ResponsiblePersonID, @Email, @Address1, @Address2, @Address3, @Address4, @PostCode," +
            $"@Telephone, @Fax, @Mobile, @IsAdmin, @RunEmailEngine, @IsAuditor, @IsAuthor, @IsApprover, @IsUser," +
            $"@IsManager, @IsCreateIncident, @ManagerNameID, @HandheldID, @HandheldProfileID, @UserProfileID," +
            $"@IsEqual, @SendEmail, @SendSMS, @CostValue, @AuditDaysBack, @AuditDaysForward, @UpdatedBy,@Active,@UserID OUTPUT"}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tInsertParameters.ToArray());
            var tEntityIdParam = tInsertParameters.FirstOrDefault(p => p.ParameterName == "@UserID");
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

            return Result<int>.Success(tEntityId, $"User with name '{entity.UserName}' successfully created.");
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

    public Task<Result<int>> Update(int id, User entity)
    {
        // Fetch existing entity
        var tUser = GetById(id);

        if(tUser is null)
            return Task.FromResult(Result<int>.Failure(
                "User not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tUser.UserID != entity.UserID)
            return Task.FromResult(Result<int>.Failure(
                "User ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tUser.UserName = entity.UserName;
        tUser.Password = entity.Password;
        tUser.Hint = entity.Hint;
        tUser.Salutation = entity.Salutation;
        tUser.FirstName = entity.FirstName;
        tUser.LastName = entity.LastName;
        tUser.JobTitle = entity.JobTitle;
        tUser.ResponsiblePersonID = entity.ResponsiblePersonID;
        tUser.Email = entity.Email;
        tUser.Address1 = entity.Address1;
        tUser.Address2 = entity.Address2;
        tUser.Address3 = entity.Address3;
        tUser.Address4 = entity.Address4;
        tUser.PostCode = entity.PostCode;
        tUser.Telephone = entity.Telephone;
        tUser.Fax = entity.Fax;
        tUser.Mobile = entity.Mobile;
        tUser.IsAdmin = entity.IsAdmin;
        tUser.RunEmailEngine = entity.RunEmailEngine;
        tUser.IsAuditor = entity.IsAuditor;
        tUser.IsAuthor = entity.IsAuthor;
        tUser.IsApprover = entity.IsApprover;
        tUser.IsUser = entity.IsUser;
        tUser.IsLoggedOn = entity.IsLoggedOn;
        tUser.IsManager = entity.IsManager;
        tUser.IsCreateIncident = entity.IsCreateIncident;
        tUser.IsTakeActions = entity.IsTakeActions;
        tUser.UserProfileID = entity.UserProfileID;
        tUser.HandheldProfileID = entity.HandheldProfileID;
        tUser.ManagerNameID = entity.ManagerNameID;
        tUser.IsEqual = entity.IsEqual;
        tUser.SendEmail = entity.SendEmail;
        tUser.SendSMS = entity.SendSMS;
        tUser.MachineID = entity.MachineID;
        tUser.LastSyncronisation = entity.LastSyncronisation;
        tUser.CostValue = entity.CostValue;
        tUser.AuditDaysBack = entity.AuditDaysBack;
        tUser.AuditDaysForward = entity.AuditDaysForward;
        tUser.LastUpdated = entity.LastUpdated;
        tUser.UpdatedBy = entity.UpdatedBy;
        tUser.Active = entity.Active;
        tUser.ReplID = entity.ReplID;
        tUser.ReportPermissionID = entity.ReportPermissionID;
        tUser.IsPasswordChanged = entity.IsPasswordChanged;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Task.FromResult(Result<int>.Success(tReturnValue, $"User updated {tUser.UserName} successfully."));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "User not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, User entity)
    {
        // Fetch existing tracked entity
        var tUser = await GetByIdAsync(id);

        if(tUser is null)
            return Result<int>.Failure(
                "User not found.",
                 ErrorCodes.NotFound);

        if(tUser.UserID != entity.UserID)
            return Result<int>.Failure(
                "User ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tUser.UserName = entity.UserName;
        tUser.Password = entity.Password;
        tUser.Hint = entity.Hint;
        tUser.Salutation = entity.Salutation;
        tUser.FirstName = entity.FirstName;
        tUser.LastName = entity.LastName;
        tUser.JobTitle = entity.JobTitle;
        tUser.ResponsiblePersonID = entity.ResponsiblePersonID;
        tUser.Email = entity.Email;
        tUser.Address1 = entity.Address1;
        tUser.Address2 = entity.Address2;
        tUser.Address3 = entity.Address3;
        tUser.Address4 = entity.Address4;
        tUser.PostCode = entity.PostCode;
        tUser.Telephone = entity.Telephone;
        tUser.Fax = entity.Fax;
        tUser.Mobile = entity.Mobile;
        tUser.IsAdmin = entity.IsAdmin;
        tUser.RunEmailEngine = entity.RunEmailEngine;
        tUser.IsAuditor = entity.IsAuditor;
        tUser.IsAuthor = entity.IsAuthor;
        tUser.IsApprover = entity.IsApprover;
        tUser.IsUser = entity.IsUser;
        tUser.IsLoggedOn = entity.IsLoggedOn;
        tUser.IsManager = entity.IsManager;
        tUser.IsCreateIncident = entity.IsCreateIncident;
        tUser.IsTakeActions = entity.IsTakeActions;
        tUser.UserProfileID = entity.UserProfileID;
        tUser.HandheldProfileID = entity.HandheldProfileID;
        tUser.ManagerNameID = entity.ManagerNameID;
        tUser.IsEqual = entity.IsEqual;
        tUser.SendEmail = entity.SendEmail;
        tUser.SendSMS = entity.SendSMS;
        tUser.CostValue = entity.CostValue;
        tUser.AuditDaysBack = entity.AuditDaysBack;
        tUser.AuditDaysForward = entity.AuditDaysForward;
        tUser.LastUpdated = entity.LastUpdated;
        tUser.UpdatedBy = entity.UpdatedBy;
        tUser.Active = entity.Active;
        tUser.ReportPermissionID = entity.ReportPermissionID;
        tUser.IsPasswordChanged = entity.IsPasswordChanged;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();

            //if(tReturnValue > 0)
            //    mEventPublisher?.EntityUpdated(entity);

            return Result<int>.Success(tReturnValue, $"User updated {tUser.UserName} successfully.");
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "User not found.",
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
    /// <param name="entity">The user entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(User entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@UserID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;
                case "@UserName":
                    tParameter.Value = (object?)entity.UserName ?? DBNull.Value;
                    break;
                case "@Password":
                    tParameter.Value = (object?)entity.Password ?? DBNull.Value;
                    break;
                case "@Hint":
                    tParameter.Value = (object?)entity.Hint ?? DBNull.Value;
                    break;
                case "@Salutation":
                    tParameter.Value = (object?)entity.Salutation ?? DBNull.Value;
                    break;
                case "@FirstName":
                    tParameter.Value = (object?)entity.FirstName ?? DBNull.Value;
                    break;
                case "@LastName":
                    tParameter.Value = (object?)entity.LastName ?? DBNull.Value;
                    break;
                case "@JobTitle":
                    tParameter.Value = (object?)entity.JobTitle ?? DBNull.Value;
                    break;
                case "@ResponsiblePersonID":
                    tParameter.Value = (object?)entity.ResponsiblePersonID ?? DBNull.Value;
                    break;
                case "@Email":
                    tParameter.Value = (object?)entity.Email ?? DBNull.Value;
                    break;
                case "@Address1":
                    tParameter.Value = (object?)entity.Address1 ?? DBNull.Value;
                    break;
                case "@Address2":
                    tParameter.Value = (object?)entity.Address2 ?? DBNull.Value;
                    break;
                case "@Address3":
                    tParameter.Value = (object?)entity.Address3 ?? DBNull.Value;
                    break;
                case "@Address4":
                    tParameter.Value = (object?)entity.Address4 ?? DBNull.Value;
                    break;
                case "@PostCode":
                    tParameter.Value = (object?)entity.PostCode ?? DBNull.Value;
                    break;
                case "@Telephone":
                    tParameter.Value = (object?)entity.Telephone ?? DBNull.Value;
                    break;
                case "@Fax":
                    tParameter.Value = (object?)entity.Fax ?? DBNull.Value;
                    break;
                case "@Mobile":
                    tParameter.Value = (object?)entity.Mobile ?? DBNull.Value;
                    break;
                case "@IsAdmin":
                    tParameter.Value = (object?)entity.IsAdmin ?? DBNull.Value;
                    break;
                case "@RunEmailEngine":
                    tParameter.Value = (object?)entity.RunEmailEngine ?? DBNull.Value;
                    break;
                case "@IsAuditor":
                    tParameter.Value = (object?)entity.IsAuditor ?? DBNull.Value;
                    break;
                case "@IsAuthor":
                    tParameter.Value = (object?)entity.IsAuthor ?? DBNull.Value;
                    break;
                case "@IsApprover":
                    tParameter.Value = (object?)entity.IsApprover ?? DBNull.Value;
                    break;
                case "@IsUser":
                    tParameter.Value = (object?)entity.IsUser ?? DBNull.Value;
                    break;
                case "@IsManager":
                    tParameter.Value = (object?)entity.IsManager ?? DBNull.Value;
                    break;
                case "@IsCreateIncident":
                    tParameter.Value = (object?)entity.IsCreateIncident ?? DBNull.Value;
                    break;
                case "@ManagerNameID":
                    tParameter.Value = (object?)entity.ManagerNameID ?? DBNull.Value;
                    break;
                case "@HandheldID":
                    tParameter.Value = DBNull.Value;
                    break;
                case "@HandheldProfileID":
                    tParameter.Value = (object?)entity.HandheldProfileID ?? DBNull.Value;
                    break;
                case "@UserProfileID":
                    tParameter.Value = (object?)entity.UserProfileID ?? DBNull.Value;
                    break;
                case "@IsEqual":
                    tParameter.Value = (object?)entity.IsEqual ?? DBNull.Value;
                    break;
                case "@SendEmail":
                    tParameter.Value = (object?)entity.SendEmail ?? DBNull.Value;
                    break;
                case "@SendSMS":
                    tParameter.Value = (object?)entity.SendEmail ?? DBNull.Value;
                    break;
                case "@CostValue":
                    tParameter.Value = (object?)entity.CostValue ?? DBNull.Value;
                    break;
                case "@AuditDaysBack":
                    tParameter.Value = (object?)entity.AuditDaysBack ?? DBNull.Value;
                    break;
                case "@AuditDaysForward":
                    tParameter.Value = (object?)entity.AuditDaysForward ?? DBNull.Value;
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
    /// Check if specific entity exists
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private bool Exists(int id)
    {
        return mDbContext.User.Any(e => e.UserID == id);
    }

    private bool Exists(string emailAddress)
    {
        return mDbContext.User.Any(e => EF.Functions.Like(e.Email, $"%{emailAddress}%"));
    }
    #endregion

    #endregion
}
