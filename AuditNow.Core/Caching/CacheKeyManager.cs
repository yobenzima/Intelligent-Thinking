using AuditNow.Core.Infrastructure;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Caching;


/// <summary>
/// Cache key manager
/// </summary>
/// <remarks>
/// This class should be registered on IoC as singleton instance
/// </remarks>
public partial class CacheKeyManager : ICacheKeyManager
{
    protected readonly IConcurrentCollection<byte> mKeys;

    public CacheKeyManager(IConcurrentCollection<byte> keys)
    {
        mKeys = keys;
    }

    /// <summary>
    /// Add the key
    /// </summary>
    /// <param name="key">The key to add</param>
    public void AddKey(string key)
    {
        mKeys.Add(key, default);
    }

    /// <summary>
    /// Remove the key
    /// </summary>
    /// <param name="key">The key to remove</param>
    public void RemoveKey(string key)
    {
        mKeys.Remove(key);
    }

    /// <summary>
    /// Remove all keys
    /// </summary>
    public void Clear()
    {
        mKeys.Clear();
    }

    /// <summary>
    /// Remove keys by prefix
    /// </summary>
    /// <param name="prefix">Prefix to delete keys</param>
    /// <returns>The list of removed keys</returns>
    public IEnumerable<string> RemoveByPrefix(string prefix)
    {
        if(!mKeys.Prune(prefix, out var tSubtree) || tSubtree?.Keys == null)
            return Enumerable.Empty<string>();

        return tSubtree.Keys;
    }

    /// <summary>
    /// The list of keys
    /// </summary>
    public IEnumerable<string> Keys => mKeys.Keys;
}