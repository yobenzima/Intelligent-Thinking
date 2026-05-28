using AuditNow.Core.Models;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Caching;

public class LookupCache : ILookupCache
{
    private readonly ConcurrentDictionary<string, object> mCache =
        new ConcurrentDictionary<string, object>();

    public IReadOnlyList<AuditGroup> AuditGroups =>
        Get<IReadOnlyList<AuditGroup>>("AuditGroups");

    public IReadOnlyList<ReportProfile> ReportProfiles =>
        Get<IReadOnlyList<ReportProfile>>("ReportProfiles");

    public IReadOnlyList<User> Users =>
        Get<IReadOnlyList<User>>("Users");

    public IReadOnlyList<CoverLetter> CoverLetters =>
        Get<IReadOnlyList<CoverLetter>>("CoverLetters");

    public void Set<T>(string key, T value)
    {
        mCache[key] = value;
    }

    public T Get<T>(string key)
    {
        return mCache.TryGetValue(key, out var value)
            ? (T)value
            : default;
    }
}

