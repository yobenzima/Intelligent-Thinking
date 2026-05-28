using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Caching;

public sealed class ImmutableCacheEntry<T>
{
    public ImmutableCacheEntry(ImmutableArray<T> data, TimeSpan ttl)
    {
        Data = data;
        Ttl = ttl;
        LastRefreshed = DateTimeOffset.UtcNow;
    }

    public ImmutableArray<T> Data { get; }
    public DateTimeOffset LastRefreshed { get; }
    public TimeSpan Ttl { get; }

    public bool IsExpired => DateTimeOffset.UtcNow - LastRefreshed > Ttl;
}
