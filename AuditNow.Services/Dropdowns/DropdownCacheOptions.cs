using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Dropdowns;

/// Options for the dropdown cache hosted service.
/// </summary>
public sealed class DropdownCacheOptions
{
    /// <summary>
    /// How often the hosted service refreshes the cache (minutes). Default: 60.
    /// </summary>
    public int RefreshIntervalMinutes { get; set; } = 60;
    /// <summary>
    /// Default duration for each cache entry (minutes). Default: 30.
    /// </summary>
    public int CacheEntryDurationMinutes { get; set; } = 30;
}
