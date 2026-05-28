using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.EntityFrameworkCore;

namespace AuditNow.Services.ResponsiblePersons;

public class ResponsiblePersonService : IEntityService<ResponsiblePerson>
{
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;

    public ResponsiblePersonService(IEventPublisher eventPublisher, AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }

    public Task<Result<int>> Delete(ResponsiblePerson entity)
    {
        Guard.Against.Null(entity, nameof(entity));
        var tExisting = mDbContext.ResponsiblePerson.Find(entity.ResponsiblePersonID);
        if(tExisting == null)
            return Task.FromResult(Result<int>.Failure($"Responsible Person with ID {entity.ResponsiblePersonID} does not exist.", ErrorCodes.NotFound));

        tExisting.Active = false;
        return Task.FromResult(Result<int>.Success(mDbContext.SaveChanges()));
    }

    public async Task<Result<int>> DeleteAsync(ResponsiblePerson entity)
    {
        Guard.Against.Null(entity, nameof(entity));
        var tExisting = await mDbContext.ResponsiblePerson.FindAsync(entity.ResponsiblePersonID);
        if(tExisting == null)
            return Result<int>.Failure($"Responsible Person with ID {entity.ResponsiblePersonID} does not exist.", ErrorCodes.NotFound);

        tExisting.Active = false;
        return Result<int>.Success(await mDbContext.SaveChangesAsync());
    }

    public ResponsiblePerson? GetById(int id)
    {
        var tEntity = mDbContext.ResponsiblePerson.Find(id);
        if(tEntity == null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tEntity;
    }

    public async Task<ResponsiblePerson?> GetByIdAsync(int id)
    {
        var tEntity = await mDbContext.ResponsiblePerson.FindAsync(id);
        if(tEntity == null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tEntity;
    }

    public IList<ResponsiblePerson> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));
        var tEntities = new List<ResponsiblePerson>();
        foreach(var id in ids)
        {
            var item = mDbContext.ResponsiblePerson.Find(id);
            if(item != null)
                tEntities.Add(item);
        }

        return tEntities;
    }

    public IList<ResponsiblePerson> GetAll()
    {
        return mDbContext.ResponsiblePerson
            .OrderBy(x => x.ResponsiblePersonID)
            .ThenBy(x => x.ResponsiblePersonName)
            .ToList();
    }

    public async Task<IList<ResponsiblePerson>> GetAllAsync()
    {
        return await mDbContext.ResponsiblePerson
            .OrderBy(x => x.ResponsiblePersonID)
            .ThenBy(x => x.ResponsiblePersonName)
            .ToListAsync();
    }

    public IPagedList<ResponsiblePerson> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        IOrderedQueryable<ResponsiblePerson> tQuery = mDbContext.ResponsiblePerson
            .OrderBy(x => x.ResponsiblePersonID)
            .ThenBy(x => x.ResponsiblePersonName);

        if(!showHidden)
            tQuery = (IOrderedQueryable<ResponsiblePerson>)tQuery.Where(x => x.Active);

        var total = tQuery.Count();
        var items = tQuery.Skip(pageIndex * pageSize).Take(pageSize).ToList();
        return new PagedList<ResponsiblePerson>(items, pageIndex, pageSize, total);
    }

    public async Task<IPagedList<ResponsiblePerson>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        IOrderedQueryable<ResponsiblePerson> tQuery = mDbContext.ResponsiblePerson
            .OrderBy(x => x.ResponsiblePersonID)
            .ThenBy(x => x.ResponsiblePersonName);

        if(!showHidden)
            tQuery = (IOrderedQueryable<ResponsiblePerson>)tQuery.Where(x => x.Active);

        var total = tQuery.Count();
        var items = await tQuery.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync();
        return new PagedList<ResponsiblePerson>(items, pageIndex, pageSize, total);
    }

    public Task<Result<int>> Insert(ResponsiblePerson entity)
    {
        if(entity.ResponsiblePersonName != null && Exists(entity.ResponsiblePersonName))
            return Task.FromResult(Result<int>.Failure($"Responsible Person with name '{entity.ResponsiblePersonName}' already exists.", ErrorCodes.DuplicateName));

        mDbContext.ResponsiblePerson.Add(entity);
        mDbContext.SaveChanges();
        return Task.FromResult(Result<int>.Success(entity.ResponsiblePersonID, $"Responsible Person '{entity.ResponsiblePersonName}' created."));
    }

    public async Task<Result<int>> InsertAsync(ResponsiblePerson entity)
    {
        if(entity.ResponsiblePersonName != null && Exists(entity.ResponsiblePersonName))
            return Result<int>.Failure($"Responsible Person with name '{entity.ResponsiblePersonName}' already exists.", ErrorCodes.DuplicateName);

        await mDbContext.ResponsiblePerson.AddAsync(entity);
        await mDbContext.SaveChangesAsync();
        return Result<int>.Success(entity.ResponsiblePersonID, $"Responsible Person '{entity.ResponsiblePersonName}' created.");
    }

    public Task<Result<int>> Update(int id, ResponsiblePerson entity)
    {
        var tExisting = GetById(id);
        if(tExisting == null)
            return Task.FromResult(Result<int>.Failure("Responsible Person not found.", ErrorCodes.NotFound));

        if(tExisting.ResponsiblePersonID != entity.ResponsiblePersonID)
            return Task.FromResult(Result<int>.Failure("Responsible Person ID mismatch.", ErrorCodes.IDMismatch));

        tExisting.ResponsiblePersonName = entity.ResponsiblePersonName;
        tExisting.Comments = entity.Comments;
        tExisting.Active = entity.Active;
        tExisting.LastUpdated = entity.LastUpdated;
        tExisting.UpdatedBy = entity.UpdatedBy;

        return Task.FromResult(Result<int>.Success(mDbContext.SaveChanges()));
    }

    public async Task<Result<int>> UpdateAsync(int id, ResponsiblePerson entity)
    {
        var tExisting = await GetByIdAsync(id);
        if(tExisting == null)
            return Result<int>.Failure("Responsible Person not found.", ErrorCodes.NotFound);

        if(tExisting.ResponsiblePersonID != entity.ResponsiblePersonID)
            return Result<int>.Failure("Responsible Person ID mismatch.", ErrorCodes.IDMismatch);

        tExisting.ResponsiblePersonName = entity.ResponsiblePersonName;
        tExisting.Comments = entity.Comments;
        tExisting.Active = entity.Active;
        tExisting.LastUpdated = entity.LastUpdated;
        tExisting.UpdatedBy = entity.UpdatedBy;

        await mDbContext.SaveChangesAsync();
        return Result<int>.Success(tExisting.ResponsiblePersonID);
    }

    public bool Exists(int id) => mDbContext.ResponsiblePerson.Any(x => x.ResponsiblePersonID == id);

    public bool Exists(string name) => mDbContext.ResponsiblePerson.Any(x => x.ResponsiblePersonName == name);
}
