using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Audits;
using AuditNow.Data;
using AuditNow.Services.Audits.Models;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Data;

using static System.Collections.Specialized.BitVector32;

namespace AuditNow.Services.Audits;

public class AuditService : IEntityService<Audit>, IEntityTreeService<Audit>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    private static int mIdSeed;
    #endregion

    #region Ctor
    public AuditService(IEventPublisher eventPublisher, AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Audit?> GetAuditTreeById(int id)
    {
        if(id <= 0)
            return Task.FromResult<Audit?>(null);

        var tAudit = mDbContext.Audit
            .AsNoTracking()
            .AsSplitQuery()
            .Include(a => a.Sections)
                .ThenInclude(s => s.SubSections)
                    .ThenInclude(ss => ss.Paragraphs)
                        .ThenInclude(p => p.Clauses)
                            .ThenInclude(c => c.Questions)
            .FirstOrDefault(a => a.AuditID == id);

        return Task.FromResult(tAudit);
    }

    public async Task<Audit?> GetAuditTreeByIdAsync(int id)
    {
        if(id <= 0)
            return null;

        var tAudit = await mDbContext.Audit
            .AsNoTracking()
            .AsSplitQuery()
            .Include(a => a.Sections)
                .ThenInclude(s => s.SubSections)
                    .ThenInclude(ss => ss.Paragraphs)
                        .ThenInclude(p => p.Clauses)
                            .ThenInclude(c => c.Questions)
            .FirstOrDefaultAsync(a => a.AuditID == id);

        return tAudit;
    }

    public Task<Result<int>> Delete(Audit entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = mDbContext.Audit.Find(entity.AuditID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Audit with ID {entity.AuditID} does not exist.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tExistingEntity.AuditID != entity.AuditID)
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

    public async Task<Result<int>> DeleteAsync(Audit entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        // Get existing entity
        var tExistingEntity = await mDbContext.Audit.FindAsync(entity.AuditID);

        // If not found, return failure
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Audit with ID {entity.AuditID} does not exist.",
                 ErrorCodes.NotFound);

        // Verify IDs match
        if(tExistingEntity.AuditID != entity.AuditID)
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

    public Audit? GetById(int id)
    {
        if(id <= 0)
            return null;

        return mDbContext.Audit.Find(id);
    }

    public async Task<Audit?> GetByIdAsync(int id)
    {
        if(id <= 0)
            return null;

        var tAudit = await mDbContext.Audit.FindAsync(id);
        return tAudit;
    }

    public IList<Audit> GetByIds(int[] ids)
    {
        var tQuery = mDbContext.Audit.AsQueryable();
        return tQuery.Where(adt => ids.Contains(adt.AuditID)).ToList();
    }
    //

    public async Task<IList<Audit>> GetAllAsync()
    {
        var tQuery = mDbContext.Audit
                     .OrderBy(adt => adt.AuditID)
                     .ThenBy(adt => adt.AuditTitle);

        var tAudits = await tQuery.ToListAsync();

        return tAudits;
    }

    public IList<Audit> GetAll()
    {
        var tQuery = mDbContext.Audit
                     .OrderBy(adt => adt.AuditID)
                     .ThenBy(adt => adt.AuditTitle);

        var tAudits = tQuery.ToList();

        return tAudits;
    }

    public IPagedList<Audit> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        var tQuery = mDbContext.Audit
                     .OrderBy(adt => adt.AuditID)
                     .ThenBy(adt => adt.AuditTitle);

        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Audit ORDER BY AuditID, AuditTitle
         */
        //var tAudits = tQuery.AsEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Audit WHERE Active = 1 ORDER BY AuditID, AuditTitle
         */
        if(!showHidden)
            tQuery = (IOrderedQueryable<Audit>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList(); // Executes the query here

        return new PagedList<Audit>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<Audit>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        // Using IOrderedQueryable to allow ThenBy otherwise can use only OrderBy
        IOrderedQueryable<Audit> tQuery = mDbContext.Audit
                     .OrderBy(adt => adt.AuditID)
                     .ThenBy(adt => adt.AuditTitle);
        /* 
         * This is slow because it executes the query
         * and pulls all records into memory.
         * If the table has 100,000 records, it pulls all 100,000
         * 
         * SQL Executed: SELECT * FROM Audit ORDER BY AuditID, AuditTitle
         */
        //var tAudits = tQuery.AsAsyncEnumerable(); 

        /*
         * This is still a query, it applies the filter
         * before it executes therefore faster
         * If the table has 100,000 records, but only 10,000 are Active,
         * it only pulls those 10,000 active records
         * 
         * SQL Executed: SELECT * FROM Audit WHERE Active = 1 ORDER BY AuditID, AuditTitle
         */
        if(!showHidden)
            tQuery = (IOrderedQueryable<Audit>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(); // Executes the query here

        return new PagedList<Audit>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(Audit entity)
    {
        // Check for duplicate Audit Title
        if(entity.AuditTitle is not null && Exists(entity.AuditTitle))
            return Task.FromResult(Result<int>.Failure(
                $"Audit with title '{entity.AuditTitle}' already exists.",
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

        string tInsertSQL = $"EXEC sproc_AuditInsert {tFinalParams}";

        try
        {
            _ = mDbContext.Database.ExecuteSqlRaw(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@AuditID");
            int tEntityId = -1; // Execution failed, default value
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

    public async Task<Result<int>> InsertAsync(Audit entity)
    {
        // Check for duplicate Audit Title
        if(entity.AuditTitle is not null && Exists(entity.AuditTitle))
            return Result<int>.Failure(
                $"Audit with title '{entity.AuditTitle}' already exists.",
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

        string tInsertSQL = $"EXEC sproc_AuditInsert {tFinalParams}";

        try
        {
            _ = await mDbContext.Database.ExecuteSqlRawAsync(tInsertSQL, tParameters.ToArray());
            var tEntityIdParam = tParameters.FirstOrDefault(p => p.ParameterName == "@AuditID");
            int tEntityId = -1; // Execution failed, default value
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

    public Task<Result<int>> Update(int id, Audit entity)
    {
        // Fetch existing entity
        var tAudit = GetById(id);

        if(tAudit is null)
            return Task.FromResult(Result<int>.Failure(
                "Audit not found.",
                 ErrorCodes.NotFound));

        // Verify IDs match
        if(tAudit.AuditID != entity.AuditID)
            return Task.FromResult(Result<int>.Failure(
                "Audit ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch));

        // Update properties of the tracked entity
        tAudit.AuditGroupID = entity.AuditGroupID;
        tAudit.AuditTitle = entity.AuditTitle;
        tAudit.Font = entity.Font;
        tAudit.FontSize = entity.FontSize;
        tAudit.FontBold = entity.FontBold;
        tAudit.FontItalic = entity.FontItalic;
        tAudit.FontUnderline = entity.FontUnderline;
        tAudit.FontColour = entity.FontColour;
        tAudit.TextAlignment = entity.TextAlignment;
        tAudit.TotalAuditScore = entity.TotalAuditScore;
        tAudit.AuditRepresentativeRequired = entity.AuditRepresentativeRequired;
        tAudit.AuditSignOffRequired = entity.AuditSignOffRequired;
        tAudit.UserSignsOffAudit = entity.UserSignsOffAudit;
        tAudit.RepresentativeIsContact = entity.RepresentativeIsContact;
        tAudit.SignOffIsContact = entity.SignOffIsContact;
        tAudit.SignOffDeclaration = entity.SignOffDeclaration;
        tAudit.RefusalDeclaration = entity.RefusalDeclaration;
        tAudit.Objective = entity.Objective;
        tAudit.ExpectedDuration = entity.ExpectedDuration;
        tAudit.Passmark = entity.Passmark;
        tAudit.IsPassMarkPercent = entity.IsPassMarkPercent;
        tAudit.Author = entity.Author;
        tAudit.Approved = entity.Approved;
        tAudit.ApprovedID = entity.ApprovedID;
        tAudit.CoverLetterID = entity.CoverLetterID;
        tAudit.DateApproved = entity.DateApproved;
        tAudit.IsAllowApproveNoSampling = entity.IsAllowApproveNoSampling;
        tAudit.AutoNumber = entity.AutoNumber;
        tAudit.AllowApproveQuestionChange = entity.AllowApproveQuestionChange;
        tAudit.ReportProfileID = entity.ReportProfileID;
        tAudit.Active = entity.Active;
        tAudit.LastUpdated = entity.LastUpdated;
        tAudit.UpdatedBy = entity.UpdatedBy;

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
                    "Audit not found.",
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

    public async Task<Result<int>> UpdateAsync(int id, Audit entity)
    {
        // Fetch existing tracked entity
        var tAudit = await GetByIdAsync(id);

        if(tAudit is null)
            return Result<int>.Failure(
                "Audit not found.",
                 ErrorCodes.NotFound);

        if(tAudit.AuditID != entity.AuditID)
            return Result<int>.Failure(
                "Audit ID URL does not match the ID in request body.",
                 ErrorCodes.IDMismatch);

        // Update properties of the tracked entity
        tAudit.AuditGroupID = entity.AuditGroupID;
        tAudit.AuditTitle = entity.AuditTitle;
        tAudit.Font = entity.Font;
        tAudit.FontSize = entity.FontSize;
        tAudit.FontBold = entity.FontBold;
        tAudit.FontItalic = entity.FontItalic;
        tAudit.FontUnderline = entity.FontUnderline;
        tAudit.FontColour = entity.FontColour;
        tAudit.TextAlignment = entity.TextAlignment;
        tAudit.TotalAuditScore = entity.TotalAuditScore;
        tAudit.AuditRepresentativeRequired = entity.AuditRepresentativeRequired;
        tAudit.AuditSignOffRequired = entity.AuditSignOffRequired;
        tAudit.UserSignsOffAudit = entity.UserSignsOffAudit;
        tAudit.RepresentativeIsContact = entity.RepresentativeIsContact;
        tAudit.SignOffIsContact = entity.SignOffIsContact;
        tAudit.SignOffDeclaration = entity.SignOffDeclaration;
        tAudit.RefusalDeclaration = entity.RefusalDeclaration;
        tAudit.Objective = entity.Objective;
        tAudit.ExpectedDuration = entity.ExpectedDuration;
        tAudit.Passmark = entity.Passmark;
        tAudit.IsPassMarkPercent = entity.IsPassMarkPercent;
        tAudit.Author = entity.Author;
        tAudit.Approved = entity.Approved;
        tAudit.ApprovedID = entity.ApprovedID;
        tAudit.CoverLetterID = entity.CoverLetterID;
        tAudit.DateApproved = entity.DateApproved;
        tAudit.IsAllowApproveNoSampling = entity.IsAllowApproveNoSampling;
        tAudit.AutoNumber = entity.AutoNumber;
        tAudit.AllowApproveQuestionChange = entity.AllowApproveQuestionChange;
        tAudit.ReportProfileID = entity.ReportProfileID;
        tAudit.Active = entity.Active;
        tAudit.LastUpdated = entity.LastUpdated;
        tAudit.UpdatedBy = entity.UpdatedBy;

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
                    "Audit not found.",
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

    /// <summary>
    /// Converts the Audit Tree structure into a flat list
    /// </summary>
    /// <param name="sections"></param>
    /// <returns></returns>
    public Task<List<AuditTreeItemDto>?> FlattenAuditTree(IEnumerable<SectionTreeDto> sections)
    {
        var flatTree = AuditTreeFlattener.Flatten(sections);       

        return Task.FromResult<List<AuditTreeItemDto>?>(flatTree);
    }

    #region Helpers
    /// <summary>
    /// Generates insert Sql Parameters for a new Audit
    /// </summary>
    /// <param name="audit">Audit</param>
    /// <returns>List of SqlParameters</returns>
    private List<SqlParameter> GenerateInsertParameter(Audit audit)
    {
        List<SqlParameter> tParameters = new List<SqlParameter>()
        {
            new SqlParameter("@AuditGroupID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = audit.AuditGroupID},
            new SqlParameter("@AuditTitle", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = audit.AuditTitle},
            new SqlParameter("@Font", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = audit.Font},
            new SqlParameter("@FontSize", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = audit.FontSize},
            new SqlParameter("@FontBold", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = audit.FontBold},
            new SqlParameter("@FontItalic", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = audit.FontItalic},
            new SqlParameter("@FontUnderline", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = audit.FontUnderline},
            new SqlParameter("@FontColour", System.Data.SqlDbType.Decimal){ Direction = System.Data.ParameterDirection.Input, Value = audit.FontColour},
            new SqlParameter("@TextAlignment", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = audit.TextAlignment},
            new SqlParameter("@TotalAuditScore", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = audit.TotalAuditScore},
            new SqlParameter("@AuditRepresentativeRequired", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = audit.AuditRepresentativeRequired},
            new SqlParameter("@AuditSignOffRequired", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = audit.AuditSignOffRequired},
            new SqlParameter("@UserSignsOffAudit", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = audit.UserSignsOffAudit},
            new SqlParameter("@RepresentativeIsContact", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = audit.RepresentativeIsContact},
            new SqlParameter("@SignOffIsContact", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = audit.SignOffIsContact},
            new SqlParameter("@SignOffDeclaration", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = audit.SignOffDeclaration},
            new SqlParameter("@RefusalDeclaration", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = audit.RefusalDeclaration},
            new SqlParameter("@Objective", System.Data.SqlDbType.NText){ Direction = System.Data.ParameterDirection.Input, Value = audit.Objective},
            new SqlParameter("@ExpectedDuration", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = audit.ExpectedDuration},
            new SqlParameter("@Passmark", System.Data.SqlDbType.Float){ Direction = System.Data.ParameterDirection.Input, Value = audit.Passmark},
            new SqlParameter("@IsPassMarkPercent", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = audit.IsPassMarkPercent},
            new SqlParameter("@Author", System.Data.SqlDbType.VarChar){ Direction = System.Data.ParameterDirection.Input, Value = audit.Author},
            new SqlParameter("@Approved", System.Data.SqlDbType.Bit){ Direction = System.Data.ParameterDirection.Input, Value = audit.Approved},
            new SqlParameter("@ApprovedID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = audit.ApprovedID},
            new SqlParameter("@CoverLetterID", System.Data.SqlDbType.Int){ Direction = System.Data.ParameterDirection.Input, Value = audit.CoverLetterID},
            new SqlParameter("@DateApproved", System.Data.SqlDbType.DateTime) { Direction = System.Data.ParameterDirection.Input, Value = audit.DateApproved},
            new SqlParameter("@IsAllowApproveNoSampling", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = audit.IsAllowApproveNoSampling},
            new SqlParameter("@AutoNumber", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input,  Value = audit.AutoNumber },
            new SqlParameter("@AllowApproveQuestionChange", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = audit.AllowApproveQuestionChange },
            new SqlParameter("@ReportProfileID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Input, Value = audit.ReportProfileID },
            new SqlParameter("@UpdatedBy", System.Data.SqlDbType.VarChar) { Direction = System.Data.ParameterDirection.Input,  Value = audit.UpdatedBy },
            new SqlParameter("@Active", System.Data.SqlDbType.Bit) { Direction = System.Data.ParameterDirection.Input, Value = audit.Active },
            new SqlParameter("@AuditID", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output},
        };

        return tParameters;
    }

    /// <summary>
    /// Check if specific Audit exists
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private bool Exists(int id)
    {
        return mDbContext.Audit.Any(e => e.AuditID == id);
    }

    private bool Exists(string auditTitle)
    {
        return mDbContext.Audit.Any(e => EF.Functions.Like(e.AuditTitle, $"%{auditTitle}%"));
    }

    #endregion

    #endregion
}

#region Audit Tree Flattener
public static class AuditTreeFlattener
{
    private static int mIdSeed = 1;

    private static int NextId() => mIdSeed++;
    public static List<AuditTreeItemDto> Flatten(IEnumerable<SectionTreeDto> sections)
    {
        mIdSeed = 1;
        var result = new List<AuditTreeItemDto>();

        foreach(var section in sections)
        {
            var sectionId = NextId();

            result.Add(new AuditTreeItemDto
            {
                Id = sectionId,
                ParentId = null,
                Level = "Section",
                Number = section.SectionNumber,
                Title = section.SectionTitle,
                Score = section.TotalSectionScore,
                Active = section.Active
            });

            FlattenSubSections(section.SubSections, sectionId, result);
        }

        return result;
    }

    private static void FlattenSubSections(
            IEnumerable<SubSectionTreeDto> subSections,
            int parentId,
            List<AuditTreeItemDto> result)
    {
        if(subSections == null) return;

        foreach(var tSubSection in subSections)
        {
            var tSubSectionId = NextId();

            result.Add(new AuditTreeItemDto
            {
                Id = tSubSectionId,
                ParentId = parentId,
                Level = "SubSection",
                Number = tSubSection.SubSectionNumber,
                Title = tSubSection.SubSectionTitle,
                Score = tSubSection.TotalSubSectionScore,
                Active = tSubSection.Active
            });

            FlattenParagraphs(tSubSection.Paragraphs, tSubSectionId, result);
        }
    }

    private static void FlattenParagraphs(
        IEnumerable<ParagraphTreeDto> paragraphs,
        int parentId,
        List<AuditTreeItemDto> result)
    {
        if(paragraphs == null) return;

        foreach(var tParagraph in paragraphs)
        {
            var paraId = NextId();

            result.Add(new AuditTreeItemDto
            {
                Id = paraId,
                ParentId = parentId,
                Level = "Paragraph",
                Number = tParagraph.ParagraphNumber,
                Title = tParagraph.ParagraphTitle,
                Score = tParagraph.TotalParagraphScore,
                Active = tParagraph.Active
            });

            FlattenClauses(tParagraph.Clauses, paraId, result);
        }
    }

    private static void FlattenClauses(
    IEnumerable<ClauseTreeDto> clauses,
    int parentId,
    List<AuditTreeItemDto> result)
    {
        if(clauses == null) return;

        foreach(var tClause in clauses)
        {
            var clauseId = NextId();

            result.Add(new AuditTreeItemDto
            {
                Id = clauseId,
                ParentId = parentId,
                Level = "Clause",
                Number = tClause.ClauseNumber,
                Title = tClause.Clause ?? tClause.ClauseTitle,
                Score = tClause.TotalClauseScore,
                Active = tClause.Active
            });

            FlattenQuestions(tClause.Questions, clauseId, result);
        }
    }

    private static void FlattenQuestions(
        IEnumerable<QuestionTreeDto> questions,
        int parentId,
        List<AuditTreeItemDto> result)
    {
        if(questions == null) return;

        foreach(var tQuestion in questions)
        {
            result.Add(new AuditTreeItemDto
            {
                Id = NextId(),
                ParentId = parentId,
                Level = "Question",
                Number = tQuestion.QuestionNumber,
                Title = tQuestion.Question,
                Score = tQuestion.QuestionTotalScore,
                Active = tQuestion.Active
            });
        }
    }
}

#endregion
