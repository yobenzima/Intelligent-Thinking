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

namespace AuditNow.Services.Incidents;

public class IncidentTitleService : IEntityService<IncidentTitle>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public IncidentTitleService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(IncidentTitle entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.IncidentTitle.Find(entity.IncidentTitleID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Incident Title with ID {entity.IncidentTitleID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.IncidentTitleID != entity.IncidentTitleID)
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

    public async Task<Result<int>> DeleteAsync(IncidentTitle entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.IncidentTitle.FindAsync(entity.IncidentTitleID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Incident Title with ID {entity.IncidentTitleID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.IncidentTitleID != entity.IncidentTitleID)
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

    public IncidentTitle? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tIncidentTitle = mDbContext.IncidentTitle.Find(id);

        if(tIncidentTitle is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tIncidentTitle;
    }

    public async Task<IncidentTitle?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tIncidentTitle = await mDbContext.IncidentTitle.FindAsync(id);

        if(tIncidentTitle is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tIncidentTitle;
    }

    public IList<IncidentTitle> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<IncidentTitle> tIncidentTitles = new();
        foreach(var tId in ids)
        {
            var tIncidentTitle = mDbContext.IncidentTitle.Find(tId);
            if(tIncidentTitle is not null)
                tIncidentTitles.Add(tIncidentTitle);
        }
        return tIncidentTitles;
    }

    public async Task<IList<IncidentTitle>> GetAllAsync()
    {
        var tQuery = mDbContext.IncidentTitle
                     .OrderBy(it => it.IncidentTitleID)
                     .ThenBy(it => it.IncidentTitleName);

        var tIncidentTitles = await tQuery.ToListAsync();

        return tIncidentTitles;
    }

    public IList<IncidentTitle> GetAll()
    {
        var tQuery = mDbContext.IncidentTitle
                     .OrderBy(it => it.IncidentTitleID)
                     .ThenBy(it => it.IncidentTitleName);

        var tIncidentTitles = tQuery.ToList();

        return tIncidentTitles;
    }

    public IPagedList<IncidentTitle> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.IncidentTitle
                     .OrderBy(it => it.IncidentTitleID)
                     .ThenBy(it => it.IncidentTitleName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM IncidentTitle ORDER BY IncidentTitleID, IncidentTitleName
         */
        //var tIncidentTitles = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM IncidentTitle WHERE Active = 1 ORDER BY IncidentTitleID, IncidentTitleName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<IncidentTitle>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<IncidentTitle>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<IncidentTitle>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<IncidentTitle> tQuery = mDbContext.IncidentTitle
                     .OrderBy(it => it.IncidentTitleID)
                     .ThenBy(it => it.IncidentTitleName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM IncidentTitle ORDER BY IncidentTitleID, IncidentTitleName
         */
        //var tIncidentTitles = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM IncidentTitle WHERE Active = 1 ORDER BY IncidentTitleID, IncidentTitleName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<IncidentTitle>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<IncidentTitle>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(IncidentTitle entity)
    {
        // Check for duplicate Incident Title Name
        if(entity.IncidentTitleName is not null && Exists(entity.IncidentTitleName))
            return Task.FromResult(Result<int>.Failure(
                $"Incident Title with name '{entity.IncidentTitleName}' already exists.",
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
        string tInsertSQL = $"EXEC sp_InsertIncidentTitle {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@IncidentTitleID");
            // If the output parameter is found and has a value, assign it to tEntityId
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

    public async Task<Result<int>> InsertAsync(IncidentTitle entity)
    {
        // Check for duplicate Incident Title Name
        if(entity.IncidentTitleName is not null && Exists(entity.IncidentTitleName))
            return Result<int>.Failure(
                $"Incident Title with name '{entity.IncidentTitleName}' already exists.",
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
        string tInsertSQL = $"EXEC sp_InsertIncidentTitle {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@IncidentTitleID");
            // If the output parameter is found and has a value, assign it to tEntityId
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

    public Task<Result<int>> Update(int id, IncidentTitle entity)
    {
        // Fetch existing entity
        var tIncidentTitle = GetById(id);

        if(tIncidentTitle is null)
            return Task.FromResult(Result<int>.Failure(
                "Incident Title not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tIncidentTitle.IncidentTitleID != entity.IncidentTitleID)
            return Task.FromResult(Result<int>.Failure(
                "Incident Title ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tIncidentTitle.IncidentTitleName = entity.IncidentTitleName;
        tIncidentTitle.Description = entity.Description;
        tIncidentTitle.IsOther = entity.IsOther;
        tIncidentTitle.IsiThNkActionIncident = entity.IsiThNkActionIncident;
        tIncidentTitle.Active = entity.Active;
        tIncidentTitle.LastUpdated = entity.LastUpdated;
        tIncidentTitle.UpdatedBy = entity.UpdatedBy;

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
                    "Incident Title not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, IncidentTitle entity)
    {
        // Fetch existing tracked entity
        var tIncidentTitle = await GetByIdAsync(id);

        if(tIncidentTitle is null)
            return Result<int>.Failure(
                "Incident Title not found.",
                 ErrorCodes.NotFound);

        if(tIncidentTitle.IncidentTitleID != entity.IncidentTitleID)
            return Result<int>.Failure(
                "Incident Title ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tIncidentTitle.IncidentTitleName = entity.IncidentTitleName;
        tIncidentTitle.Description = entity.Description;
        tIncidentTitle.IsOther = entity.IsOther;
        tIncidentTitle.IsiThNkActionIncident = entity.IsiThNkActionIncident;
        tIncidentTitle.Active = entity.Active;
        tIncidentTitle.LastUpdated = entity.LastUpdated;
        tIncidentTitle.UpdatedBy = entity.UpdatedBy;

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
                    "Incident Title not found.",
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
    /// Generates insert Sql Parameters for a new IncidentTitle
    /// </summary>
    /// <param name="incidentTitle">IncidentTitle</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(IncidentTitle incidentTitle)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@IncidentTitle", System.Data.SqlDbType.VarChar, 100){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentTitle.IncidentTitleName ?? DBNull.Value},
            new SqlParameter("@Description", System.Data.SqlDbType.VarChar, 500){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentTitle.Description ?? DBNull.Value},
            new SqlParameter("@IsOther", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incidentTitle.IsOther ?? (object)DBNull.Value},
            new SqlParameter("@IsiThNkActionIncident", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incidentTitle.IsiThNkActionIncident ?? (object)DBNull.Value},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar, 25){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incidentTitle.UpdatedBy ?? DBNull.Value},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = incidentTitle.LastUpdated},
            new SqlParameter("@Active", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incidentTitle.Active},
            new SqlParameter("@IncidentTitleID", System.Data.SqlDbType.BigInt){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.IncidentTitle.Any(e => e.IncidentTitleID == id);
    }
    
    private bool Exists(string incidentTitleName)
    {
        return mDbContext.IncidentTitle.Any(e => EF.Functions.Like(e.IncidentTitleName, $"%{incidentTitleName}%"));
    }
    #endregion

    #endregion
}
