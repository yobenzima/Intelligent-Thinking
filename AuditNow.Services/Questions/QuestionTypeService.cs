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

public class QuestionTypeService : IEntityService<QuestionType>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public QuestionTypeService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(QuestionType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.QuestionType.Find(entity.QuestionTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Question Type with ID {entity.QuestionTypeID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.QuestionTypeID != entity.QuestionTypeID)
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

    public async Task<Result<int>> DeleteAsync(QuestionType entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.QuestionType.FindAsync(entity.QuestionTypeID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Question Type with ID {entity.QuestionTypeID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.QuestionTypeID != entity.QuestionTypeID)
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

    public QuestionType? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tQuestionType = mDbContext.QuestionType.Find(id);

        if(tQuestionType is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tQuestionType;
    }

    public async Task<QuestionType?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tQuestionType = await mDbContext.QuestionType.FindAsync(id);

        if(tQuestionType is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tQuestionType;
    }

    public IList<QuestionType> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<QuestionType> tQuestionTypes = new();
        foreach(var tId in ids)
        {
            var tQuestionType = mDbContext.QuestionType.Find(tId);
            if(tQuestionType is not null)
                tQuestionTypes.Add(tQuestionType);
        }
        return tQuestionTypes;
    }

    public async Task<IList<QuestionType>> GetAllAsync()
    {
        var tQuery = mDbContext.QuestionType
                     .OrderBy(qt => qt.QuestionTypeID)
                     .ThenBy(qt => qt.QuestionTypeName);

        var tQuestionTypes = await tQuery.ToListAsync();

        return tQuestionTypes;
    }

    public IList<QuestionType> GetAll()
    {
        var tQuery = mDbContext.QuestionType
                     .OrderBy(qt => qt.QuestionTypeID)
                     .ThenBy(qt => qt.QuestionTypeName);

        var tQuestionTypes = tQuery.ToList();

        return tQuestionTypes;
    }

    public IPagedList<QuestionType> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.QuestionType
                     .OrderBy(qt => qt.QuestionTypeID)
                     .ThenBy(qt => qt.QuestionTypeName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM QuestionType ORDER BY QuestionTypeID, QuestionTypeName
         */
        //var tQuestionTypes = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM QuestionType WHERE Active = 1 ORDER BY QuestionTypeID, QuestionTypeName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<QuestionType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<QuestionType>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<QuestionType>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<QuestionType> tQuery = mDbContext.QuestionType
                     .OrderBy(qt => qt.QuestionTypeID)
                     .ThenBy(qt => qt.QuestionTypeName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM QuestionType ORDER BY QuestionTypeID, QuestionTypeName
         */
        //var tQuestionTypes = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM QuestionType WHERE Active = 1 ORDER BY QuestionTypeID, QuestionTypeName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<QuestionType>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<QuestionType>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(QuestionType entity)
    {
        // Check for duplicate Question Type Name
        if(entity.QuestionTypeName is not null && Exists(entity.QuestionTypeName))
            return Task.FromResult(Result<int>.Failure(
                $"Question Type with name '{entity.QuestionTypeName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_QuestionTypeInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@QuestionTypeID");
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

    public async Task<Result<int>> InsertAsync(QuestionType entity)
    {
        // Check for duplicate Question Type Name
        if(entity.QuestionTypeName is not null && Exists(entity.QuestionTypeName))
            return Result<int>.Failure(
                $"Question Type with name '{entity.QuestionTypeName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_QuestionTypeInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@QuestionTypeID");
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

    public Task<Result<int>> Update(int id, QuestionType entity)
    {
        // Fetch existing entity
        var tQuestionType = GetById(id);

        if(tQuestionType is null)
            return Task.FromResult(Result<int>.Failure(
                "Question Type not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tQuestionType.QuestionTypeID != entity.QuestionTypeID)
            return Task.FromResult(Result<int>.Failure(
                "Question Type ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tQuestionType.QuestionTypeName = entity.QuestionTypeName;
        tQuestionType.IsSingleSelect = entity.IsSingleSelect;
        tQuestionType.IsYesNo = entity.IsYesNo;
        tQuestionType.IsNumeric = entity.IsNumeric;
        tQuestionType.IsText = entity.IsText;
        tQuestionType.IsMultiSelect = entity.IsMultiSelect;
        tQuestionType.IsTime = entity.IsTime;
        tQuestionType.Comments = entity.Comments;
        tQuestionType.Active = entity.Active;
        tQuestionType.LastUpdated = entity.LastUpdated;
        tQuestionType.UpdatedBy = entity.UpdatedBy;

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
                    "Question Type not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, QuestionType entity)
    {
        // Fetch existing tracked entity
        var tQuestionType = await GetByIdAsync(id);

        if(tQuestionType is null)
            return Result<int>.Failure(
                "Question Type not found.",
                 ErrorCodes.NotFound);

        if(tQuestionType.QuestionTypeID != entity.QuestionTypeID)
            return Result<int>.Failure(
                "Question Type ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tQuestionType.QuestionTypeName = entity.QuestionTypeName;
        tQuestionType.IsSingleSelect = entity.IsSingleSelect;
        tQuestionType.IsYesNo = entity.IsYesNo;
        tQuestionType.IsNumeric = entity.IsNumeric;
        tQuestionType.IsText = entity.IsText;
        tQuestionType.IsMultiSelect = entity.IsMultiSelect;
        tQuestionType.IsTime = entity.IsTime;
        tQuestionType.Comments = entity.Comments;
        tQuestionType.Active = entity.Active;
        tQuestionType.LastUpdated = entity.LastUpdated;
        tQuestionType.UpdatedBy = entity.UpdatedBy;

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
                    "Question Type not found.",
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
    /// Generates insert Sql Parameters for a new Question Type
    /// </summary>
    /// <param name="questionType">Question Type</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(QuestionType questionType)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@QuestionType", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = questionType.QuestionTypeName},
            new SqlParameter("@IsSingleSelect", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = questionType.IsSingleSelect},
            new SqlParameter("@IsYesNo", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = questionType.IsYesNo},
            new SqlParameter("@IsNumeric", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = questionType.IsNumeric},
            new SqlParameter("@IsText", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = questionType.IsText},
            new SqlParameter("@IsMultiSelect", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = questionType.IsMultiSelect},
            new SqlParameter("@IsTime", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = questionType.IsTime},
            new SqlParameter("@Comments", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = questionType.Comments},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = questionType.UpdatedBy},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = questionType.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = questionType.Active},
            new SqlParameter("@QuestionTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.QuestionType.Any(e => e.QuestionTypeID == id);
    }

    private bool Exists(string questionTypeName)
    {
        return mDbContext.QuestionType.Any(e => EF.Functions.Like(e.QuestionTypeName, $"%{questionTypeName}%"));
    }
    #endregion

    #endregion
}
