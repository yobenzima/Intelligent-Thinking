using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.EntityFrameworkCore;

namespace AuditNow.Services.Statuses;

public class StatusService : IEntityService<Status>
{
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;

    public StatusService(IEventPublisher eventPublisher, AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }

    public Task<Result<int>> Delete(Status entity)
    {
        Guard.Against.Null(entity, nameof(entity));
        var tExisting = mDbContext.Status.Find(entity.StatusID);
        if(tExisting == null)
            return Task.FromResult(Result<int>.Failure($"Status with ID {entity.StatusID} does not exist.", ErrorCodes.NotFound));

        tExisting.Active = false;
        return Task.FromResult(Result<int>.Success(mDbContext.SaveChanges()));
    }

    public async Task<Result<int>> DeleteAsync(Status entity)
    {
        Guard.Against.Null(entity, nameof(entity));
        var tExisting = await mDbContext.Status.FindAsync(entity.StatusID);
        if(tExisting == null)
            return Result<int>.Failure($"Status with ID {entity.StatusID} does not exist.", ErrorCodes.NotFound);

        tExisting.Active = false;
        return Result<int>.Success(await mDbContext.SaveChangesAsync());
    }

    public Status? GetById(int id)
    {
        var tEntity = mDbContext.Status.Find(id);
        if(tEntity == null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tEntity;
    }

    public async Task<Status?> GetByIdAsync(int id)
    {
        var tEntity = await mDbContext.Status.FindAsync(id);
        if(tEntity == null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tEntity;
    }

    public IList<Status> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));
        var tEntities = new List<Status>();
        foreach(var id in ids)
        {
            var item = mDbContext.Status.Find(id);
            if(item != null)
                tEntities.Add(item);
        }

        return tEntities;
    }

    public IList<Status> GetAll()
    {
        return mDbContext.Status
            .OrderBy(x => x.StatusID)
            .ThenBy(x => x.StatusName)
            .ToList();
    }

    public async Task<IList<Status>> GetAllAsync()
    {
        return await mDbContext.Status
            .OrderBy(x => x.StatusID)
            .ThenBy(x => x.StatusName)
            .ToListAsync();
    }

    public IPagedList<Status> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        IOrderedQueryable<Status> tQuery = mDbContext.Status
            .OrderBy(x => x.StatusID)
            .ThenBy(x => x.StatusName);

        if(!showHidden)
            tQuery = (IOrderedQueryable<Status>)tQuery.Where(x => x.Active);

        var total = tQuery.Count();
        var items = tQuery.Skip(pageIndex * pageSize).Take(pageSize).ToList();
        return new PagedList<Status>(items, pageIndex, pageSize, total);
    }

    public async Task<IPagedList<Status>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        IOrderedQueryable<Status> tQuery = mDbContext.Status
            .OrderBy(x => x.StatusID)
            .ThenBy(x => x.StatusName);

        if(!showHidden)
            tQuery = (IOrderedQueryable<Status>)tQuery.Where(x => x.Active);

        var total = tQuery.Count();
        var items = await tQuery.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync();
        return new PagedList<Status>(items, pageIndex, pageSize, total);
    }

    public Task<Result<int>> Insert(Status entity)
    {
        if(entity.StatusName != null && Exists(entity.StatusName))
            return Task.FromResult(Result<int>.Failure($"Status with name '{entity.StatusName}' already exists.", ErrorCodes.DuplicateName));

        mDbContext.Status.Add(entity);
        mDbContext.SaveChanges();
        return Task.FromResult(Result<int>.Success(entity.StatusID, $"Status '{entity.StatusName}' created."));
    }

    public async Task<Result<int>> InsertAsync(Status entity)
    {
        if(entity.StatusName != null && Exists(entity.StatusName))
            return Result<int>.Failure($"Status with name '{entity.StatusName}' already exists.", ErrorCodes.DuplicateName);

        await mDbContext.Status.AddAsync(entity);
        await mDbContext.SaveChangesAsync();
        return Result<int>.Success(entity.StatusID, $"Status '{entity.StatusName}' created.");
    }

    public Task<Result<int>> Update(int id, Status entity)
    {
        var tExisting = GetById(id);
        if(tExisting == null)
            return Task.FromResult(Result<int>.Failure("Status not found.", ErrorCodes.NotFound));

        if(tExisting.StatusID != entity.StatusID)
            return Task.FromResult(Result<int>.Failure("Status ID mismatch.", ErrorCodes.IDMismatch));

        tExisting.StatusName = entity.StatusName;
        tExisting.Colour = entity.Colour;
        tExisting.IsOpen = entity.IsOpen;
        tExisting.IsClosed = entity.IsClosed;
        tExisting.IsPendingClosure = entity.IsPendingClosure;
        tExisting.Comments = entity.Comments;
        tExisting.Active = entity.Active;
        tExisting.LastUpdated = entity.LastUpdated;
        tExisting.UpdatedBy = entity.UpdatedBy;

        return Task.FromResult(Result<int>.Success(mDbContext.SaveChanges()));
    }

    public async Task<Result<int>> UpdateAsync(int id, Status entity)
    {
        var tExisting = await GetByIdAsync(id);
        if(tExisting == null)
            return Result<int>.Failure("Status not found.", ErrorCodes.NotFound);

        if(tExisting.StatusID != entity.StatusID)
            return Result<int>.Failure("Status ID mismatch.", ErrorCodes.IDMismatch);

        tExisting.StatusName = entity.StatusName;
        tExisting.Colour = entity.Colour;
        tExisting.IsOpen = entity.IsOpen;
        tExisting.IsClosed = entity.IsClosed;
        tExisting.IsPendingClosure = entity.IsPendingClosure;
        tExisting.Comments = entity.Comments;
        tExisting.Active = entity.Active;
        tExisting.LastUpdated = entity.LastUpdated;
        tExisting.UpdatedBy = entity.UpdatedBy;

        await mDbContext.SaveChangesAsync();
        return Result<int>.Success(tExisting.StatusID);
    }

    public bool Exists(int id) => mDbContext.Status.Any(x => x.StatusID == id);

    public bool Exists(string name) => mDbContext.Status.Any(x => x.StatusName == name);
}
