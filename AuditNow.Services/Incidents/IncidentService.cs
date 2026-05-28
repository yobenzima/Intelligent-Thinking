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

public class IncidentService : IEntityService<Incident>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public IncidentService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Incident entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Incident.Find(entity.IncidentID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Incident with ID {entity.IncidentID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.IncidentID != entity.IncidentID)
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

    public async Task<Result<int>> DeleteAsync(Incident entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Incident.FindAsync(entity.IncidentID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Incident with ID {entity.IncidentID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.IncidentID != entity.IncidentID)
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

    public Incident? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tIncident = mDbContext.Incident.Find(id);

        if(tIncident is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tIncident;
    }

    public async Task<Incident?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tIncident = await mDbContext.Incident.FindAsync(id);

        if(tIncident is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tIncident;
    }

    public IList<Incident> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<Incident> tIncidents = new();
        foreach(var tId in ids)
        {
            var tIncident = mDbContext.Incident.Find(tId);
            if(tIncident is not null)
                tIncidents.Add(tIncident);
        }
        return tIncidents;
    }

    public async Task<IList<Incident>> GetAllAsync()
    {
        var tQuery = mDbContext.Incident
                     .OrderBy(i => i.IncidentID)
                     .ThenBy(i => i.Title);

        var tIncidents = await tQuery.ToListAsync();

        return tIncidents;
    }

    public IList<Incident> GetAll()
    {
        var tQuery = mDbContext.Incident
                     .OrderBy(i => i.IncidentID)
                     .ThenBy(i => i.Title);

        var tIncidents = tQuery.ToList();

        return tIncidents;
    }

    public IPagedList<Incident> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        var tQuery = mDbContext.Incident
                     .OrderBy(i => i.IncidentID)
                     .ThenBy(i => i.Title);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Incident ORDER BY IncidentID, Title
         */
        //var tIncidents = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Incident WHERE Active = 1 ORDER BY IncidentID, Title
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Incident>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Incident>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Incident>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showInActive = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Incident> tQuery = mDbContext.Incident
                     .OrderBy(i => i.IncidentID)
                     .ThenBy(i => i.Title);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Incident ORDER BY IncidentID, Title
         */
        //var tIncidents = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Incident WHERE Active = 1 ORDER BY IncidentID, Title
         */
        if(!showInActive)
            tQuery = (IOrderedQueryable<Incident>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Incident>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Incident entity)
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
        string tInsertSQL = $"EXEC sproc_IncidentInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@IncidentID");
            // If the stored procedure is designed to return the new ID as an output parameter, we need to retrieve it after execution.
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

    public async Task<Result<int>> InsertAsync(Incident entity)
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
        string tInsertSQL = $"EXEC sproc_IncidentInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@IncidentID");
            // If the stored procedure is designed to return the new ID as an output parameter, we need to retrieve it after execution.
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

    public Task<Result<int>> Update(int id, Incident entity)
    {
        // Fetch existing entity
        var tIncident = GetById(id);

        if(tIncident is null)
            return Task.FromResult(Result<int>.Failure(
                "Incident not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tIncident.IncidentID != entity.IncidentID)
            return Task.FromResult(Result<int>.Failure(
                "Incident ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tIncident.IncidentDate = entity.IncidentDate;
        tIncident.ReferenceNo = entity.ReferenceNo;
        tIncident.QuestionCategoryID = entity.QuestionCategoryID;
        tIncident.IncidentSourceID = entity.IncidentSourceID;
        tIncident.IncidentTypeID = entity.IncidentTypeID;
        tIncident.OriginalAssignedUser = entity.OriginalAssignedUser;
        tIncident.OriginalAssignedContact = entity.OriginalAssignedContact;
        tIncident.CurrentAssignedUser = entity.CurrentAssignedUser;
        tIncident.CurrentAssignedContact = entity.CurrentAssignedContact;
        tIncident.ResponsibleUser = entity.ResponsibleUser;
        tIncident.AccountID = entity.AccountID;
        tIncident.SiteID = entity.SiteID;
        tIncident.DepartmentID = entity.DepartmentID;
        tIncident.Location = entity.Location;
        tIncident.IncidentTitleID = entity.IncidentTitleID;
        tIncident.Title = entity.Title;
        tIncident.Description = entity.Description;
        tIncident.Comments = entity.Comments;
        tIncident.ActionsRequired = entity.ActionsRequired;
        tIncident.AffectedPartyID = entity.AffectedPartyID;
        tIncident.ProductGroupID = entity.ProductGroupID;
        tIncident.ProductID = entity.ProductID;
        tIncident.ComponentID = entity.ComponentID;
        tIncident.ProductReference = entity.ProductReference;
        tIncident.RiskPriorityID = entity.RiskPriorityID;
        tIncident.OriginalPriorityID = entity.OriginalPriorityID;
        tIncident.PriorityID = entity.PriorityID;
        tIncident.RiskID = entity.RiskID;
        tIncident.ImpactLevel = entity.ImpactLevel;
        tIncident.EsculationDate = entity.EsculationDate;
        tIncident.Justification = entity.Justification;
        tIncident.LastActionTaken = entity.LastActionTaken;
        tIncident.StatusID = entity.StatusID;
        tIncident.IsConsumerIssue = entity.IsConsumerIssue;
        tIncident.ConsumerID = entity.ConsumerID;
        tIncident.DelayedDate = entity.DelayedDate;
        tIncident.SiteAuditID = entity.SiteAuditID;
        tIncident.QuestionID = entity.QuestionID;
        tIncident.OptionID = entity.OptionID;
        tIncident.ResultID = entity.ResultID;
        tIncident.SampleGroupSiteID = entity.SampleGroupSiteID;
        tIncident.SampleID = entity.SampleID;
        tIncident.SampleOptionID = entity.SampleOptionID;
        tIncident.SampleResultID = entity.SampleResultID;
        tIncident.NonConformanceTypeID = entity.NonConformanceTypeID;
        tIncident.NonConCount = entity.NonConCount;
        tIncident.LastOccuranceDate = entity.LastOccuranceDate;
        tIncident.LoggedByUser = entity.LoggedByUser;
        tIncident.LoggedByContact = entity.LoggedByContact;
        tIncident.CreatedByUser = entity.CreatedByUser;
        tIncident.CreatedByContact = entity.CreatedByContact;
        tIncident.LoggedDate = entity.LoggedDate;
        tIncident.IncidentPendingDate = entity.IncidentPendingDate;
        tIncident.IncidentCloseDate = entity.IncidentCloseDate;
        tIncident.UpdatedBy = entity.UpdatedBy;
        tIncident.LastUpdated = entity.LastUpdated;
        tIncident.Active = entity.Active;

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
                    "Incident not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Incident entity)
    {
        // Fetch existing tracked entity
        var tIncident = await GetByIdAsync(id);

        if(tIncident is null)
            return Result<int>.Failure(
                "Incident not found.",
                 ErrorCodes.NotFound);

        if(tIncident.IncidentID != entity.IncidentID)
            return Result<int>.Failure(
                "Incident ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tIncident.IncidentDate = entity.IncidentDate;
        tIncident.ReferenceNo = entity.ReferenceNo;
        tIncident.QuestionCategoryID = entity.QuestionCategoryID;
        tIncident.IncidentSourceID = entity.IncidentSourceID;
        tIncident.IncidentTypeID = entity.IncidentTypeID;
        tIncident.OriginalAssignedUser = entity.OriginalAssignedUser;
        tIncident.OriginalAssignedContact = entity.OriginalAssignedContact;
        tIncident.CurrentAssignedUser = entity.CurrentAssignedUser;
        tIncident.CurrentAssignedContact = entity.CurrentAssignedContact;
        tIncident.ResponsibleUser = entity.ResponsibleUser;
        tIncident.AccountID = entity.AccountID;
        tIncident.SiteID = entity.SiteID;
        tIncident.DepartmentID = entity.DepartmentID;
        tIncident.Location = entity.Location;
        tIncident.IncidentTitleID = entity.IncidentTitleID;
        tIncident.Title = entity.Title;
        tIncident.Description = entity.Description;
        tIncident.Comments = entity.Comments;
        tIncident.ActionsRequired = entity.ActionsRequired;
        tIncident.AffectedPartyID = entity.AffectedPartyID;
        tIncident.ProductGroupID = entity.ProductGroupID;
        tIncident.ProductID = entity.ProductID;
        tIncident.ComponentID = entity.ComponentID;
        tIncident.ProductReference = entity.ProductReference;
        tIncident.RiskPriorityID = entity.RiskPriorityID;
        tIncident.OriginalPriorityID = entity.OriginalPriorityID;
        tIncident.PriorityID = entity.PriorityID;
        tIncident.RiskID = entity.RiskID;
        tIncident.ImpactLevel = entity.ImpactLevel;
        tIncident.EsculationDate = entity.EsculationDate;
        tIncident.Justification = entity.Justification;
        tIncident.LastActionTaken = entity.LastActionTaken;
        tIncident.StatusID = entity.StatusID;
        tIncident.IsConsumerIssue = entity.IsConsumerIssue;
        tIncident.ConsumerID = entity.ConsumerID;
        tIncident.DelayedDate = entity.DelayedDate;
        tIncident.SiteAuditID = entity.SiteAuditID;
        tIncident.QuestionID = entity.QuestionID;
        tIncident.OptionID = entity.OptionID;
        tIncident.ResultID = entity.ResultID;
        tIncident.SampleGroupSiteID = entity.SampleGroupSiteID;
        tIncident.SampleID = entity.SampleID;
        tIncident.SampleOptionID = entity.SampleOptionID;
        tIncident.SampleResultID = entity.SampleResultID;
        tIncident.NonConformanceTypeID = entity.NonConformanceTypeID;
        tIncident.NonConCount = entity.NonConCount;
        tIncident.LastOccuranceDate = entity.LastOccuranceDate;
        tIncident.LoggedByUser = entity.LoggedByUser;
        tIncident.LoggedByContact = entity.LoggedByContact;
        tIncident.CreatedByUser = entity.CreatedByUser;
        tIncident.CreatedByContact = entity.CreatedByContact;
        tIncident.LoggedDate = entity.LoggedDate;
        tIncident.IncidentPendingDate = entity.IncidentPendingDate;
        tIncident.IncidentCloseDate = entity.IncidentCloseDate;
        tIncident.UpdatedBy = entity.UpdatedBy;
        tIncident.LastUpdated = entity.LastUpdated;
        tIncident.Active = entity.Active;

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
                    "Incident not found.",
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
    /// Generates insert Sql Parameters for a new Incident
    /// </summary>
    /// <param name="incident">Incident</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Incident incident)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@IncidentDate", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.IncidentDate ?? DBNull.Value},
            new SqlParameter("@ReferenceNo", System.Data.SqlDbType.VarChar, 25){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.ReferenceNo ?? DBNull.Value},
            new SqlParameter("@QuestionCategoryID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.QuestionCategoryID ?? DBNull.Value},
            new SqlParameter("@IncidentSourceID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.IncidentSourceID ?? DBNull.Value},
            new SqlParameter("@IncidentTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.IncidentTypeID ?? DBNull.Value},
            new SqlParameter("@OriginalAssignedUser", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.OriginalAssignedUser ?? DBNull.Value},
            new SqlParameter("@OriginalAssignedContact", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.OriginalAssignedContact ?? DBNull.Value},
            new SqlParameter("@CurrentAssignedUser", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.CurrentAssignedUser ?? DBNull.Value},
            new SqlParameter("@CurrentAssignedContact", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.CurrentAssignedContact ?? DBNull.Value},
            new SqlParameter("@ResponsibleUser", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.ResponsibleUser ?? DBNull.Value},
            new SqlParameter("@AccountID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.AccountID ?? DBNull.Value},
            new SqlParameter("@SiteID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.SiteID ?? DBNull.Value},
            new SqlParameter("@DepartmentID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.DepartmentID ?? DBNull.Value},
            new SqlParameter("@Location", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.Location ?? DBNull.Value},
            new SqlParameter("@IncidentTitleID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.IncidentTitleID ?? DBNull.Value},
            new SqlParameter("@Title", System.Data.SqlDbType.VarChar, 100){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.Title ?? DBNull.Value},
            new SqlParameter("@Description", System.Data.SqlDbType.VarChar, 8000){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.Description ?? DBNull.Value},
            new SqlParameter("@Comments", System.Data.SqlDbType.VarChar, 8000){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.Comments ?? DBNull.Value},
            new SqlParameter("@ActionsRequired", System.Data.SqlDbType.VarChar, 8000){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.ActionsRequired ?? DBNull.Value},
            new SqlParameter("@AffectedPartyID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.AffectedPartyID ?? DBNull.Value},
            new SqlParameter("@ProductGroupID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.ProductGroupID ?? DBNull.Value},
            new SqlParameter("@ProductID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.ProductID ?? DBNull.Value},
            new SqlParameter("@ComponentID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.ComponentID ?? DBNull.Value},
            new SqlParameter("@ProductReference", System.Data.SqlDbType.VarChar, 200){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.ProductReference ?? DBNull.Value},
            new SqlParameter("@RiskPriorityID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.RiskPriorityID ?? DBNull.Value},
            new SqlParameter("@OriginalPriorityID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.OriginalPriorityID ?? DBNull.Value},
            new SqlParameter("@PriorityID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.PriorityID ?? DBNull.Value},
            new SqlParameter("@RiskID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.RiskID ?? DBNull.Value},
            new SqlParameter("@ImpactLevel", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = incident.ImpactLevel},
            new SqlParameter("@EsculationDate", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.EsculationDate ?? DBNull.Value},
            new SqlParameter("@Justification", System.Data.SqlDbType.VarChar, 250){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.Justification ?? DBNull.Value},
            new SqlParameter("@LastActionTaken", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.LastActionTaken ?? DBNull.Value},
            new SqlParameter("@StatusID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = incident.StatusID},
            new SqlParameter("@IsConsumerIssue", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incident.IsConsumerIssue},
            new SqlParameter("@ConsumerID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.ConsumerID ?? DBNull.Value},
            new SqlParameter("@DelayedDate", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.DelayedDate ?? DBNull.Value},
            new SqlParameter("@SiteAuditID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.SiteAuditID ?? DBNull.Value},
            new SqlParameter("@QuestionID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.QuestionID ?? DBNull.Value},
            new SqlParameter("@OptionID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.OptionID ?? DBNull.Value},
            new SqlParameter("@ResultID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.ResultID ?? DBNull.Value},
            new SqlParameter("@SampleGroupSiteID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.SampleGroupSiteID ?? DBNull.Value},
            new SqlParameter("@SampleID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.SampleID ?? DBNull.Value},
            new SqlParameter("@SampleOptionID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.SampleOptionID ?? DBNull.Value},
            new SqlParameter("@SampleResultID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.SampleResultID ?? DBNull.Value},
            new SqlParameter("@NonConformanceTypeID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.NonConformanceTypeID ?? DBNull.Value},
            new SqlParameter("@NonConCount", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.NonConCount ?? DBNull.Value},
            new SqlParameter("@LastOccuranceDate", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.LastOccuranceDate ?? DBNull.Value},
            new SqlParameter("@LoggedByUser", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.LoggedByUser ?? DBNull.Value},
            new SqlParameter("@LoggedByContact", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.LoggedByContact ?? DBNull.Value},
            new SqlParameter("@CreatedByUser", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.CreatedByUser ?? DBNull.Value},
            new SqlParameter("@CreatedByContact", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.CreatedByContact ?? DBNull.Value},
            new SqlParameter("@LoggedDate", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.LoggedDate ?? DBNull.Value},
            new SqlParameter("@IncidentPendingDate", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.IncidentPendingDate ?? DBNull.Value},
            new SqlParameter("@IncidentCloseDate", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.IncidentCloseDate ?? DBNull.Value},
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar, 25){ Direction = System.Data.ParameterDirection.Input, Value = (object?)incident.UpdatedBy ?? DBNull.Value},
            new SqlParameter("@LastUpdated", System.Data.SqlDbType.DateTime){ Direction = System.Data.ParameterDirection.Input, Value = incident.LastUpdated},
            new SqlParameter("@Active", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = incident.Active},
            new SqlParameter("@IncidentID", System.Data.SqlDbType.BigInt){ Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.Incident.Any(e => e.IncidentID == id);
    }
    #endregion

    #endregion
}
