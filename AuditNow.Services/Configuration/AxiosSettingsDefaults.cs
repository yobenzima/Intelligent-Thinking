using AuditNow.Core.Caching;
using AuditNow.Core.Domain.Models.Configuration;

namespace AuditNow.Services.Configuration;

/// <summary>
/// Represents default values related to settings
/// </summary>
public static partial class AxiosSettingsDefaults
{
    #region Caching defaults
    /// <summary>
    /// Gets a key for caching
    /// </summary>
    public static CacheKey SettingsAllAsDictionaryCacheKey => new("AuditNow.setting.all.dictionary.", AuditNowEntityCacheDefaults<Setting>.Prefix);
    #endregion
}