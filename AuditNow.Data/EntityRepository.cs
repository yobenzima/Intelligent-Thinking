using AuditNow.Core;
using AuditNow.Core.Caching;
using AuditNow.Core.Configuration;
using AuditNow.Core.Data;
using AuditNow.Core.Domain.Common;
using AuditNow.Core.Events;
using AuditNow.Core.Extensions;
using AuditNow.Core.GuardClauses;
using AuditNow.CrossCutting.Identity.Data;

using FluentMigrator.Builders.IfDatabase;

using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace AuditNow.Data;

/// <summary>
/// Represents the tEntity repository implementation
/// </summary>
/// <typeparam name="TEntity">Entity type</typeparam>
public partial class EntityRepository<TEntity> : IRepository<TEntity> where TEntity : class
{

    #region Fields

    private readonly AuditNowDbContext mContext;
    private DbSet<TEntity>? mEntities;
    //private readonly IStaticCacheManager mCacheManager;
    //private readonly ICacheKeyService mCacheKeyService;
    #endregion

    #region Ctor

    public EntityRepository(AuditNowDbContext context,
                            AuditNowIdentityDbContext auditNowIdentityDbContext /*,
                            IStaticCacheManager staticCacheManager,
                            ICacheKeyService cacheKeyService */)
    {
        mContext = context;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Rollback of tEntity changes and return full error message
    /// </summary>
    /// <param name="exception">Exception</param>
    /// <returns>Error message</returns>
    protected string GetFullErrorTextAndRollbackEntityChanges(DbUpdateException exception)
    {
        //rollback tEntity changes
        if(mContext is DbContext dbContext)
        {
            var entries = dbContext.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified).ToList();

            entries.ForEach(entry =>
            {
                try
                {
                    entry.State = EntityState.Unchanged;
                }
                catch(InvalidOperationException)
                {
                    // ignored
                }
            });
        }

        try
        {
            mContext.SaveChanges();
            return exception.ToString();
        }
        catch(Exception ex)
        {
            //if after the rollback of changes the context is still not saving,
            //return the full text of the exception that occurred when saving
            return ex.ToString();
        }
    }

    #endregion

    #region Methods

    /// <summary>
    /// Get tEntity by identifier
    /// </summary>
    /// <param name="id">Identifier</param>
    /// <returns>Entity</returns>
    public virtual TEntity GetById(int id)
    {
        return Entities.Find(id)!;
    }
    /// <summary>
    /// Insert tEntity
    /// </summary>
    /// <param name="entity">Entity</param>
    public virtual void Insert(TEntity entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        try
        {
            Entities.Add(entity);
            mContext.SaveChanges();
        }
        catch(DbUpdateException exception)
        {
            //ensure that the detailed error text is saved in the Log
            throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
        }
    }

    /// <summary>
    /// Insert entities
    /// </summary>
    /// <param name="entities">Entities</param>
    public virtual void Insert(IEnumerable<TEntity> entities)
    {
        Guard.Against.Null(entities, nameof(entities));

        try
        {
            Entities.AddRange(entities);
            mContext.SaveChanges();
        }
        catch(DbUpdateException exception)
        {
            //ensure that the detailed error text is saved in the Log
            throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
        }
    }

    /// <summary>
    /// Update tEntity
    /// </summary>
    /// <param name="entity">Entity</param>
    public virtual void Update(TEntity entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        try
        {
            Entities.Update(entity);
            mContext.SaveChanges();
        }
        catch(DbUpdateException exception)
        {
            //ensure that the detailed error text is saved in the Log
            throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
        }
    }

    /// <summary>
    /// Update entities
    /// </summary>
    /// <param name="entities">Entities</param>
    public virtual void Update(IEnumerable<TEntity> entities)
    {
        Guard.Against.Null(entities, nameof(entities));

        try
        {
            Entities.UpdateRange(entities);
            mContext.SaveChanges();
        }
        catch(DbUpdateException exception)
        {
            //ensure that the detailed error text is saved in the Log
            throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
        }
    }

    /// <summary>
    /// Delete tEntity
    /// </summary>
    /// <param name="entity">Entity</param>
    public virtual void Delete(TEntity entity)
    {
        Guard.Against.Null(entity, nameof(entity));

        try
        {
            Entities.Remove(entity);
            mContext.SaveChanges();
        }
        catch(DbUpdateException exception)
        {
            //ensure that the detailed error text is saved in the Log
            throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
        }
    }

    /// <summary>
    /// Delete entities
    /// </summary>
    /// <param name="entities">Entities</param>
    public virtual void Delete(IEnumerable<TEntity> entities)
    {
        Guard.Against.Null(entities, nameof(entities));

        try
        {
            Entities.RemoveRange(entities);
            mContext.SaveChanges();
        }
        catch(DbUpdateException exception)
        {
            //ensure that the detailed error text is saved in the Log
            throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
        }
    }

    public async Task<TEntity?> GetByIdAsync(int? id, Func<ICacheKeyService, CacheKey>? getCacheKey = null, bool includeDeleted = true, bool useShortTermCache = false)
    {
        if(id is null || !id.HasValue)
            return null!;

        if(getCacheKey is null)
            return await Entities.FindAsync(id.Value)!;

        //// Build the CacheKey (we use PrepareKeyForDefaultCache so CacheTime is set automatically)
        //// We pass the id and any other parameters (includeDeleted) so a different cache entry is
        //// used when includeDeleted differs.
        //var tInitialCacheKey = getCacheKey(mCacheKeyService);
        //var tCacheKey = mCacheKeyService.PrepareKeyForDefaultCache(tInitialCacheKey, id.Value, includeDeleted);

        //// Use the cache manager Get(...) pattern which returns the cached value if present,
        //// otherwise invokes the delegate to fetch from DB and stores the result.
        //// We return whatever Entities.Find returns (may be null) — ensure your cache manager
        //// supports caching nulls or adapt to a sentinel value if needed.
        //return await mCacheManager.GetAsync(tCacheKey, async () =>
        //{
        // This delegate runs only on cache miss
        return await Entities.FindAsync(id.Value);

        //return tEntity!;
        //});
    }

    public TEntity GetById(int? id, Func<ICacheKeyService, CacheKey>? getCacheKey = null, bool includeDeleted = true)
    {
        if(id is null || !id.HasValue)
            return null!;

        if(getCacheKey is null)
            return Entities.Find(id.Value)!;

        // Build the CacheKey (we use PrepareKeyForDefaultCache so CacheTime is set automatically)
        // We pass the id and any other parameters (includeDeleted) so a different cache entry is
        // used when includeDeleted differs.
        //var tInitialCacheKey = getCacheKey(mCacheKeyService);
        //var tCacheKey = mCacheKeyService.PrepareKeyForDefaultCache(tInitialCacheKey, id.Value, includeDeleted);

        //// Use the cache manager Get(...) pattern which returns the cached value if present,
        //// otherwise invokes the delegate to fetch from DB and stores the result.
        //// We return whatever Entities.Find returns (may be null) — ensure your cache manager
        //// supports caching nulls or adapt to a sentinel value if needed.
        //return mCacheManager.Get(tCacheKey, () =>
        //{
        // This delegate runs only on cache miss
        var tEntity = Entities.Find(id.Value);

        return tEntity!;
        //});
    }

    public Task<IList<TEntity>> GetByIdsAsync(IList<int> ids, Func<ICacheKeyService, CacheKey>? getCacheKey = null, bool includeDeleted = true)
    {
        throw new NotImplementedException();
    }

    public Task<IList<TEntity>> GetAllAsync(Func<IQueryable<TEntity>, IQueryable<TEntity>>? func = null, Func<ICacheKeyService, CacheKey>? getCacheKey = null, bool includeDeleted = true)
    {
        throw new NotImplementedException();
    }

    public Task<IList<TEntity>> GetAllAsync(Func<IQueryable<TEntity>, Task<IQueryable<TEntity>>>? func = null, Func<ICacheKeyService, CacheKey>? getCacheKey = null, bool includeDeleted = true)
    {
        throw new NotImplementedException();
    }

    public IList<TEntity> GetAll(Func<IQueryable<TEntity>, IQueryable<TEntity>>? func = null, Func<ICacheKeyService, CacheKey>? getCacheKey = null, bool includeDeleted = true)
    {
        // TODO: Implementation
        return new List<TEntity>();
    }

    public Task<IList<TEntity>> GetAllAsync(Func<IQueryable<TEntity>, Task<IQueryable<TEntity>>> func, Func<ICacheKeyService, Task<CacheKey>> getCacheKey, bool includeDeleted = true)
    {
        throw new NotImplementedException();
    }

    public Task<IPagedList<TEntity>> GetAllPagedAsync(Func<IQueryable<TEntity>, IQueryable<TEntity>>? func = null, int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false, bool includeDeleted = true)
    {
        throw new NotImplementedException();
    }

    public Task<IPagedList<TEntity>> GetAllPagedAsync(Func<IQueryable<TEntity>, Task<IQueryable<TEntity>>>? func = null, int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false, bool includeDeleted = true)
    {
        throw new NotImplementedException();
    }

    public async Task InsertAsync(TEntity entity, bool publishEvent = true)
    {
        Guard.Against.Null(entity, nameof(entity));

        try
        {
            Entities.Add(entity);
            await mContext.SaveChangesAsync();
        }
        catch(DbUpdateException exception)
        {
            //ensure that the detailed error text is saved in the Log
            throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
        }
    }

    public void Insert(IList<TEntity> entities, bool publishEvent = true)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(TEntity entity, bool publishEvent = true)
    {
        throw new NotImplementedException();
    }

    public void Update(TEntity entity, bool publishEvent = true)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(IList<TEntity> entities, bool publishEvent = true)
    {
        throw new NotImplementedException();
    }

    public void Update(IList<TEntity> entities, bool publishEvent = true)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(TEntity entity, bool publishEvent = true)
    {
        throw new NotImplementedException();
    }

    public void Delete(TEntity entity, bool publishEvent = true)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(IList<TEntity> entities, bool publishEvent = true)
    {
        throw new NotImplementedException();
    }

    public void Delete(IList<TEntity> entities, bool publishEvent = true)
    {
        throw new NotImplementedException();
    }

    public Task<int> DeleteAsync(Expression<Func<TEntity, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public int Delete(Expression<Func<TEntity, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public Task<TEntity> LoadOriginalCopyAsync(TEntity entity)
    {
        throw new NotImplementedException();
    }

    public Task TruncateAsync(bool resetIdentity = false)
    {
        throw new NotImplementedException();
    }

    public Task<TEntity?> GetByIdAsync(object? id, Func<ICacheKeyService, CacheKey>? getCacheKey = null, bool includeDeleted = true, bool useShortTermCache = false)
    {
        var tEntity = Entities.Find(id);
        return Task.FromResult(tEntity!);
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a table
    /// </summary>
    public virtual IQueryable<TEntity> Table => Entities;

    /// <summary>
    /// Gets a table with "no tracking" enabled (EF feature) Use it only when you load record(s) only for read-only operations
    /// </summary>
    public virtual IQueryable<TEntity> TableNoTracking => Entities.AsNoTracking();

    /// <summary>
    /// Gets an tEntity set
    /// </summary>
    protected virtual DbSet<TEntity> Entities
    {
        get
        {
            if(mEntities == null)
                mEntities = mContext.Set<TEntity>();

            return mEntities;
        }
    }

    #endregion
}

