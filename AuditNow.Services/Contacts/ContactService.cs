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

namespace AuditNow.Services.Contacts;

public class ContactService : IEntityService<Contact>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public ContactService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(Contact entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Contact.Find(entity.ContactID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Contact with ID {entity.ContactID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.ContactID != entity.ContactID)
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

    public async Task<Result<int>> DeleteAsync(Contact entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Contact.FindAsync(entity.ContactID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Contact with ID {entity.ContactID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.ContactID != entity.ContactID)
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

    public Contact? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tContact = mDbContext.Contact.Find(id);

        if(tContact is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tContact;
    }

    public async Task<Contact?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        // Fetch the entity
        var tContact = await mDbContext.Contact.FindAsync(id);

        if(tContact is null)
            throw new KeyNotFoundException($"Entity with tId {id} not found.");

        return tContact;
    }

    public IList<Contact> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<Contact> tContacts = new();
        foreach(var tId in ids)
        {
            var tContact = mDbContext.Contact.Find(tId);
            if(tContact is not null)
                tContacts.Add(tContact);
        }
        return tContacts;
    }

    public async Task<IList<Contact>> GetAllAsync()
    {
        var tQuery = mDbContext.Contact
                     .OrderBy(c => c.ContactID)
                     .ThenBy(c => c.Lastname);

        var tContacts = await tQuery.ToListAsync();

        return tContacts;
    }

    public IList<Contact> GetAll()
    {
        var tQuery = mDbContext.Contact
                     .OrderBy(c => c.ContactID)
                     .ThenBy(c => c.Lastname);

        var tContacts = tQuery.ToList();

        return tContacts;
    }

    public IPagedList<Contact> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        var tQuery = mDbContext.Contact
                     .OrderBy(c => c.ContactID)
                     .ThenBy(c => c.Lastname);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Contact ORDER BY ContactID, Lastname
         */
        //var tContacts = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Contact WHERE Active = 1 ORDER BY ContactID, Lastname
         */
        if(!showHidden)
            tQuery = (IOrderedQueryable<Contact>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Contact>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Contact>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Contact> tQuery = mDbContext.Contact
                     .OrderBy(c => c.ContactID)
                     .ThenBy(c => c.Lastname);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Contact ORDER BY ContactID, Lastname
         */
        //var tContacts = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Contact WHERE Active = 1 ORDER BY ContactID, Lastname
         */
        if(!showHidden)
            tQuery = (IOrderedQueryable<Contact>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Contact>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Contact entity)
    {
        // Check for duplicate email if email is provided
        if(entity.Email is not null && Exists(entity.Email))
            return Task.FromResult(Result<int>.Failure(
                $"Email address '{entity.Email}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_ContactInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@ContactID");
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

    public async Task<Result<int>> InsertAsync(Contact entity)
    {
        Guard.Against.Null(entity, nameof(entity));
        // Check for duplicate email if email is provided
        if(entity.Email is not null && Exists(entity.Email))
            return Result<int>.Failure(
                $"Contact '{entity.Email}' already exists.",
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
        string tInsertSQL = $"EXEC sproc_ContactInsert {tFinalParams}";

        try
        {
            //int tEntityId = -1; // Execution failed, default value
            int tEntityId = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@ContactID");
            if(tEntityIdParam != null && tEntityIdParam.Value != DBNull.Value)
                tEntityId = (int)tEntityIdParam.Value;

            // Check if insert was successful
            if(tEntityId <= 0)
                return Result<int>.Failure(
                    "Insert failed. No ID returned from database.",
                     ErrorCodes.InsertFailed);

            //if(tEntityId > 0)
            //    mEventPublisher?.EntityInserted(entity);

            return Result<int>.Success(tEntityId,
                $"Contact with name '{entity.FirstName} {entity.Lastname}' successfully created.");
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

    public Task<Result<int>> Update(int id, Contact entity)
    {
        // Fetch existing entity
        var tContact = GetById(id);

        if(tContact is null)
            return Task.FromResult(Result<int>.Failure(
                "Contact not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tContact.ContactID != entity.ContactID)
            return Task.FromResult(Result<int>.Failure(
                "Contact ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tContact.Salutation = entity.Salutation;
        tContact.FirstName = entity.FirstName;
        tContact.Lastname = entity.Lastname;
        tContact.JobTitle = entity.JobTitle;
        tContact.ResponsiblePersonID = entity.ResponsiblePersonID;
        tContact.Email = entity.Email;
        tContact.AddressSameAsSite = entity.AddressSameAsSite;
        tContact.Address1 = entity.Address1;
        tContact.Address2 = entity.Address2;
        tContact.Address3 = entity.Address3;
        tContact.Address4 = entity.Address4;
        tContact.PostCode = entity.PostCode;
        tContact.Tel = entity.Tel;
        tContact.Fax = entity.Fax;
        tContact.Mobile = entity.Mobile;
        tContact.Password = entity.Password;
        tContact.AllowTakeAction = entity.AllowTakeAction;
        tContact.AllowNewIncident = entity.AllowNewIncident;
        tContact.SendEmail = entity.SendEmail;
        tContact.SendSMS = entity.SendSMS;
        tContact.Active = entity.Active;
        tContact.LastUpdated = entity.LastUpdated;
        tContact.UpdatedBy = entity.UpdatedBy;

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
                    "Contact not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Contact entity)
    {
        Guard.Against.Null(entity, nameof(entity));
        // Fetch existing tracked entity
        var tContact = await GetByIdAsync(id);

        if(tContact is null)
            return Result<int>.Failure(
                "Contact not found.",
                 ErrorCodes.NotFound);

        if(tContact.ContactID != entity.ContactID)
            return Result<int>.Failure(
                "Contact ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tContact.Salutation = entity.Salutation;
        tContact.FirstName = entity.FirstName;
        tContact.Lastname = entity.Lastname;
        tContact.JobTitle = entity.JobTitle;
        tContact.ResponsiblePersonID = entity.ResponsiblePersonID;
        tContact.Email = entity.Email;
        tContact.AddressSameAsSite = entity.AddressSameAsSite;
        tContact.Address1 = entity.Address1;
        tContact.Address2 = entity.Address2;
        tContact.Address3 = entity.Address3;
        tContact.Address4 = entity.Address4;
        tContact.PostCode = entity.PostCode;
        tContact.Tel = entity.Tel;
        tContact.Fax = entity.Fax;
        tContact.Mobile = entity.Mobile;
        tContact.Password = entity.Password;
        tContact.AllowTakeAction = entity.AllowTakeAction;
        tContact.AllowNewIncident = entity.AllowNewIncident;
        tContact.SendEmail = entity.SendEmail;
        tContact.SendSMS = entity.SendSMS;
        tContact.Active = entity.Active;
        tContact.LastUpdated = entity.LastUpdated;
        tContact.UpdatedBy = entity.UpdatedBy;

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
                    "Contact not found.",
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
    /// Generates insert Sql Parameters for a new Contact
    /// </summary>
    /// <param name="contact">Contact</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Contact contact)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@Salutation", System.Data.SqlDbType.VarChar, 12) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Salutation ?? DBNull.Value },
            new SqlParameter("@FirstName", System.Data.SqlDbType.VarChar, 25) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.FirstName ?? DBNull.Value },
            new SqlParameter("@Lastname", System.Data.SqlDbType.VarChar, 25) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Lastname ?? DBNull.Value },
            new SqlParameter("@JobTitle", System.Data.SqlDbType.VarChar, 50) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.JobTitle ?? DBNull.Value },
            new SqlParameter("@ResponsiblePersonID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Input, Value = contact.ResponsiblePersonID.HasValue ? (object)contact.ResponsiblePersonID.Value : DBNull.Value },
            new SqlParameter("@Email", System.Data.SqlDbType.VarChar, 125) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Email ?? DBNull.Value },
            new SqlParameter("@AddressSameAsSite", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = contact.AddressSameAsSite },
            new SqlParameter("@Address1", System.Data.SqlDbType.VarChar, 75) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Address1 ?? DBNull.Value },
            new SqlParameter("@Address2", System.Data.SqlDbType.VarChar, 75) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Address2 ?? DBNull.Value },
            new SqlParameter("@Address3", System.Data.SqlDbType.VarChar, 75) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Address3 ?? DBNull.Value },
            new SqlParameter("@Address4", System.Data.SqlDbType.VarChar, 75) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Address4 ?? DBNull.Value },
            new SqlParameter("@PostCode", System.Data.SqlDbType.VarChar, 15) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.PostCode ?? DBNull.Value },
            new SqlParameter("@Tel", System.Data.SqlDbType.VarChar, 25) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Tel ?? DBNull.Value },
            new SqlParameter("@Fax", System.Data.SqlDbType.VarChar, 25) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Fax ?? DBNull.Value },
            new SqlParameter("@Mobile", System.Data.SqlDbType.VarChar, 25) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Mobile ?? DBNull.Value },
            new SqlParameter("@Password", System.Data.SqlDbType.VarChar, 50) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.Password ?? DBNull.Value },
            new SqlParameter("@AllowTakeAction", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = contact.AllowTakeAction.HasValue ? (object)contact.AllowTakeAction.Value : DBNull.Value },
            new SqlParameter("@AllowNewIncident", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = contact.AllowNewIncident.HasValue ? (object)contact.AllowNewIncident.Value : DBNull.Value },
            new SqlParameter("@SendEmail", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = contact.SendEmail },
            new SqlParameter("@SendSMS", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = contact.SendSMS },
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar, 25) { Direction = System.Data.ParameterDirection.Input, Value = (object?)contact.UpdatedBy ?? DBNull.Value },
            new SqlParameter("@Active", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = contact.Active },
            new SqlParameter("@ContactID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output }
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
        return mDbContext.Contact.Any(e => e.ContactID == id);
    }

    private bool Exists(string contactEmail)
    {
        return mDbContext.Contact.Any(e => e.Email != null && e.Email.ToLower() == contactEmail.ToLower());
    }
    #endregion

    #endregion
}
