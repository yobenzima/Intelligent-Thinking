using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

namespace AuditNow.Services.Emails;

public class EmailTemplateService : IEntityService<EmailTemplate>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public EmailTemplateService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(EmailTemplate entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.EmailTemplate.Find(entity.EmailTemplateID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Email Template with ID {entity.EmailTemplateID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.EmailTemplateID != entity.EmailTemplateID)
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

    public async Task<Result<int>> DeleteAsync(EmailTemplate entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.EmailTemplate.FindAsync(entity.EmailTemplateID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Email Template with ID {entity.EmailTemplateID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.EmailTemplateID != entity.EmailTemplateID)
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

    public EmailTemplate? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tEmailTemplate = mDbContext.EmailTemplate.Find(id);

        if(tEmailTemplate is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tEmailTemplate;
    }

    public async Task<EmailTemplate?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tEmailTemplate = await mDbContext.EmailTemplate.FindAsync(id);

        if(tEmailTemplate is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tEmailTemplate;
    }

    public IList<EmailTemplate> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<EmailTemplate> tEmailTemplates = new();
        foreach(var tId in ids)
        {
            var tEmailTemplate = mDbContext.EmailTemplate.Find(tId);
            if(tEmailTemplate is not null)
                tEmailTemplates.Add(tEmailTemplate);
        }
        return tEmailTemplates;
    }

    public async Task<IList<EmailTemplate>> GetAllAsync()
    {
        var tQuery = mDbContext.EmailTemplate
                     .OrderBy(et => et.EmailTemplateID)
                     .ThenBy(et => et.EmailTemplateSubject);

        var tEmailTemplates = await tQuery.ToListAsync();

        return tEmailTemplates;
    }

    public IList<EmailTemplate> GetAll()
    {
        var tQuery = mDbContext.EmailTemplate
                     .OrderBy(et => et.EmailTemplateID)
                     .ThenBy(et => et.EmailTemplateSubject);

        var tEmailTemplates = tQuery.ToList();

        return tEmailTemplates;
    }

    public IPagedList<EmailTemplate> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.EmailTemplate
                     .OrderBy(et => et.EmailTemplateID)
                     .ThenBy(et => et.EmailTemplateSubject);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM EmailTemplate ORDER BY EmailTemplateID, EmailTemplateSubject
         */
        //var tEmailTemplates = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM EmailTemplate WHERE Active = 1 ORDER BY EmailTemplateID, EmailTemplateSubject
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<EmailTemplate>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<EmailTemplate>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<EmailTemplate>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<EmailTemplate> tQuery = mDbContext.EmailTemplate
                     .OrderBy(et => et.EmailTemplateID)
                     .ThenBy(et => et.EmailTemplateSubject);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM EmailTemplate ORDER BY EmailTemplateID, EmailTemplateSubject
         */
        //var tEmailTemplates = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM EmailTemplate WHERE Active = 1 ORDER BY EmailTemplateID, EmailTemplateSubject
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<EmailTemplate>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<EmailTemplate>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(EmailTemplate entity)
    {
        // Check for duplicate Email Template Name
        if(entity.EmailTemplateName is not null && Exists(entity.EmailTemplateName))
            return Task.FromResult(Result<int>.Failure(
                $"Email Template with name '{entity.EmailTemplateName}' already exists.",
                ErrorCodes.DuplicateName));

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sp_InsertEmailTemplate";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = tHelper.GetCachedParametersAsync(tProcedureName).Result;    
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @EmailTemplateName, @EmailTemplateSubject, @EmailTemplateText, @IsScheduledAuditor, " +
            $"@IsScheduledSite, @IsReScheduledSite, @IsNotification, @IsAuditReport, @IsScheduledSamples, @IsForgotPassword, @IsNewIncident," +
            $" @IsUpdateIncident, @IsDeleteIncident, @IsReassignedIncident, @IsReactivatedIncident, @IsNewAction, @IsUpdateAction, @IsDeleteAction," +
            $" @IsIncidentStatusNotification, @IsEscalation, @IsIncompleteAuditNotification, @IsScheduledSurvey, @IsCompletedSurvey, @IsReminderSurvey, " +
            $"@UpdatedBy, @Active, @EmailTemplateID OUTPUT ";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@EmailTemplateID");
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

    public async Task<Result<int>> InsertAsync(EmailTemplate entity)
    {
        // Check for duplicate Email Template Name
        if(entity.EmailTemplateName is not null && Exists(entity.EmailTemplateName))
            return Result<int>.Failure(
                $"Email Template with name '{entity.EmailTemplateName}' already exists.",
                ErrorCodes.DuplicateName);

        /* Dynamically get the parameters for the stored procedure and cache them for future use
         * This way we don't have to hardcode the parameters or worry about them getting out of sync with the stored procedure
         * and they are fetched in the correct order as defined in the stored procedure which is important when using ExecuteSqlRaw with parameters
         */
        var tProcedureName = "sp_InsertEmailTemplate";
        SqlParameterHelper tHelper = new(mDbContext);
        var tParameters = await tHelper.GetCachedParametersAsync(tProcedureName);      
        var tInsertParameters = PopulateParameters(entity, tParameters);
        string tInsertSQL = $"EXEC {tProcedureName} @EmailTemplateName, @EmailTemplateSubject, @EmailTemplateText, @IsScheduledAuditor, " +
            $"@IsScheduledSite, @IsReScheduledSite, @IsNotification, @IsAuditReport, @IsScheduledSamples, @IsForgotPassword, @IsNewIncident," +
            $" @IsUpdateIncident, @IsDeleteIncident, @IsReassignedIncident, @IsReactivatedIncident, @IsNewAction, @IsUpdateAction, @IsDeleteAction," +
            $" @IsIncidentStatusNotification, @IsEscalation, @IsIncompleteAuditNotification, @IsScheduledSurvey, @IsCompletedSurvey, @IsReminderSurvey, " +
            $"@UpdatedBy, @Active, @EmailTemplateID OUTPUT ";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@EmailTemplateID");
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

    public Task<Result<int>> Update(int id, EmailTemplate entity)
    {
        // Fetch existing entity
        var tEmailTemplate = GetById(id);

        if(tEmailTemplate is null)
            return Task.FromResult(Result<int>.Failure(
                "Email Template not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tEmailTemplate.EmailTemplateID != entity.EmailTemplateID)
            return Task.FromResult(Result<int>.Failure(
                "Email Template ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tEmailTemplate.EmailTemplateName = entity.EmailTemplateName;
        tEmailTemplate.EmailTemplateSubject = entity.EmailTemplateSubject;
        tEmailTemplate.EmailTemplateText = entity.EmailTemplateText;
        tEmailTemplate.TemplateTypeID = entity.TemplateTypeID;
        tEmailTemplate.IsScheduledAuditor = entity.IsScheduledAuditor;
        tEmailTemplate.IsScheduledSite = entity.IsScheduledSite;
        tEmailTemplate.IsReScheduledSite = entity.IsReScheduledSite;
        tEmailTemplate.IsNotification = entity.IsNotification;
        tEmailTemplate.IsAuditReport = entity.IsAuditReport;
        tEmailTemplate.IsScheduledSamples = entity.IsScheduledSamples;
        tEmailTemplate.IsForgotPassword = entity.IsForgotPassword;
        tEmailTemplate.IsNewIncident = entity.IsNewIncident;
        tEmailTemplate.IsUpdateIncident = entity.IsUpdateIncident;
        tEmailTemplate.IsDeleteIncident = entity.IsDeleteIncident;
        tEmailTemplate.IsReassignedIncident = entity.IsReassignedIncident;
        tEmailTemplate.IsReactivatedIncident = entity.IsReactivatedIncident;
        tEmailTemplate.IsNewAction = entity.IsNewAction;
        tEmailTemplate.IsUpdateAction = entity.IsUpdateAction;
        tEmailTemplate.IsDeleteAction = entity.IsDeleteAction;
        tEmailTemplate.IsIncidentStatusNotification = entity.IsIncidentStatusNotification;
        tEmailTemplate.IsEscalation = entity.IsEscalation;
        tEmailTemplate.IsIncompleteAuditNotification = entity.IsIncompleteAuditNotification;
        tEmailTemplate.IsScheduledSurvey = entity.IsScheduledSurvey;
        tEmailTemplate.IsCompletedSurvey = entity.IsCompletedSurvey;
        tEmailTemplate.IsReminderSurvey = entity.IsReminderSurvey;
        tEmailTemplate.IsIncidentConsumerNotify = entity.IsIncidentConsumerNotify;
        tEmailTemplate.Active = entity.Active;
        tEmailTemplate.LastUpdated = entity.LastUpdated;
        tEmailTemplate.UpdatedBy = entity.UpdatedBy;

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
                    "Email Template not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, EmailTemplate entity)
    {
        // Fetch existing tracked entity
        var tEmailTemplate = await GetByIdAsync(id);

        if(tEmailTemplate is null)
            return Result<int>.Failure(
                "Email Template not found.",
                 ErrorCodes.NotFound);

        if(tEmailTemplate.EmailTemplateID != entity.EmailTemplateID)
            return Result<int>.Failure(
                "Email Template ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tEmailTemplate.EmailTemplateName = entity.EmailTemplateName;
        tEmailTemplate.EmailTemplateSubject = entity.EmailTemplateSubject;
        tEmailTemplate.EmailTemplateText = entity.EmailTemplateText;
        tEmailTemplate.TemplateTypeID = entity.TemplateTypeID;
        tEmailTemplate.IsScheduledAuditor = entity.IsScheduledAuditor;
        tEmailTemplate.IsScheduledSite = entity.IsScheduledSite;
        tEmailTemplate.IsReScheduledSite = entity.IsReScheduledSite;
        tEmailTemplate.IsNotification = entity.IsNotification;
        tEmailTemplate.IsAuditReport = entity.IsAuditReport;
        tEmailTemplate.IsScheduledSamples = entity.IsScheduledSamples;
        tEmailTemplate.IsForgotPassword = entity.IsForgotPassword;
        tEmailTemplate.IsNewIncident = entity.IsNewIncident;
        tEmailTemplate.IsUpdateIncident = entity.IsUpdateIncident;
        tEmailTemplate.IsDeleteIncident = entity.IsDeleteIncident;
        tEmailTemplate.IsReassignedIncident = entity.IsReassignedIncident;
        tEmailTemplate.IsReactivatedIncident = entity.IsReactivatedIncident;
        tEmailTemplate.IsNewAction = entity.IsNewAction;
        tEmailTemplate.IsUpdateAction = entity.IsUpdateAction;
        tEmailTemplate.IsDeleteAction = entity.IsDeleteAction;
        tEmailTemplate.IsIncidentStatusNotification = entity.IsIncidentStatusNotification;
        tEmailTemplate.IsEscalation = entity.IsEscalation;
        tEmailTemplate.IsIncompleteAuditNotification = entity.IsIncompleteAuditNotification;
        tEmailTemplate.IsScheduledSurvey = entity.IsScheduledSurvey;
        tEmailTemplate.IsCompletedSurvey = entity.IsCompletedSurvey;
        tEmailTemplate.IsReminderSurvey = entity.IsReminderSurvey;
        tEmailTemplate.IsIncidentConsumerNotify = entity.IsIncidentConsumerNotify;
        tEmailTemplate.Active = entity.Active;
        tEmailTemplate.LastUpdated = entity.LastUpdated;
        tEmailTemplate.UpdatedBy = entity.UpdatedBy;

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
                    "Email Template not found.",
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
    /// <param name="entity">The template type entity</param>
    /// <param name="tParameters">The array of SQL parameters</param>
    /// <returns>The populated array of SQL parameters</returns>
    private static SqlParameter[] PopulateParameters(EmailTemplate entity, SqlParameter[] tParameters)
    {
        foreach(var tParameter in tParameters)
        {
            switch(tParameter.ParameterName)
            {
                case "@EmailTemplateID":
                    tParameter.Value = DBNull.Value; // Output parameter, set to null
                    break;

                case "@EmailTemplateName":
                    tParameter.Value = entity.EmailTemplateName;
                    break;

                case "@EmailTemplateSubject":
                    tParameter.Value = entity.EmailTemplateSubject;
                    break;

                case "@EmailTemplateText":
                    tParameter.Value = entity.EmailTemplateText;
                    break;

                case "@IsScheduledAuditor":
                    tParameter.Value = entity.IsScheduledAuditor;
                    break;

                case "@IsScheduledSite":
                    tParameter.Value = entity.IsScheduledSite;
                    break;

                case "@IsReScheduledSite":
                    tParameter.Value = entity.IsReScheduledSite;
                    break;

                case "@IsNotification":
                    tParameter.Value = entity.IsNotification;
                    break;

                case "@IsAuditReport":
                    tParameter.Value = entity.IsAuditReport;
                    break;

                case "@IsScheduledSamples":
                    tParameter.Value = entity.IsScheduledSamples;
                    break;

                case "@IsForgotPassword":
                    tParameter.Value = entity.IsForgotPassword;
                    break;

                case "@IsNewIncident":
                    tParameter.Value = entity.IsNewIncident;
                    break;

                case "@IsUpdateIncident":
                    tParameter.Value = entity.IsUpdateIncident;
                    break;

                case "@IsDeleteIncident":
                    tParameter.Value = entity.IsDeleteIncident;
                    break;

                case "@IsReassignedIncident":
                    tParameter.Value = entity.IsReassignedIncident;
                    break;

                case "@IsReactivatedIncident":
                    tParameter.Value = entity.IsReactivatedIncident;
                    break;

                case "@IsNewAction":
                    tParameter.Value = entity.IsNewAction;
                    break;

                case "@IsUpdateAction":
                    tParameter.Value = entity.IsUpdateAction;
                    break;

                case "@IsDeleteAction":
                    tParameter.Value = entity.IsDeleteAction;
                    break;

                case "@IsIncidentStatusNotification":
                    tParameter.Value = entity.IsIncidentStatusNotification;
                    break;

                case "@IsEscalation":
                    tParameter.Value = entity.IsEscalation;
                    break;

                case "@IsIncompleteAuditNotification":
                    tParameter.Value = entity.IsIncompleteAuditNotification;
                    break;

                case "@IsScheduledSurvey":
                    tParameter.Value = entity.IsScheduledSurvey;
                    break;

                case "@IsCompletedSurvey":
                    tParameter.Value = entity.IsCompletedSurvey;
                    break;

                case "@IsReminderSurvey":
                    tParameter.Value = entity.IsReminderSurvey;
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
    /// Generates insert Sql Parameters for a new EmailTemplate
    /// </summary>
    /// <param name="emailTemplate">EmailTemplate</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(EmailTemplate emailTemplate)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@EmailTemplateName", System.Data.SqlDbType.VarChar, 50){ Direction = System.Data.ParameterDirection.Input, Value = emailTemplate.EmailTemplateName},
            new SqlParameter("@EmailTemplateSubject", System.Data.SqlDbType.VarChar, 500){ Direction = System.Data.ParameterDirection.Input, Value = emailTemplate.EmailTemplateSubject},
            new SqlParameter("@EmailTemplateText", System.Data.SqlDbType.VarChar, 8000){ Direction = System.Data.ParameterDirection.Input, Value = emailTemplate.EmailTemplateText},
            new SqlParameter("@TemplateTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.TemplateTypeID ?? DBNull.Value},
            new SqlParameter("@IsScheduledAuditor", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsScheduledAuditor ?? DBNull.Value},
            new SqlParameter("@IsScheduledSite", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsScheduledSite ?? DBNull.Value},
            new SqlParameter("@IsReScheduledSite", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsReScheduledSite ?? DBNull.Value},
            new SqlParameter("@IsNotification", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsNotification ?? DBNull.Value},
            new SqlParameter("@IsAuditReport", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsAuditReport ?? DBNull.Value},
            new SqlParameter("@IsScheduledSamples", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsScheduledSamples ?? DBNull.Value},
            new SqlParameter("@IsForgotPassword", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsForgotPassword ?? DBNull.Value},
            new SqlParameter("@IsNewIncident", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsNewIncident ?? DBNull.Value},
            new SqlParameter("@IsUpdateIncident", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsUpdateIncident ?? DBNull.Value},
            new SqlParameter("@IsDeleteIncident", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsDeleteIncident ?? DBNull.Value},
            new SqlParameter("@IsReassignedIncident", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsReassignedIncident ?? DBNull.Value},
            new SqlParameter("@IsReactivatedIncident", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsReactivatedIncident ?? DBNull.Value},
            new SqlParameter("@IsNewAction", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsNewAction ?? DBNull.Value},
            new SqlParameter("@IsUpdateAction", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsUpdateAction ?? DBNull.Value},
            new SqlParameter("@IsDeleteAction", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsDeleteAction ?? DBNull.Value},
            new SqlParameter("@IsIncidentStatusNotification", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsIncidentStatusNotification ?? DBNull.Value},
            new SqlParameter("@IsEscalation", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsEscalation ?? DBNull.Value},
            new SqlParameter("@IsIncompleteAuditNotification", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsIncompleteAuditNotification ?? DBNull.Value},
            new SqlParameter("@IsScheduledSurvey", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsScheduledSurvey ?? DBNull.Value},
            new SqlParameter("@IsCompletedSurvey", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsCompletedSurvey ?? DBNull.Value},
            new SqlParameter("@IsReminderSurvey", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsReminderSurvey ?? DBNull.Value},
            new SqlParameter("@IsIncidentConsumerNotify", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = (object?)emailTemplate.IsIncidentConsumerNotify ?? DBNull.Value},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = emailTemplate.LastUpdated},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar, 25){ Direction = System.Data.ParameterDirection.Input, Value = emailTemplate.UpdatedBy},
            new SqlParameter("@Active", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = emailTemplate.Active},
            new SqlParameter("@EmailTemplateID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.EmailTemplate.Any(e => e.EmailTemplateID == id);
    }

    private bool Exists(string emailTemplateName)
    {
        return mDbContext.EmailTemplate.Any(e => EF.Functions.Like(e.EmailTemplateName, $"%{emailTemplateName}%"));
    }
    #endregion

    #endregion
}