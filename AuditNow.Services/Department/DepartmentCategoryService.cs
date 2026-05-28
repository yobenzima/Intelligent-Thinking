using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.Department;

public class DepartmentCategoryService : IEntityService<DepartmentCategory>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public DepartmentCategoryService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(DepartmentCategory entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.DepartmentCategory.Find(entity.DepartmentCategoryID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Department Category with ID {entity.DepartmentCategoryID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.DepartmentCategoryID != entity.DepartmentCategoryID)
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

    public async Task<Result<int>> DeleteAsync(DepartmentCategory entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.DepartmentCategory.FindAsync(entity.DepartmentCategoryID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Department Category with ID {entity.DepartmentCategoryID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.DepartmentCategoryID != entity.DepartmentCategoryID)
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

    public DepartmentCategory? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tDepartmentCategory = mDbContext.DepartmentCategory.Find(id);

        if(tDepartmentCategory is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tDepartmentCategory;
    }

    public async Task<DepartmentCategory?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tDepartmentCategory = await mDbContext.DepartmentCategory.FindAsync(id);

        if(tDepartmentCategory is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tDepartmentCategory;
    }

    public IList<DepartmentCategory> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<DepartmentCategory> tDepartmentCategories = new();
        foreach(var tId in ids)
        {
            var tDepartmentCategory = mDbContext.DepartmentCategory.Find(tId);
            if(tDepartmentCategory is not null)
                tDepartmentCategories.Add(tDepartmentCategory);
        }
        return tDepartmentCategories;
    }

    public async Task<IList<DepartmentCategory>> GetAllAsync()
    {
        var tQuery = mDbContext.DepartmentCategory
                     .OrderBy(dc => dc.DepartmentCategoryID)
                     .ThenBy(dc => dc.DepartmentID);

        var tDepartmentCategories = await tQuery.ToListAsync();

        return tDepartmentCategories;
    }

    public IList<DepartmentCategory> GetAll()
    {
        var tQuery = mDbContext.DepartmentCategory
                     .OrderBy(dc => dc.DepartmentCategoryID)
                     .ThenBy(dc => dc.DepartmentID);

        var tDepartmentCategories = tQuery.ToList();

        return tDepartmentCategories;
    }

    public IPagedList<DepartmentCategory> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.DepartmentCategory
                     .OrderBy(dc => dc.DepartmentCategoryID)
                     .ThenBy(dc => dc.DepartmentID);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM DepartmentCategory ORDER BY DepartmentCategoryID, DepartmentID
         */
        //var tDepartmentCategories = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM DepartmentCategory WHERE Active = 1 ORDER BY DepartmentCategoryID, DepartmentID
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<DepartmentCategory>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<DepartmentCategory>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<DepartmentCategory>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<DepartmentCategory> tQuery = mDbContext.DepartmentCategory
                     .OrderBy(dc => dc.DepartmentCategoryID)
                     .ThenBy(dc => dc.DepartmentID);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM DepartmentCategory ORDER BY DepartmentCategoryID, DepartmentID
         */
        //var tDepartmentCategories = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM DepartmentCategory WHERE Active = 1 ORDER BY DepartmentCategoryID, DepartmentID
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<DepartmentCategory>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<DepartmentCategory>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(DepartmentCategory entity)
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
        string tInsertSQL = $"EXEC sproc_DepartmentCategoryInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@DepartmentCategoryID");
            // Check if output parameter has value and assign to tEntityId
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

    public async Task<Result<int>> InsertAsync(DepartmentCategory entity)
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
        string tInsertSQL = $"EXEC sproc_DepartmentCategoryInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@DepartmentCategoryID");
            // Check if output parameter has value and assign to tEntityId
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

    public Task<Result<int>> Update(int id, DepartmentCategory entity)
    {
        // Fetch existing entity
        var tDepartmentCategory = GetById(id);

        if(tDepartmentCategory is null)
            return Task.FromResult(Result<int>.Failure(
                "Department Category not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tDepartmentCategory.DepartmentCategoryID != entity.DepartmentCategoryID)
            return Task.FromResult(Result<int>.Failure(
                "Department Category ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tDepartmentCategory.DepartmentID = entity.DepartmentID;
        tDepartmentCategory.CategoryID = entity.CategoryID;
        tDepartmentCategory.Active = entity.Active;
        tDepartmentCategory.LastUpdated = entity.LastUpdated;
        tDepartmentCategory.UpdatedBy = entity.UpdatedBy;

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
                    "Department Category not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, DepartmentCategory entity)
    {
        // Fetch existing tracked entity
        var tDepartmentCategory = await GetByIdAsync(id);

        if(tDepartmentCategory is null)
            return Result<int>.Failure(
                "Department Category not found.",
                 ErrorCodes.NotFound);

        if(tDepartmentCategory.DepartmentCategoryID != entity.DepartmentCategoryID)
            return Result<int>.Failure(
                "Department Category ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tDepartmentCategory.DepartmentID = entity.DepartmentID;
        tDepartmentCategory.CategoryID = entity.CategoryID;
        tDepartmentCategory.Active = entity.Active;
        tDepartmentCategory.LastUpdated = entity.LastUpdated;
        tDepartmentCategory.UpdatedBy = entity.UpdatedBy;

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
                    "Department Category not found.",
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
    /// Generates insert Sql Parameters for a new Department Category
    /// </summary>
    /// <param name="departmentCategory">Department Category</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(DepartmentCategory departmentCategory)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@DepartmentID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = departmentCategory.DepartmentID},
            new SqlParameter("@CategoryID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = departmentCategory.CategoryID},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.NVarChar, 256){ Direction = System.Data.ParameterDirection.Input, Value = (object?)departmentCategory.UpdatedBy ?? DBNull.Value},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime2){ Direction = System.Data.ParameterDirection.Input, Value = departmentCategory.LastUpdated},
            new SqlParameter("@Active", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = departmentCategory.Active},
            new SqlParameter("@DepartmentCategoryID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.DepartmentCategory.Any(e => e.DepartmentCategoryID == id);
    }
    #endregion

    #endregion
}
