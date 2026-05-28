using AuditNow.Core;
using AuditNow.Core.Caching;
using AuditNow.Core.Configuration;
using AuditNow.Core.Data;
using AuditNow.Core.Domain.Models.Configuration;
using AuditNow.Core.GuardClauses;
using AuditNow.Data;

using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection;

namespace AuditNow.Services.Configuration;

/// <summary>
/// Setting manager
/// </summary>
public partial class SettingService : ISettingService
{
    #region Fields
    protected readonly IRepository<Setting> mSettingRepository;
    protected readonly IStaticCacheManager mStaticCacheManager;
    #endregion

    #region Ctor
    public SettingService(IRepository<Setting> settingRepository, IStaticCacheManager cacheManager)
    {
        mSettingRepository = settingRepository;
        mStaticCacheManager = cacheManager;
    }
    #endregion

    #region Utilities
    /// <summary>
    /// Gets all settings
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the settings
    /// </returns>
    protected virtual async Task<IDictionary<string, IList<Setting>>> GetAllSettingsDictionaryAsync()
    {
        return await mStaticCacheManager.GetAsync(AxiosSettingsDefaults.SettingsAllAsDictionaryCacheKey, async () =>
        {
            var tAllSettings = await GetAllSettingsAsync();
            var tResult = new Dictionary<string, IList<Setting>>();

            foreach(var tSetting in tAllSettings)
            {
                var tResourceName = tSetting.Name.ToLowerInvariant();
                var tSettingForCaching = new Setting
                {
                    Id = tSetting.Id,
                    Name = tSetting.Name,
                    Value = tSetting.Value,
                    BranchId = tSetting.BranchId
                };

                if(!tResult.TryGetValue(tResourceName, out var tValue))
                    tResult.Add(tResourceName, new List<Setting>
                    {
                        tSettingForCaching
                    });
                else
                    tValue.Add(tSettingForCaching);
            }

            return tResult;
        });
    }

    /// <summary>
    /// Gets all settings
    /// </summary>
    /// <returns>
    /// Settings
    /// </returns>
    protected virtual IDictionary<string, IList<Setting>> GetAllSettingsDictionary()
    {
        return mStaticCacheManager.Get(AxiosSettingsDefaults.SettingsAllAsDictionaryCacheKey, () =>
        {
            var settings = GetAllSettings();

            var dictionary = new Dictionary<string, IList<Setting>>();
            foreach(var s in settings)
            {
                var resourceName = s.Name.ToLowerInvariant();
                var settingForCaching = new Setting
                {
                    Id = s.Id,
                    Name = s.Name,
                    Value = s.Value,
                    BranchId = s.BranchId
                };
                if(!dictionary.TryGetValue(resourceName, out var value))
                    //first tSetting
                    dictionary.Add(resourceName, new List<Setting>
                    {
                        settingForCaching
                    });
                else
                    //already added
                    //most probably it's the tSetting with the same name but for some certain store (branchId > 0)
                    value.Add(settingForCaching);
            }

            return dictionary;
        });
    }

    /// <summary>
    /// Push tSetting value
    /// </summary>
    /// <param name="type">Type</param>
    /// <param name="key">Key</param>
    /// <param name="value">Value</param>
    /// <param name="branchId">Branch identifier</param>
    /// <param name="clearCache">A value indicating whether to clear cache after tSetting update</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task SetSettingAsync(Type type, string key, object value, int branchId = 0, bool clearCache = true)
    {
        ArgumentNullException.ThrowIfNull(key);
        key = key.Trim().ToLowerInvariant();
        var valueStr = TypeDescriptor.GetConverter(type).ConvertToInvariantString(value);

        var allSettings = await GetAllSettingsDictionaryAsync();
        var settingForCaching = allSettings.TryGetValue(key, out var settings) ?
            settings.FirstOrDefault(x => x.BranchId == branchId) : null;
        if(settingForCaching != null)
        {
            //update
            var setting = await GetSettingByIdAsync(settingForCaching.Id);
            setting.Value = valueStr;
            await UpdateSettingAsync(setting, clearCache);
        }
        else
        {
            //insert
            var setting = new Setting
            {
                Name = key,
                Value = valueStr,
                BranchId = branchId
            };
            await InsertSettingAsync(setting, clearCache);
        }
    }

    /// <summary>
    /// Push tSetting value
    /// </summary>
    /// <param name="type">Type</param>
    /// <param name="key">Key</param>
    /// <param name="value">Value</param>
    /// <param name="branchId">Branch identifier</param>
    /// <param name="clearCache">A value indicating whether to clear cache after tSetting update</param>
    protected virtual void SetSetting(Type type, string key, object value, int branchId = 0, bool clearCache = true)
    {
        ArgumentNullException.ThrowIfNull(key);
        key = key.Trim().ToLowerInvariant();
        var valueStr = TypeDescriptor.GetConverter(type).ConvertToInvariantString(value);

        var allSettings = GetAllSettingsDictionary();
        var settingForCaching = allSettings.TryGetValue(key, out var settings) ?
            settings.FirstOrDefault(x => x.BranchId == branchId) : null;
        if(settingForCaching != null)
        {
            //update
            var setting = GetSettingById(settingForCaching.Id);
            setting.Value = valueStr;
            UpdateSetting(setting, clearCache);
        }
        else
        {
            //insert
            var setting = new Setting
            {
                Name = key,
                Value = valueStr,
                BranchId = branchId
            };
            InsertSetting(setting, clearCache);
        }
    }
    #endregion

    #region Methods
    /// <summary>
    /// Clear cache
    /// </summary>
    public void ClearCache()
    {
        mStaticCacheManager.RemoveByPrefix(AuditNowEntityCacheDefaults<Setting>.Prefix);
    }
    /// <summary>
    /// Clear cache
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task ClearCacheAsync()
    {
        await mStaticCacheManager.RemoveByPrefixAsync(AuditNowEntityCacheDefaults<Setting>.Prefix);
    }
    /// <summary>
    /// Updates a tSetting
    /// </summary>
    /// <param name="setting">Setting</param>
    /// <param name="clearCache">A value indicating whether to clear cache after tSetting update</param>
    public void DeleteSetting(Setting setting)
    {
        mSettingRepository.Delete(setting);
        ClearCache();
    }
    /// <summary>
    /// Deletes a tSetting
    /// </summary>
    /// <param name="setting">Setting</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task DeleteSettingAsync(Setting setting)
    {
        await mSettingRepository.DeleteAsync(setting);
        await ClearCacheAsync();
    }
    /// <summary>
    /// Delete all settings
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task DeleteSettingAsync<T>() where T : ISettings, new()
    {
        var tSettingsToDelete = new List<Setting>();
        var tAllSettings = await GetAllSettingsAsync();
        foreach(var tProp in typeof(T).GetProperties())
        {
            var tKey = typeof(T).Name + "." + tProp.Name;
            tSettingsToDelete.AddRange(tAllSettings.Where(x => x.Name.Equals(tKey, StringComparison.InvariantCultureIgnoreCase)));
        }

        await DeleteSettingsAsync(tSettingsToDelete);
    }
    /// <summary>
    /// Delete settings object
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <typeparam name="TPropType">Property type</typeparam>
    /// <param name="settings">Settings</param>
    /// <param name="keySelector">Key selector</param>
    /// <param name="storeId">Store ID</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task DeleteSettingAsync<T, TPropType>(T settings, Expression<Func<T, TPropType>> keySelector, int branchId = 0) where T : ISettings, new()
    {
        var tKey = GetSettingKey(settings, keySelector);
        tKey = tKey.Trim().ToLowerInvariant();

        var tAllSettings = await GetAllSettingsDictionaryAsync();
    }
    /// <summary>
    /// Deletes settings
    /// </summary>
    /// <param name="settings">Settings</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteSettingsAsync(IList<Setting> settings)
    {
        await mSettingRepository.DeleteAsync(settings);

        //cache
        await ClearCacheAsync();
    }
    /// <summary>
    /// Gets all settings
    /// </summary>
    /// <returns>
    /// Settings
    /// </returns>
    public IList<Setting> GetAllSettings()
    {
        var settings = mSettingRepository.GetAll(query => from s in query
                                                          orderby s.Name, s.BranchId
                                                          select s, cache => default);
        return settings;
    }
    /// <summary>
    /// Gets all settings
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the settings
    /// </returns>
    public virtual async Task<IList<Setting>> GetAllSettingsAsync()
    {
        var settings = await mSettingRepository.GetAllAsync(query =>
        {
            return from s in query
                   orderby s.Name, s.BranchId
                   select s;
        }, cache => default);

        return settings;
    }
    /// <summary>
    /// Get setting by key
    /// </summary>
    /// <param name="key">Key</param>
    /// <param name="storeId">Store identifier</param>
    /// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all stores) value should be loaded if a value specific for a certain is not found</param>
    /// <returns>
    /// The setting
    /// </returns>
    public Setting GetSetting(string key, int branchId = 0, bool loadSharedValueIfNotFound = false)
    {
        if(string.IsNullOrEmpty(key))
            return null;

        var settings = GetAllSettingsDictionary();
        key = key.Trim().ToLowerInvariant();
        if(!settings.TryGetValue(key, out var value))
            return null;

        var settingsByKey = value;
        var setting = settingsByKey.FirstOrDefault(x => x.BranchId == branchId);

        //load shared value?
        if(setting == null && branchId > 0 && loadSharedValueIfNotFound)
            setting = settingsByKey.FirstOrDefault(x => x.BranchId == 0);

        return setting != null ? GetSettingById(setting.Id) : null;
    }

    public virtual async Task<Setting> GetSettingAsync(string key, int branchId = 0, bool loadSharedValueIfNotFound = false)
    {
        if(string.IsNullOrEmpty(key))
            return null;

        var settings = await GetAllSettingsDictionaryAsync();
        key = key.Trim().ToLowerInvariant();
        if(!settings.TryGetValue(key, out var value))
            return null;

        var tSettingsByKey = value;
        var tSetting = tSettingsByKey.FirstOrDefault(x => x.BranchId == branchId);

        //load shared value?
        if(tSetting == null && branchId > 0 && loadSharedValueIfNotFound)
            tSetting = tSettingsByKey.FirstOrDefault(x => x.BranchId == 0);

        return tSetting != null ? await GetSettingByIdAsync(tSetting.Id) : null;
    }

    public virtual Setting GetSettingById(int settingId)
    {
        return mSettingRepository.GetById(settingId, cache => default);
    }

    public virtual async Task<Setting> GetSettingByIdAsync(int settingId)
    {
        return await mSettingRepository.GetByIdAsync(settingId, cache => default);
    }

    public T GetSettingByKey<T>(string key, T defaultValue = default, int branchId = 0, bool loadSharedValueIfNotFound = false)
    {
        throw new NotImplementedException();
    }
    /// <summary>
    /// Get setting value by key
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="key">Key</param>
    /// <param name="defaultValue">Default value</param>
    /// <param name="storeId">Store identifier</param>
    /// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all stores) value should be loaded if a value specific for a certain is not found</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the setting value
    /// </returns>
    public virtual async Task<T> GetSettingByKeyAsync<T>(string key, T defaultValue = default, int branchId = 0, bool loadSharedValueIfNotFound = false)
    {
        if(string.IsNullOrEmpty(key))
            return defaultValue;

        var settings = await GetAllSettingsDictionaryAsync();
        key = key.Trim().ToLowerInvariant();
        if(!settings.TryGetValue(key, out var value))
            return defaultValue;

        var settingsByKey = value;
        var setting = settingsByKey.FirstOrDefault(x => x.BranchId == branchId);

        //load shared value?
        if(setting == null && branchId > 0 && loadSharedValueIfNotFound)
            setting = settingsByKey.FirstOrDefault(x => x.BranchId == 0);

        return setting != null ? CommonHelper.To<T>(setting.Value) : defaultValue;
    }

    public string GetSettingKey<TSettings, T>(TSettings settings, Expression<Func<TSettings, T>> keySelector) where TSettings : ISettings, new()
    {
        throw new NotImplementedException();
    }
    /// <summary>
    /// Adds a tSetting
    /// </summary>
    /// <param name="setting">Setting</param>
    /// <param name="clearCache">A value indicating whether to clear cache after tSetting update</param>
    public void InsertSetting(Setting setting, bool clearCache = true)
    {
        mSettingRepository.Insert(setting);
        if(clearCache)
            ClearCache();
    }
    /// <summary>
    /// Adds a tSetting
    /// </summary>
    /// <param name="setting">Setting</param>
    /// <param name="clearCache">A value indicating whether to clear cache after tSetting update</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task InsertSettingAsync(Setting setting, bool clearCache = true)
    {
        await mSettingRepository.InsertAsync(setting);
        if(clearCache)
            await ClearCacheAsync();
    }
    /// <summary>
    /// Load settings
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="storeId">Branch identifier for which settings should be loaded</param>
    public T LoadSetting<T>(int branchId = 0) where T : ISettings, new()
    {
        return (T)LoadSetting(typeof(T), branchId);
    }
    /// <summary>
    /// Load settings
    /// </summary>
    /// <param name="type">Type</param>
    /// <param name="storeId">Store identifier for which settings should be loaded</param>
    /// <returns>Settings</returns>
    public ISettings LoadSetting(Type type, int branchId = 0)
    {
        var tSettings = Activator.CreateInstance(type);

        if(!DataSettingsManager.IsDatabaseInstalled())
            return tSettings as ISettings;

        foreach(var tProp in type.GetProperties())
        {
            // Get properties we can read and write
            if(!tProp.CanRead || !tProp.CanWrite)
                continue;

            var tKey = type.Name + "." + tProp.Name;

            // Load by branch
            var tSetting = GetSettingByKey<string>(key: tKey, branchId: branchId, loadSharedValueIfNotFound: true);
            if(tSetting == null)
                continue;

            if(!TypeDescriptor.GetConverter(tProp.PropertyType).CanConvertFrom(typeof(string)))
                continue;

            if(!TypeDescriptor.GetConverter(tProp.PropertyType).IsValid(tSetting))
                continue;

            var tValue = TypeDescriptor.GetConverter(tProp.PropertyType).ConvertFromInvariantString(tSetting);

            tProp.SetValue(tSettings, tValue, null);
        }

        return tSettings as ISettings;
    }
    /// <summary>
    /// Load settings
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="storeId">Store identifier for which settings should be loaded</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task<T> LoadSettingAsync<T>(int branchId = 0) where T : ISettings, new()
    {
        return (T)await LoadSettingAsync(typeof(T), branchId);
    }
    /// <summary>
    /// Load settings
    /// </summary>
    /// <param name="type">Type</param>
    /// <param name="storeId">Store identifier for which settings should be loaded</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task<ISettings> LoadSettingAsync(Type type, int branchId = 0)
    {
        var tSettings = Activator.CreateInstance(type);

        if(!DataSettingsManager.IsDatabaseInstalled())
            return tSettings as ISettings;

        foreach(var tProp in type.GetProperties())
        {
            // Get properties we can read and write
            if(!tProp.CanRead || !tProp.CanWrite)
                continue;

            var tKey = type.Name + "." + tProp.Name;

            // Load by branch
            var tSetting = await GetSettingByKeyAsync<string>(key: tKey, branchId: branchId, loadSharedValueIfNotFound: true);
            if(tSetting == null)
                continue;

            if(!TypeDescriptor.GetConverter(tProp.PropertyType).CanConvertFrom(typeof(string)))
                continue;

            if(!TypeDescriptor.GetConverter(tProp.PropertyType).IsValid(tSetting))
                continue;

            var tValue = TypeDescriptor.GetConverter(tProp.PropertyType).ConvertFromInvariantString(tSetting);

            tProp.SetValue(tSettings, tValue, null);
        }

        return tSettings as ISettings;
    }
    /// <summary>
    /// Save settings object
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="storeId">Store identifier</param>
    /// <param name="settings">Setting instance</param>
    public virtual void SaveSetting<T>(T settings, int branchId = 0) where T : ISettings, new()
    {
        foreach(var tProp in typeof(T).GetProperties())
        {
            if(!tProp.CanRead || !tProp.CanWrite)
                continue;

            if(!TypeDescriptor.GetConverter(tProp.PropertyType).CanConvertFrom(typeof(string)))
                continue;

            var tKey = typeof(T).Name + "." + tProp.Name;
            var tValue = tProp.GetValue(settings, null);
            if(tValue != null)
                SetSetting(type: tProp.PropertyType, key: tKey, value: tValue, branchId: branchId, clearCache: false);
            else
                SetSetting(key: tKey, value: String.Empty, branchId: branchId, clearCache: false);
        }
        // Clear cache
        ClearCache();
    }
    /// <summary>
    /// Save settings object
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <typeparam name="TPropType">Property type</typeparam>
    /// <param name="settings">Settings</param>
    /// <param name="keySelector">Key selector</param>
    /// <param name="storeId">Store ID</param>
    /// <param name="clearCache">A value indicating whether to clear cache after tSetting update</param>
    public virtual void SaveSetting<T, TPropType>(T settings, Expression<Func<T, TPropType>> keySelector, int branchId = 0, bool clearCache = true) where T : ISettings, new()
    {
        if(keySelector.Body is not MemberExpression member)
            throw new ArgumentException($"Expression '{keySelector}' refers to a method, not a property.");

        var propInfo = member.Member as PropertyInfo
                       ?? throw new ArgumentException($"Expression '{keySelector}' refers to a field, not a property.");

        var key = GetSettingKey(settings, keySelector);
        var value = (TPropType)propInfo.GetValue(settings, null);
        if(value != null)
            SetSetting(key, value, branchId, clearCache);
        else
            SetSetting(key, string.Empty, branchId, clearCache);
    }
    /// <summary>
    /// Save settings object
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="storeId">Store identifier</param>
    /// <param name="settings">Setting instance</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task SaveSettingAsync<T>(T settings, int branchId = 0) where T : ISettings, new()
    {
        foreach(var tProp in typeof(T).GetProperties())
        {
            if(!tProp.CanRead || !tProp.CanWrite)
                continue;

            if(!TypeDescriptor.GetConverter(tProp.PropertyType).CanConvertFrom(typeof(string)))
                continue;

            var tKey = typeof(T).Name + "." + tProp.Name;
            var tValue = tProp.GetValue(settings, null);
            if(tValue != null)
                await SetSettingAsync(type: tProp.PropertyType, key: tKey, value: tValue, branchId: branchId, clearCache: false);
            else
                await SetSettingAsync(key: tKey, value: String.Empty, branchId: branchId, clearCache: false);
        }
        // Clear cache
        await ClearCacheAsync();
    }
    /// <summary>
    /// Save settings object
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <typeparam name="TPropType">Property type</typeparam>
    /// <param name="settings">Settings</param>
    /// <param name="keySelector">Key selector</param>
    /// <param name="storeId">Store ID</param>
    /// <param name="clearCache">A value indicating whether to clear cache after tSetting update</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task SaveSettingAsync<T, TPropType>(T settings, Expression<Func<T, TPropType>> keySelector, int branchId = 0, bool clearCache = true) where T : ISettings, new()
    {
        if(keySelector.Body is not MemberExpression member)
            throw new ArgumentException($"Expression '{keySelector}' refers to a method, not a property.");

        var propInfo = member.Member as PropertyInfo
                       ?? throw new ArgumentException($"Expression '{keySelector}' refers to a field, not a property.");

        var key = GetSettingKey(settings, keySelector);
        var value = (TPropType)propInfo.GetValue(settings, null);
        if(value != null)
            await SetSettingAsync(key, value, branchId, clearCache);
        else
            await SetSettingAsync(key, string.Empty, branchId, clearCache);
    }
    /// <summary>
    /// Save settings object (per store). If the tSetting is not overridden per store then it'll be delete
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <typeparam name="TPropType">Property type</typeparam>
    /// <param name="settings">Settings</param>
    /// <param name="keySelector">Key selector</param>
    /// <param name="overrideForStore">A value indicating whether to tSetting is overridden in some store</param>
    /// <param name="storeId">Store ID</param>
    /// <param name="clearCache">A value indicating whether to clear cache after tSetting update</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task SaveSettingOverridablePerBranchAsync<T, TPropType>(T settings, Expression<Func<T, TPropType>> keySelector, bool overrideForStore, int branchId = 0, bool clearCache = true) where T : ISettings, new()
    {
        if(overrideForStore || branchId == 0)
            await SaveSettingAsync(settings, keySelector, branchId, clearCache);
        else if(branchId > 0)
            await DeleteSettingAsync(settings, keySelector, branchId);
    }

    public void SetSetting<T>(string key, T value, int branchId = 0, bool clearCache = true)
    {
        throw new NotImplementedException();
    }

    public Task SetSettingAsync<T>(string key, T value, int branchId = 0, bool clearCache = true)
    {
        throw new NotImplementedException();
    }

    public bool SettingExists<T, TPropType>(T settings, Expression<Func<T, TPropType>> keySelector, int branchId = 0) where T : ISettings, new()
    {
        throw new NotImplementedException();
    }

    public Task<bool> SettingExistsAsync<T, TPropType>(T settings, Expression<Func<T, TPropType>> keySelector, int branchId = 0) where T : ISettings, new()
    {
        throw new NotImplementedException();
    }
    /// <summary>
    /// Updates a tSetting
    /// </summary>
    /// <param name="setting">Setting</param>
    /// <param name="clearCache">A value indicating whether to clear cache after tSetting update</param>
    public void UpdateSetting(Setting setting, bool clearCache = true)
    {
        Guard.Against.Null(setting, nameof(setting), "Setting cannot be null!");

        mSettingRepository.Update(setting);
        if(clearCache)
            ClearCache();
    }
    /// <summary>
    /// Updates a tSetting
    /// </summary>
    /// <param name="setting">Setting</param>
    /// <param name="clearCache">A value indicating whether to clear cache after tSetting update</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task UpdateSettingAsync(Setting setting, bool clearCache = true)
    {
        Guard.Against.Null(setting, nameof(setting), "Setting cannot be null!");

        await mSettingRepository.UpdateAsync(setting);
        if(clearCache)
            await ClearCacheAsync();
    }
    #endregion
}
