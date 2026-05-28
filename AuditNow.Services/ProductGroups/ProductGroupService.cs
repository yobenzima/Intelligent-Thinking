using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.Events;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.EntityFrameworkCore;

namespace AuditNow.Services.ProductGroups;

public class ProductGroupService : IEntityService<ProductGroup>
{
    private readonly IEventPublisher mEventPublisher;
    private readonly AuditNowDbContext mDbContext;

    public ProductGroupService(IEventPublisher eventPublisher, AuditNowDbContext dbContext)
    {
        mEventPublisher = eventPublisher;
        mDbContext = dbContext;
    }

    public Task<Result<int>> Delete(ProductGroup entity)
    {
        Guard.Against.Null(entity, nameof(entity));
        var tExisting = mDbContext.ProductGroup.Find(entity.ProductGroupID);
        if(tExisting == null)
            return Task.FromResult(Result<int>.Failure($"Product Group with ID {entity.ProductGroupID} does not exist.", ErrorCodes.NotFound));

        tExisting.Active = false;
        return Task.FromResult(Result<int>.Success(mDbContext.SaveChanges()));
    }

    public async Task<Result<int>> DeleteAsync(ProductGroup entity)
    {
        Guard.Against.Null(entity, nameof(entity));
        var tExisting = await mDbContext.ProductGroup.FindAsync(entity.ProductGroupID);
        if(tExisting == null)
            return Result<int>.Failure($"Product Group with ID {entity.ProductGroupID} does not exist.", ErrorCodes.NotFound);

        tExisting.Active = false;
        return Result<int>.Success(await mDbContext.SaveChangesAsync());
    }

    public ProductGroup? GetById(int id)
    {
        var tEntity = mDbContext.ProductGroup.Find(id);
        if(tEntity == null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tEntity;
    }

    public async Task<ProductGroup?> GetByIdAsync(int id)
    {
        var tEntity = await mDbContext.ProductGroup.FindAsync(id);
        if(tEntity == null)
            throw new KeyNotFoundException($"Entity with Id {id} not found.");

        return tEntity;
    }

    public IList<ProductGroup> GetByIds(int[] ids)
    {
        Guard.Against.Null(ids, nameof(ids));
        var tEntities = new List<ProductGroup>();
        foreach(var id in ids)
        {
            var item = mDbContext.ProductGroup.Find(id);
            if(item != null)
                tEntities.Add(item);
        }

        return tEntities;
    }

    public IList<ProductGroup> GetAll()
    {
        return mDbContext.ProductGroup
            .OrderBy(x => x.ProductGroupID)
            .ThenBy(x => x.ProductGroupName)
            .ToList();
    }

    public async Task<IList<ProductGroup>> GetAllAsync()
    {
        return await mDbContext.ProductGroup
            .OrderBy(x => x.ProductGroupID)
            .ThenBy(x => x.ProductGroupName)
            .ToListAsync();
    }

    public IPagedList<ProductGroup> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        IOrderedQueryable<ProductGroup> tQuery = mDbContext.ProductGroup
            .OrderBy(x => x.ProductGroupID)
            .ThenBy(x => x.ProductGroupName);

        if(!showHidden)
            tQuery = (IOrderedQueryable<ProductGroup>)tQuery.Where(x => x.Active);

        var total = tQuery.Count();
        var items = tQuery.Skip(pageIndex * pageSize).Take(pageSize).ToList();
        return new PagedList<ProductGroup>(items, pageIndex, pageSize, total);
    }

    public async Task<IPagedList<ProductGroup>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        IOrderedQueryable<ProductGroup> tQuery = mDbContext.ProductGroup
            .OrderBy(x => x.ProductGroupID)
            .ThenBy(x => x.ProductGroupName);

        if(!showHidden)
            tQuery = (IOrderedQueryable<ProductGroup>)tQuery.Where(x => x.Active);

        var total = tQuery.Count();
        var items = await tQuery.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync();
        return new PagedList<ProductGroup>(items, pageIndex, pageSize, total);
    }

    public Task<Result<int>> Insert(ProductGroup entity)
    {
        if(entity.ProductGroupName != null && Exists(entity.ProductGroupName))
            return Task.FromResult(Result<int>.Failure($"Product Group with name '{entity.ProductGroupName}' already exists.", ErrorCodes.DuplicateName));

        mDbContext.ProductGroup.Add(entity);
        mDbContext.SaveChanges();
        return Task.FromResult(Result<int>.Success(entity.ProductGroupID, $"Product Group '{entity.ProductGroupName}' created."));
    }

    public async Task<Result<int>> InsertAsync(ProductGroup entity)
    {
        if(entity.ProductGroupName != null && Exists(entity.ProductGroupName))
            return Result<int>.Failure($"Product Group with name '{entity.ProductGroupName}' already exists.", ErrorCodes.DuplicateName);

        await mDbContext.ProductGroup.AddAsync(entity);
        await mDbContext.SaveChangesAsync();
        return Result<int>.Success(entity.ProductGroupID, $"Product Group '{entity.ProductGroupName}' created.");
    }

    public Task<Result<int>> Update(int id, ProductGroup entity)
    {
        var tExisting = GetById(id);
        if(tExisting == null)
            return Task.FromResult(Result<int>.Failure("Product Group not found.", ErrorCodes.NotFound));

        if(tExisting.ProductGroupID != entity.ProductGroupID)
            return Task.FromResult(Result<int>.Failure("Product Group ID mismatch.", ErrorCodes.IDMismatch));

        tExisting.ProductGroupName = entity.ProductGroupName;
        tExisting.Description = entity.Description;
        tExisting.Active = entity.Active;
        tExisting.LastUpdated = entity.LastUpdated;
        tExisting.UpdatedBy = entity.UpdatedBy;

        return Task.FromResult(Result<int>.Success(mDbContext.SaveChanges()));
    }

    public async Task<Result<int>> UpdateAsync(int id, ProductGroup entity)
    {
        var tExisting = await GetByIdAsync(id);
        if(tExisting == null)
            return Result<int>.Failure("Product Group not found.", ErrorCodes.NotFound);

        if(tExisting.ProductGroupID != entity.ProductGroupID)
            return Result<int>.Failure("Product Group ID mismatch.", ErrorCodes.IDMismatch);

        tExisting.ProductGroupName = entity.ProductGroupName;
        tExisting.Description = entity.Description;
        tExisting.Active = entity.Active;
        tExisting.LastUpdated = entity.LastUpdated;
        tExisting.UpdatedBy = entity.UpdatedBy;

        await mDbContext.SaveChangesAsync();
        return Result<int>.Success(tExisting.ProductGroupID);
    }

    public bool Exists(int id) => mDbContext.ProductGroup.Any(x => x.ProductGroupID == id);

    public bool Exists(string name) => mDbContext.ProductGroup.Any(x => x.ProductGroupName == name);
}
