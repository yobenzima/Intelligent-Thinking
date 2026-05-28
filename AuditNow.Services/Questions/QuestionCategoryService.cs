using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.Questions;

public class QuestionCategoryService : IEntityService<QuestionCategory>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public QuestionCategoryService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(QuestionCategory entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.QuestionCategory.Find(entity.QuestionCategoryID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Question Category with ID {entity.QuestionCategoryID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.QuestionCategoryID != entity.QuestionCategoryID)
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

    public async Task<Result<int>> DeleteAsync(QuestionCategory entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.QuestionCategory.FindAsync(entity.QuestionCategoryID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Question Category with ID {entity.QuestionCategoryID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.QuestionCategoryID != entity.QuestionCategoryID)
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

    public QuestionCategory? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tQuestionCategory = mDbContext.QuestionCategory.Find(id);

        if(tQuestionCategory is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tQuestionCategory;
    }

    public async Task<QuestionCategory?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tQuestionCategory = await mDbContext.QuestionCategory.FindAsync(id);

        if(tQuestionCategory is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tQuestionCategory;
    }

    public IList<QuestionCategory> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<QuestionCategory> tQuestionCategories = new();
        foreach(var tId in ids)
        {
            var tQuestionCategory = mDbContext.QuestionCategory.Find(tId);
            if(tQuestionCategory is not null)
                tQuestionCategories.Add(tQuestionCategory);
        }
        return tQuestionCategories;
    }

    public async Task<IList<QuestionCategory>> GetAllAsync()
    {
        var tQuery = mDbContext.QuestionCategory
                     .OrderBy(qc => qc.QuestionCategoryID)
                     .ThenBy(qc => qc.QuestionCategoryName);

        var tQuestionCategories = await tQuery.ToListAsync();

        return tQuestionCategories;
    }

    public IList<QuestionCategory> GetAll()
    {
        var tQuery = mDbContext.QuestionCategory
                     .OrderBy(qc => qc.QuestionCategoryID)
                     .ThenBy(qc => qc.QuestionCategoryName);

        var tQuestionCategories = tQuery.ToList();

        return tQuestionCategories;
    }

    public IPagedList<QuestionCategory> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.QuestionCategory
                     .OrderBy(qc => qc.QuestionCategoryID)
                     .ThenBy(qc => qc.QuestionCategoryName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM QuestionCategory ORDER BY QuestionCategoryID, QuestionCategoryName
         */
        //var tQuestionCategories = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM QuestionCategory WHERE Active = 1 ORDER BY QuestionCategoryID, QuestionCategoryName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<QuestionCategory>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<QuestionCategory>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<QuestionCategory>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<QuestionCategory> tQuery = mDbContext.QuestionCategory
                     .OrderBy(qc => qc.QuestionCategoryID)
                     .ThenBy(qc => qc.QuestionCategoryName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM QuestionCategory ORDER BY QuestionCategoryID, QuestionCategoryName
         */
        //var tQuestionCategories = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM QuestionCategory WHERE Active = 1 ORDER BY QuestionCategoryID, QuestionCategoryName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<QuestionCategory>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<QuestionCategory>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(QuestionCategory entity)
    {
        // Check for duplicate name
        if(entity.QuestionCategoryName is not null && Exists(entity.QuestionCategoryName))
            return Task.FromResult(Result<int>.Failure(
                $"Question Category with name '{entity.QuestionCategoryName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_QuestionCategoryInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@QuestionCategoryID");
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

    public async Task<Result<int>> InsertAsync(QuestionCategory entity)
    {
        // Check for duplicate name
        if(entity.QuestionCategoryName is not null && Exists(entity.QuestionCategoryName))
            return Result<int>.Failure(
                $"Question Category with name '{entity.QuestionCategoryName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_QuestionCategoryInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@QuestionCategoryID");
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

    public Task<Result<int>> Update(int id, QuestionCategory entity)
    {
        // Fetch existing entity
        var tQuestionCategory = GetById(id);

        if(tQuestionCategory is null)
            return Task.FromResult(Result<int>.Failure(
                "Question Category not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tQuestionCategory.QuestionCategoryID != entity.QuestionCategoryID)
            return Task.FromResult(Result<int>.Failure(
                "Question Category ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tQuestionCategory.QuestionCategoryName = entity.QuestionCategoryName;
        tQuestionCategory.ParentCategoryID = entity.ParentCategoryID;
        tQuestionCategory.Passmark = entity.Passmark;
        tQuestionCategory.Comments = entity.Comments;
        tQuestionCategory.RiskPriorityTypeID = entity.RiskPriorityTypeID;
        tQuestionCategory.RiskID = entity.RiskID;
        tQuestionCategory.Priority = entity.Priority;
        tQuestionCategory.ImpactLevel = entity.ImpactLevel;
        tQuestionCategory.Active = entity.Active;
        tQuestionCategory.LastUpdated = entity.LastUpdated;
        tQuestionCategory.UpdatedBy = entity.UpdatedBy;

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
                    "Question Category not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, QuestionCategory entity)
    {
        // Fetch existing tracked entity
        var tQuestionCategory = await GetByIdAsync(id);

        if(tQuestionCategory is null)
            return Result<int>.Failure(
                "Question Category not found.",
                 ErrorCodes.NotFound);

        if(tQuestionCategory.QuestionCategoryID != entity.QuestionCategoryID)
            return Result<int>.Failure(
                "Question Category ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tQuestionCategory.QuestionCategoryName = entity.QuestionCategoryName;
        tQuestionCategory.ParentCategoryID = entity.ParentCategoryID;
        tQuestionCategory.Passmark = entity.Passmark;
        tQuestionCategory.Comments = entity.Comments;
        tQuestionCategory.RiskPriorityTypeID = entity.RiskPriorityTypeID;
        tQuestionCategory.RiskID = entity.RiskID;
        tQuestionCategory.Priority = entity.Priority;
        tQuestionCategory.ImpactLevel = entity.ImpactLevel;
        tQuestionCategory.Active = entity.Active;
        tQuestionCategory.LastUpdated = entity.LastUpdated;
        tQuestionCategory.UpdatedBy = entity.UpdatedBy;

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
                    "Question Category not found.",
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
    /// Generates insert Sql Parameters for a new Question Category
    /// </summary>
    /// <param name="questionCategory">Question Category</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(QuestionCategory questionCategory)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@QuestionCategory", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.QuestionCategoryName},
            new SqlParameter("@ParentCategoryID", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.ParentCategoryID},
            new SqlParameter("@Passmark", System.Data.SqlDbType.Decimal){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.Passmark},
            new SqlParameter("@Comments", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.Comments},
            new SqlParameter("@RiskPriorityTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.RiskPriorityTypeID},
            new SqlParameter("@RiskID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.RiskID},
            new SqlParameter("@Priority", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.Priority},
            new SqlParameter("@ImpactLevel", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.ImpactLevel},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.UpdatedBy},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = questionCategory.Active},
            new SqlParameter("@QuestionCategoryID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.QuestionCategory.Any(e => e.QuestionCategoryID == id);
    }

    private bool Exists(string questionCategoryName)
    {
        return mDbContext.QuestionCategory.Any(e => EF.Functions.Like(e.QuestionCategoryName, $"%{questionCategoryName}%"));
    }

    #endregion

    #endregion
}
