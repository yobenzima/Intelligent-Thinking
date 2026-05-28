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

public class DistributionListContactService : IEntityService<DistributionListContact>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public DistributionListContactService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(DistributionListContact entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.DistributionListContact.Find(entity.DistributionListContactID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Distribution List Contact with ID {entity.DistributionListContactID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.DistributionListContactID != entity.DistributionListContactID)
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

    public async Task<Result<int>> DeleteAsync(DistributionListContact entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.DistributionListContact.FindAsync(entity.DistributionListContactID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Distribution List Contact with ID {entity.DistributionListContactID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.DistributionListContactID != entity.DistributionListContactID)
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

    public DistributionListContact? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tDistributionListContact = mDbContext.DistributionListContact.Find(id);

        if(tDistributionListContact is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tDistributionListContact;
    }

    public async Task<DistributionListContact?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tDistributionListContact = await mDbContext.DistributionListContact.FindAsync(id);

        if(tDistributionListContact is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tDistributionListContact;
    }

    public IList<DistributionListContact> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<DistributionListContact> tDistributionListContacts = new();
        foreach(var tId in ids)
        {
            var tDistributionListContact = mDbContext.DistributionListContact.Find(tId);
            if(tDistributionListContact is not null)
                tDistributionListContacts.Add(tDistributionListContact);
        }
        return tDistributionListContacts;
    }

    public async Task<IList<DistributionListContact>> GetAllAsync()
    {
        var tQuery = mDbContext.DistributionListContact
                     .OrderBy(dlc => dlc.DistributionListContactID)
                     .ThenBy(dlc => dlc.DistributionListID);

        var tDistributionListContacts = await tQuery.ToListAsync();

        return tDistributionListContacts;
    }

    public IList<DistributionListContact> GetAll()
    {
        var tQuery = mDbContext.DistributionListContact
                     .OrderBy(dlc => dlc.DistributionListContactID)
                     .ThenBy(dlc => dlc.DistributionListID);

        var tDistributionListContacts = tQuery.ToList();

        return tDistributionListContacts;
    }

    public IPagedList<DistributionListContact> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.DistributionListContact
                     .OrderBy(dlc => dlc.DistributionListContactID)
                     .ThenBy(dlc => dlc.DistributionListID);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM DistributionListContact ORDER BY DistributionListContactID, DistributionListID
         */
        //var tDistributionListContacts = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM DistributionListContact WHERE Active = 1 ORDER BY DistributionListContactID, DistributionListID
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<DistributionListContact>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<DistributionListContact>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<DistributionListContact>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<DistributionListContact> tQuery = mDbContext.DistributionListContact
                     .OrderBy(dlc => dlc.DistributionListContactID)
                     .ThenBy(dlc => dlc.DistributionListID);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM DistributionListContact ORDER BY DistributionListContactID, DistributionListID
         */
        //var tDistributionListContacts = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM DistributionListContact WHERE Active = 1 ORDER BY DistributionListContactID, DistributionListID
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<DistributionListContact>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<DistributionListContact>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(DistributionListContact entity)
    {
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
        string tInsertSQL = $"EXEC sproc_InsertDistributionListContact {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@DistributionListContactID");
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

    public async Task<Result<int>> InsertAsync(DistributionListContact entity)
    {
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

        string tInsertSQL = $"EXEC sproc_InsertDistributionListContact {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@DistributionListContactID");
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

    public Task<Result<int>> Update(int id, DistributionListContact entity)
    {
        // Fetch existing entity
        var tDistributionListContact = GetById(id);

        if(tDistributionListContact is null)
            return Task.FromResult(Result<int>.Failure(
                "Distribution List Contact not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tDistributionListContact.DistributionListContactID != entity.DistributionListContactID)
            return Task.FromResult(Result<int>.Failure(
                "Distribution List Contact ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tDistributionListContact.DistributionListID = entity.DistributionListID;
        tDistributionListContact.ContactID = entity.ContactID;
        tDistributionListContact.UserID = entity.UserID;
        tDistributionListContact.Active = entity.Active;
        tDistributionListContact.LastUpdated = entity.LastUpdated;
        tDistributionListContact.UpdatedBy = entity.UpdatedBy;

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
                    "Distribution List Contact not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, DistributionListContact entity)
    {
        // Fetch existing tracked entity
        var tDistributionListContact = await GetByIdAsync(id);

        if(tDistributionListContact is null)
            return Result<int>.Failure(
                "Distribution List Contact not found.",
                 ErrorCodes.NotFound);

        if(tDistributionListContact.DistributionListContactID != entity.DistributionListContactID)
            return Result<int>.Failure(
                "Distribution List Contact ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tDistributionListContact.DistributionListID = entity.DistributionListID;
        tDistributionListContact.ContactID = entity.ContactID;
        tDistributionListContact.UserID = entity.UserID;
        tDistributionListContact.Active = entity.Active;
        tDistributionListContact.LastUpdated = entity.LastUpdated;
        tDistributionListContact.UpdatedBy = entity.UpdatedBy;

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
                    "Distribution List Contact not found.",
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
    /// Generates insert Sql Parameters for a new DistributionListContact
    /// </summary>
    /// <param name="distributionListContact">DistributionListContact</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(DistributionListContact distributionListContact)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@DistributionListID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Input, Value = distributionListContact.DistributionListID },
            new SqlParameter("@ContactID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Input, Value = distributionListContact.ContactID },
            new SqlParameter("@UserID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Input, Value = distributionListContact.UserID },
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime) { Direction = System.Data.ParameterDirection.Input, Value = distributionListContact.LastUpdated },
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar, 25) { Direction = System.Data.ParameterDirection.Input, Value = (object?)distributionListContact.UpdatedBy ?? DBNull.Value },
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = distributionListContact.Active },
            new SqlParameter("@DistributionListContactID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.DistributionListContact.Any(e => e.DistributionListContactID == id);
    }
    #endregion

    #endregion
}
