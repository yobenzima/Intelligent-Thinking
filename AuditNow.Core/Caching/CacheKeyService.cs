using AuditNow.Core.Configuration;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Caching;
/// <summary>
/// Represents the default cache key service implementation
/// </summary>
public abstract partial class CacheKeyService : ICacheKeyService
{
    #region Fields
    protected readonly AppSettings mAppSettings;
    #endregion

    #region Ctor
    protected CacheKeyService(AppSettings settings)
    {
        mAppSettings = settings;
    }
    #endregion

    #region Utilities
    /// <summary>
    /// Prepare the cache key prefix
    /// </summary>
    /// <param name="prefix">Cache key prefix</param>
    /// <param name="prefixParameters">Parameters to create cache key prefix</param>
    protected virtual string PrepareKeyPrefix(string prefix, params object[] prefixParameters)
    {
        return prefixParameters?.Any() == false
            ? String.Format(prefix, prefixParameters.Select(CreateCacheKeyParameters).ToArray())
            : prefix;
    }
    /// <summary>
    /// Create the hash value of the passed tIdentifiers
    /// </summary>
    /// <param name="ids">Collection of tIdentifiers</param>
    /// <returns>String hash value</returns>
    protected virtual string CreateIdsHash(IEnumerable<int> ids)
    {
        var tIdentifiers = ids.ToList();

        if(!tIdentifiers.Any())
            return string.Empty;

        var tIdentifiersString = string.Join(", ", tIdentifiers.OrderBy(id => id));
        return HashHelper.CreateHash(Encoding.UTF8.GetBytes(tIdentifiersString), HashAlgorithm);
    }
    /// <summary>
    /// Converts an object to cache parameter
    /// </summary>
    /// <param name="parameter">Object to convert</param>
    /// <returns>Cache parameter</returns>
    public virtual object CreateCacheKeyParameters(object parameter)
    {
        return parameter switch
        {
            null => "null", // Null value
            IEnumerable<BaseEntity> tEntities => CreateIdsHash(tEntities.Select(entity => entity.Id)), // Collection of entities
            BaseEntity tEntity => tEntity, // Single entity
            decimal tParam => tParam.ToString(CultureInfo.InvariantCulture), // Decimal value
            _ => parameter
        };
    }
    #endregion

    #region Methods
    /// <summary>
    /// Create a copy of cache key and fills it by passed parameters
    /// </summary>
    /// <param name="cacheKey">Initial cache key</param>
    /// <param name="cacheKeyParameters">Parameters to create cache key</param>
    /// <returns>Cache key</returns>
    public CacheKey PrepareKey(CacheKey cacheKey, params object[] cacheKeyParameters)
    {
        return cacheKey.Create(CreateCacheKeyParameters, cacheKeyParameters);
    }
    /// <summary>
    /// Create a copy of cache key using the default cache time and fills it by passed parameters
    /// </summary>
    /// <param name="cacheKey">Initial cache key</param>
    /// <param name="cacheKeyParameters">Parameters to create cache key</param>
    /// <returns>Cache key</returns>
    public CacheKey PrepareKeyForDefaultCache(CacheKey cacheKey, params object[] cacheKeyParameters)
    {
        var tKey = cacheKey.Create(CreateCacheKeyParameters, cacheKeyParameters);

        tKey.CacheTime = mAppSettings.Get<CacheConfig>().DefaultCacheTime;

        return tKey;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets an algorithm used to create the hash value of tIdentifiers need to cache
    /// </summary>
    protected string HashAlgorithm => "SHA1";
    #endregion
}
