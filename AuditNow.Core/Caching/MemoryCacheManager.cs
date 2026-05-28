using AuditNow.Core.Configuration;

using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Caching;
/// <summary>
/// Represents a memory cache manager 
/// </summary>
/// <remarks>
/// This class should be registered on IoC as singleton instance
/// </remarks>
public partial class MemoryCacheManager : CacheKeyService, IStaticCacheManager
{
    #region Fields
    // Flag: Has Dispose already been called?
    protected bool mDisposed;
    /// <summary>
    /// Cache object
    /// </summary>
    protected readonly IMemoryCache mMemoryCache;
    /// <summary>
    /// Holds the keys known by this nopCommerce instance
    /// </summary>
    protected readonly ICacheKeyManager mCacheyKeyManager;
    /// <summary>
    /// Cancel token for clear operation
    /// </summary>
    protected static CancellationTokenSource mClearToken = new();
    #endregion

    #region Ctor
    /// <summary>
    /// Creates a new instance of the MemoryCacheManager
    /// </summary>
    /// <param name="appSettings"></param>
    /// <param name="memoryCache"></param>
    /// <param name="cacheKeyManager"></param>
    public MemoryCacheManager(AppSettings appSettings, IMemoryCache memoryCache, ICacheKeyManager cacheKeyManager) : base(appSettings)
    {
        mMemoryCache = memoryCache;
        mCacheyKeyManager = cacheKeyManager;
    }
    #endregion

    #region Utilities
    /// <summary>
    /// Prepare cache tEntry options for the passed tKey
    /// </summary>
    /// <param name="key">Cache tKey</param>
    /// <returns>Cache tEntry options</returns>
    protected virtual MemoryCacheEntryOptions PrepareCacheEntryOptions(CacheKey cacheKey)
    {
        // Push cache expiration time for the passed cache tKey
        var tCacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(cacheKey.CacheTime)
        };

        // Add the cache tKey to the known keys
        tCacheOptions.AddExpirationToken(new CancellationChangeToken(mClearToken.Token));
        tCacheOptions.RegisterPostEvictionCallback(OnEviction);
        mCacheyKeyManager.AddKey(cacheKey.Key);

        return tCacheOptions;
    }
    /// <summary>
    /// The callback method which gets called when a cache tEntry expires.
    /// </summary>
    /// <param name="key">The tKey of the tEntry being evicted.</param>
    /// <param name="value">The value of the tEntry being evicted.</param>
    /// <param name="reason">The <see cref="EvictionReason"/>.</param>
    /// <param name="state">The information that was passed when registering the callback.</param>
    protected virtual void OnEviction(object key, object value, EvictionReason reason, object state)
    {
        switch(reason)
        {
            // Clean up
            case EvictionReason.Removed:
            case EvictionReason.Replaced:
            case EvictionReason.TokenExpired:
                break;
            // If the tEntry was evicted by the cache itself, we remove the tKey
            default:
                mCacheyKeyManager.RemoveKey(key as string);
                break;
        }
    }
    #endregion

    #region Methods
    /// <summary>
    /// Clear all cache data
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public Task ClearAsync()
    {
        mClearToken.Cancel();
        mClearToken.Dispose();
        mClearToken = new CancellationTokenSource();
        mCacheyKeyManager.Clear();

        return Task.CompletedTask;
    }
    /// <summary>
    /// Get a cached item. If it's not in the cache yet, then load and cache it
    /// </summary>
    /// <typeparam name="T">Type of cached item</typeparam>
    /// <param name="key">Cache tKey</param>
    /// <param name="acquire">Function to load item if it's not in the cache yet</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the cached value associated with the specified tKey
    /// </returns>
    public async Task<T> GetAsync<T>(CacheKey key, Func<Task<T>> acquire)
    {
        if((key?.CacheTime ?? 0) <= 0)
            return await acquire();

        var tTask = mMemoryCache.GetOrCreate(
            key.Key, 
           tEntry =>
        {
            tEntry.SetOptions(PrepareCacheEntryOptions(key));
            return new Lazy<Task<T>>(acquire, true);
        });

        try
        {
            return await tTask!.Value;
        }
        catch
        {
            //If a cached function throws an exception, remove it from the cache
            await RemoveAsync(key);

            throw;
        }
    }
    /// <summary>
    /// Get a cached item. If it's not in the cache yet, then load and cache it
    /// </summary>
    /// <typeparam name="T">Type of cached item</typeparam>
    /// <param name="key">Cache tKey</param>
    /// <param name="acquire">Function to load item if it's not in the cache yet</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the cached value associated with the specified tKey
    /// </returns>
    public async Task<T> GetAsync<T>(CacheKey key, Func<T> acquire)
    {
        return await GetAsync(key, () => Task.FromResult(acquire()));
    }
    /// <summary>
    /// Get a cached item. If it's not in the cache yet, return a default value
    /// </summary>
    /// <typeparam name="T">Type of cached item</typeparam>
    /// <param name="key">Cache tKey</param>
    /// <param name="defaultValue">A default value to return if the tKey is not present in the cache</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the cached value associated with the specified tKey, or the default value if none was found
    /// </returns>
    public async Task<T> GetAsync<T>(CacheKey key, T defaultValue = default)
    {
        var tValue = mMemoryCache.Get<Lazy<Task<T>>>(key.Key)?.Value;
        
        try
        {
            return tValue != null ? await tValue : defaultValue;
        }
        catch(Exception)
        {
            //If a cached function throws an exception, remove it from the cache
            await RemoveAsync(key);

            throw;
        }
    }
    /// <summary>
    /// Get a cached item as an <see cref="object"/> instance, or null on a cache miss.
    /// </summary>
    /// <param name="key">Cache tKey</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the cached value associated with the specified tKey, or null if none was found
    /// </returns>
    public async Task<object> GetAsync(CacheKey key)
    {
        var tEntry = mMemoryCache.Get(key.Key);
        if(tEntry == null)
            return null;
        try
        {
            if(tEntry.GetType().GetProperty("Value")?.GetValue(tEntry) is not Task task)
                return null;

            await task;

            return task.GetType().GetProperty("Result")!.GetValue(task);
        }
        catch
        {
            //If a cached function throws an exception, remove it from the cache
            await RemoveAsync(key);

            throw;
        }
    }
    /// <summary>
    /// Remove the value with the specified tKey from the cache
    /// </summary>
    /// <param name="cacheKey">Cache tKey</param>
    /// <param name="cacheKeyParameters">Parameters to create cache tKey</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public Task RemoveAsync(CacheKey cacheKey, params object[] cacheKeyParameters)
    {
        // Prepare cache tKey
        var tKey = PrepareKey(cacheKey, cacheKeyParameters).Key;
        // Remove the cache tKey
        mMemoryCache.Remove(tKey);
        // Remove the cache tKey from the known keys
        mCacheyKeyManager.RemoveKey(tKey);

        return Task.CompletedTask;
    }
    /// <summary>
    /// Remove items by cache tKey prefix
    /// </summary>
    /// <param name="prefix">Cache tKey prefix</param>
    /// <param name="prefixParameters">Parameters to create cache tKey prefix</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public Task RemoveByPrefixAsync(string prefix, params object[] prefixParameters)
    {
        foreach(var tKey in mCacheyKeyManager.RemoveByPrefix(PrepareKeyPrefix(prefix, prefixParameters)))
            mMemoryCache.Remove(tKey);

        return Task.CompletedTask;
    }
    /// <summary>
    /// Add the specified tKey and object to the cache
    /// </summary>
    /// <param name="key">Key of cached item</param>
    /// <param name="data">Value for caching</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public Task SetAsync<T>(CacheKey key, T data)
    {
        if(data != null && (key?.CacheTime ?? 0) > 0)
            mMemoryCache.Set(
                key.Key,
                new Lazy<Task<T>>(() => Task.FromResult(data), true),
                PrepareCacheEntryOptions(key));

        return Task.CompletedTask;
    }
    #endregion

    #region Dispose
    /// <summary>
    /// Protected implementation of Dispose pattern
    /// </summary>
    /// <param name="disposing"></param>
    protected virtual void Dispose(bool disposing)
    {
        if(!mDisposed)
            return;

        if(disposing)
            mClearToken.Cancel();
        // Don't dispose the cache, it's managed by the DI

        mDisposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    #endregion
}
