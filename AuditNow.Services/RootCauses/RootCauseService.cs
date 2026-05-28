using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuditNow.Services.RootCauses;

public class RootCauseService : IEntityService<RootCause>
{
    #region Fields
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;
    #endregion

    #region Ctor
    public RootCauseService(
        IEventPublisher eventPublisher,
        AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }
    #endregion

    #region Methods
    public Task<Result<int>> Delete(RootCause entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        var tExistingEntity = mDbContext.RootCause.Find(entity.RootCauseID);
        if(tExistingEntity == null)
            return Task.FromResult(Result<int>.Failure(
                $"Root Cause with ID {entity.RootCauseID} does not exist.",
                ErrorCodes.NotFound));

        if(tExistingEntity.RootCauseID != entity.RootCauseID)
            return Task.FromResult(Result<int>.Failure(
                "Entity ID mismatch.",
                ErrorCodes.IDMismatch));

        tExistingEntity.Active = false;
        int tRowsAffected = mDbContext.SaveChanges();

        return Task.FromResult(Result<int>.Success(tRowsAffected));
    }

    public async Task<Result<int>> DeleteAsync(RootCause entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        var tExistingEntity = await mDbContext.RootCause.FindAsync(entity.RootCauseID);
        if(tExistingEntity == null)
            return Result<int>.Failure(
                $"Root Cause with ID {entity.RootCauseID} does not exist.",
                ErrorCodes.NotFound);

        if(tExistingEntity.RootCauseID != entity.RootCauseID)
            return Result<int>.Failure(
                "Entity ID mismatch.",
                ErrorCodes.IDMismatch);

        tExistingEntity.Active = false;
        int tRowsAffected = await mDbContext.SaveChangesAsync();

        return Result<int>.Success(tRowsAffected);
    }

    public RootCause? GetById(int id)
    {
        Guard.Against.Null(id, nameof(id));

        var tRootCause = mDbContext.RootCause.Find(id);
        if(tRootCause is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tRootCause;
    }

    public async Task<RootCause?> GetByIdAsync(int id)
    {
        Guard.Against.Null(id, nameof(id));

        var tRootCause = await mDbContext.RootCause.FindAsync(id);
        if(tRootCause is null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tRootCause;
    }

    public IList<RootCause> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));

        List<RootCause> tRootCauses = new();
        foreach(var tId in ids)
        {
            var tRootCause = mDbContext.RootCause.Find(tId);
            if(tRootCause is not null)
                tRootCauses.Add(tRootCause);
        }

        return tRootCauses;
    }

    public async Task<IList<RootCause>> GetAllAsync()
    {
        var tQuery = mDbContext.RootCause
            .OrderBy(rc => rc.RootCauseID)
            .ThenBy(rc => rc.RootCauseName);

        return await tQuery.ToListAsync();
    }

    public IList<RootCause> GetAll()
    {
        var tQuery = mDbContext.RootCause
            .OrderBy(rc => rc.RootCauseID)
            .ThenBy(rc => rc.RootCauseName);

        return tQuery.ToList();
    }

    public IPagedList<RootCause> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        var tQuery = mDbContext.RootCause
            .OrderBy(rc => rc.RootCauseID)
            .ThenBy(rc => rc.RootCauseName);

        if(!showHidden)
            tQuery = (IOrderedQueryable<RootCause>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedList<RootCause>(tItems, pageIndex, pageSize, tTotal);
    }

    public async Task<IPagedList<RootCause>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        IOrderedQueryable<RootCause> tQuery = mDbContext.RootCause
            .OrderBy(rc => rc.RootCauseID)
            .ThenBy(rc => rc.RootCauseName);

        if(!showHidden)
            tQuery = (IOrderedQueryable<RootCause>)tQuery.Where(e => e.Active);

        var tTotal = tQuery.Count();

        var tItems = await tQuery
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedList<RootCause>(tItems, pageIndex, pageSize, tTotal);
    }

    public Task<Result<int>> Insert(RootCause entity)
    {
        if(entity.RootCauseName is not null && Exists(entity.RootCauseName))
            return Task.FromResult(Result<int>.Failure(
                $"Root Cause with name '{entity.RootCauseName}' already exists.",
                ErrorCodes.DuplicateName));

        mDbContext.RootCause.Add(entity);
        mDbContext.SaveChanges();

        return Task.FromResult(Result<int>.Success(entity.RootCauseID,
            $"Root Cause with name '{entity.RootCauseName}' successfully created."));
    }

    public async Task<Result<int>> InsertAsync(RootCause entity)
    {
        if(entity.RootCauseName is not null && Exists(entity.RootCauseName))
            return Result<int>.Failure(
                $"Root Cause with name '{entity.RootCauseName}' already exists.",
                ErrorCodes.DuplicateName);

        await mDbContext.RootCause.AddAsync(entity);

        try
        {
            await mDbContext.SaveChangesAsync();

            return Result<int>.Success(entity.RootCauseID,
                $"Root Cause with name '{entity.RootCauseName}' successfully created.");
        }
        catch(Exception ex)
        {
            return Result<int>.Failure(
                $"Insert failed: {ex.Message}",
                ErrorCodes.InsertFailed);
        }
    }

    public Task<Result<int>> Update(int id, RootCause entity)
    {
        var tRootCause = GetById(id);

        if(tRootCause is null)
            return Task.FromResult(Result<int>.Failure(
                "Root Cause not found.",
                ErrorCodes.NotFound));

        if(tRootCause.RootCauseID != entity.RootCauseID)
            return Task.FromResult(Result<int>.Failure(
                "Root Cause ID URL does not match the ID in request body.",
                ErrorCodes.IDMismatch));

        tRootCause.RootCauseName = entity.RootCauseName;
        tRootCause.Description = entity.Description;
        tRootCause.Active = entity.Active;
        tRootCause.LastUpdated = entity.LastUpdated;
        tRootCause.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = mDbContext.SaveChanges();
            return Task.FromResult(Result<int>.Success(tReturnValue));
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Task.FromResult(Result<int>.Failure(
                    "Root Cause not found.",
                    ErrorCodes.NotFound));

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

    public async Task<Result<int>> UpdateAsync(int id, RootCause entity)
    {
        var tRootCause = await GetByIdAsync(id);

        if(tRootCause is null)
            return Result<int>.Failure(
                "Root Cause not found.",
                ErrorCodes.NotFound);

        if(tRootCause.RootCauseID != entity.RootCauseID)
            return Result<int>.Failure(
                "Root Cause ID URL does not match the ID in request body.",
                ErrorCodes.IDMismatch);

        tRootCause.RootCauseName = entity.RootCauseName;
        tRootCause.Description = entity.Description;
        tRootCause.Active = entity.Active;
        tRootCause.LastUpdated = entity.LastUpdated;
        tRootCause.UpdatedBy = entity.UpdatedBy;

        try
        {
            int tReturnValue = await mDbContext.SaveChangesAsync();
            return Result<int>.Success(tReturnValue);
        }
        catch(DbUpdateConcurrencyException ex)
        {
            if(!Exists(id))
                return Result<int>.Failure(
                    "Root Cause not found.",
                    ErrorCodes.NotFound);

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
    #endregion

    #region Helpers
    private bool Exists(string rootCauseName)
    {
        return mDbContext.RootCause.Any(e => e.RootCauseName == rootCauseName);
    }

    private bool Exists(int id)
    {
        return mDbContext.RootCause.Any(e => e.RootCauseID == id);
    }
    #endregion
}