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

public class QuestionService : IEntityService<Question>
{    
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public QuestionService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Question entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Question.Find(entity.QuestionID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Question with ID {entity.QuestionID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.QuestionID != entity.QuestionID)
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

    public async Task<Result<int>> DeleteAsync(Question entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Question.FindAsync(entity.QuestionID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Question with ID {entity.QuestionID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.QuestionID != entity.QuestionID)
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

    public Question? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tQuestion = mDbContext.Question.Find(id);

        if(tQuestion is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tQuestion;
    }

    public async Task<Question?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tQuestion = await mDbContext.Question.FindAsync(id);

        if(tQuestion is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tQuestion;
    }

    public IList<Question> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<Question> tQuestions = new();
        foreach(var tId in ids)
        {
            var tQuestion = mDbContext.Question.Find(tId);
            if(tQuestion is not null)
                tQuestions.Add(tQuestion);
        }
        return tQuestions;
    }

    public async Task<IList<Question>> GetAllAsync()
    {
        var tQuery = mDbContext.Question
                     .OrderBy(q => q.QuestionID)
                     .ThenBy(q => q.QuestionName);

        var tQuestions = await tQuery.ToListAsync();

        return tQuestions;
    }

    public IList<Question> GetAll()
    {
        var tQuery = mDbContext.Question
                     .OrderBy(q => q.QuestionID)
                     .ThenBy(q => q.QuestionName);

        var tQuestions = tQuery.ToList();

        return tQuestions;
    }

    public IPagedList<Question> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.Question
                     .OrderBy(q => q.QuestionID)
                     .ThenBy(q => q.QuestionName);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Question ORDER BY QuestionID, QuestionName
         */
        //var tQuestions = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Question WHERE Active = 1 ORDER BY QuestionID, QuestionName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Question>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Question>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Question>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Question> tQuery = mDbContext.Question
                     .OrderBy(q => q.QuestionID)
                     .ThenBy(q => q.QuestionName);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Question ORDER BY QuestionID, QuestionName
         */
        //var tQuestions = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Question WHERE Active = 1 ORDER BY QuestionID, QuestionName
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Question>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Question>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Question entity)
    {
        // Check for duplicate Account Group Name
        if(entity.QuestionName is not null && Exists(entity.QuestionName))
            return Task.FromResult(Result<int>.Failure(
                $"Question with name '{entity.QuestionName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_QuestionInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@QuestionID");
            // Check if output parameter has a value and assign it to tEntityId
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

    public async Task<Result<int>> InsertAsync(Question entity)
    {
        // Check for duplicate Account Group Name
        if(entity.QuestionName is not null && Exists(entity.QuestionName))
            return Result<int>.Failure(
                $"Question with name '{entity.QuestionName}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_QuestionInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@QuestionID");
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

    public Task<Result<int>> Update(int id, Question entity)
    {
        // Fetch existing entity
        var tQuestion = GetById(id);

        if(tQuestion is null)
            return Task.FromResult(Result<int>.Failure(
                "Question not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tQuestion.QuestionID != entity.QuestionID)
            return Task.FromResult(Result<int>.Failure(
                "Question ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tQuestion.ParentQuestionID = entity.ParentQuestionID;
        tQuestion.LinkedQuestionID = entity.LinkedQuestionID;
        tQuestion.ParentQuestionOptionID = entity.ParentQuestionOptionID;
        tQuestion.ClauseID = entity.ClauseID;
        tQuestion.SubClauseID = entity.SubClauseID;
        tQuestion.QuestionName = entity.QuestionName;
        tQuestion.QuestionNumber = entity.QuestionNumber;
        tQuestion.OriginalQuestionID = entity.OriginalQuestionID;
        tQuestion.QuestionOrder = entity.QuestionOrder;
        tQuestion.QuestionTotalScore = entity.QuestionTotalScore;
        tQuestion.QuestionTypeID = entity.QuestionTypeID;
        tQuestion.QuestionCategoryID = entity.QuestionCategoryID;
        tQuestion.ShowSelectedReccommendations = entity.ShowSelectedReccommendations;
        tQuestion.IsMultiComment = entity.IsMultiComment;
        tQuestion.AlowComments = entity.AlowComments;
        tQuestion.IsOptional = entity.IsOptional;
        tQuestion.OptionalCommentsMandatory = entity.OptionalCommentsMandatory;
        tQuestion.TakePhotoGraph = entity.TakePhotoGraph;
        tQuestion.RecordNotes = entity.RecordNotes;
        tQuestion.AllowActions = entity.AllowActions;
        tQuestion.IsAutomated = entity.IsAutomated;
        tQuestion.IsConsequential = entity.IsConsequential;
        tQuestion.AuditNotes = entity.AuditNotes;
        tQuestion.Approved = entity.Approved;
        tQuestion.ApprovedID = entity.ApprovedID;
        tQuestion.DateApproved = entity.DateApproved;
        tQuestion.RiskPriorityTypeID = entity.RiskPriorityTypeID;
        tQuestion.RiskID = entity.RiskID;
        tQuestion.Priority = entity.Priority;
        tQuestion.ImpactLevel = entity.ImpactLevel;
        tQuestion.Active = entity.Active;
        tQuestion.LastUpdated = entity.LastUpdated;
        tQuestion.UpdatedBy = entity.UpdatedBy;
        tQuestion.AlwaysPromptLocations = entity.AlwaysPromptLocations;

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
                    "Question not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Question entity)
    {
        // Fetch existing tracked entity
        var tQuestion = await GetByIdAsync(id);

        if(tQuestion is null)
            return Result<int>.Failure(
                "Question not found.",
                 ErrorCodes.NotFound);

        if(tQuestion.QuestionID != entity.QuestionID)
            return Result<int>.Failure(
                "Question ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tQuestion.ParentQuestionID = entity.ParentQuestionID;
        tQuestion.LinkedQuestionID = entity.LinkedQuestionID;
        tQuestion.ParentQuestionOptionID = entity.ParentQuestionOptionID;
        tQuestion.ClauseID = entity.ClauseID;
        tQuestion.SubClauseID = entity.SubClauseID;
        tQuestion.QuestionName = entity.QuestionName;
        tQuestion.QuestionNumber = entity.QuestionNumber;
        tQuestion.OriginalQuestionID = entity.OriginalQuestionID;
        tQuestion.QuestionOrder = entity.QuestionOrder;
        tQuestion.QuestionTotalScore = entity.QuestionTotalScore;
        tQuestion.QuestionTypeID = entity.QuestionTypeID;
        tQuestion.QuestionCategoryID = entity.QuestionCategoryID;
        tQuestion.ShowSelectedReccommendations = entity.ShowSelectedReccommendations;
        tQuestion.IsMultiComment = entity.IsMultiComment;
        tQuestion.AlowComments = entity.AlowComments;
        tQuestion.IsOptional = entity.IsOptional;
        tQuestion.OptionalCommentsMandatory = entity.OptionalCommentsMandatory;
        tQuestion.TakePhotoGraph = entity.TakePhotoGraph;
        tQuestion.RecordNotes = entity.RecordNotes;
        tQuestion.AllowActions = entity.AllowActions;
        tQuestion.IsAutomated = entity.IsAutomated;
        tQuestion.IsConsequential = entity.IsConsequential;
        tQuestion.AuditNotes = entity.AuditNotes;
        tQuestion.Approved = entity.Approved;
        tQuestion.ApprovedID = entity.ApprovedID;
        tQuestion.DateApproved = entity.DateApproved;
        tQuestion.RiskPriorityTypeID = entity.RiskPriorityTypeID;
        tQuestion.RiskID = entity.RiskID;
        tQuestion.Priority = entity.Priority;
        tQuestion.ImpactLevel = entity.ImpactLevel;
        tQuestion.Active = entity.Active;
        tQuestion.LastUpdated = entity.LastUpdated;
        tQuestion.UpdatedBy = entity.UpdatedBy;
        tQuestion.AlwaysPromptLocations = entity.AlwaysPromptLocations;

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
                    "Question not found.",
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
    /// Generates insert Sql Parameters for a new Question
    /// </summary>
    /// <param name="question">Question</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Question question)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@ParentQuestionID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.ParentQuestionID},
            new SqlParameter("@LinkedQuestionID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.LinkedQuestionID},
            new SqlParameter("@ParentQuestionOptionID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.ParentQuestionOptionID},
            new SqlParameter("@ClauseID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.ClauseID},
            new SqlParameter("@SubClauseID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.SubClauseID},
            new SqlParameter("@Question", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = question.QuestionName},
            new SqlParameter("@QuestionNumber", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = question.QuestionNumber},
            new SqlParameter("@OriginalQuestionID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.OriginalQuestionID},
            new SqlParameter("@QuestionOrder", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.QuestionOrder},
            new SqlParameter("@QuestionTotalScore", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.QuestionTotalScore},
            new SqlParameter("@QuestionTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.QuestionTypeID},
            new SqlParameter("@QuestionCategoryID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.QuestionCategoryID},
            new SqlParameter("@ShowSelectedReccommendations", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.ShowSelectedReccommendations},
            new SqlParameter("@IsMultiComment", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.IsMultiComment},
            new SqlParameter("@AlowComments", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.AlowComments},
            new SqlParameter("@IsOptional", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.IsOptional},
            new SqlParameter("@OptionalCommentsMandatory", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.OptionalCommentsMandatory},
            new SqlParameter("@TakePhotoGraph", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.TakePhotoGraph},
            new SqlParameter("@RecordNotes", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.RecordNotes},
            new SqlParameter("@AllowActions", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.AllowActions},
            new SqlParameter("@IsAutomated", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.IsAutomated},
            new SqlParameter("@IsConsequential", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.IsConsequential},
            new SqlParameter("@AuditNotes", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = question.AuditNotes},
            new SqlParameter("@Approved", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.Approved},
            new SqlParameter("@ApprovedID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.ApprovedID},
            new SqlParameter("@DateApproved", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = question.DateApproved},
            new SqlParameter("@RiskPriorityTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.RiskPriorityTypeID},
            new SqlParameter("@RiskID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.RiskID},
            new SqlParameter("@Priority", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.Priority},
            new SqlParameter("@ImpactLevel", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = question.ImpactLevel},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = question.UpdatedBy},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = question.LastUpdated},
            new SqlParameter("@IsActive", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.Active},
            new SqlParameter("@AlwaysPromptLocations", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = question.AlwaysPromptLocations},
            new SqlParameter("@QuestionID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.Question.Any(e => e.QuestionID == id);
    }
    private bool Exists(string questionName)
    {
        return mDbContext.Question.Any(e => EF.Functions.Like(e.QuestionName, $"%{questionName}%"));
    }
    #endregion

    #endregion
}
