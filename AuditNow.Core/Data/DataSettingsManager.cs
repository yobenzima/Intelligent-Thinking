using Axios.Core.Configuration;
using Axios.Core.Infrastructure;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Axios.Core.Exceptions;

namespace Axios.Core.Data;
/// <summary>
/// Represents the data tConfigSettings manager
/// </summary>
public partial class DataSettingsManager
{
    #region Fields
    /// <summary>
    /// Get setting indicating whether database is already installed.
    /// This setting is being used to determine whether we need to install database or upgrade it during application installation.
    /// </summary>
    protected static bool? mIsDatabaseInstalled;
    #endregion

    #region Methods
    /// <summary>
    /// Load data settings
    /// </summary>
    /// <param name="fileProvider">File provider</param>
    /// <param name="reload">Force loading settings from disk</param>
    /// <returns>Data settings</returns>
    public static DataSettings LoadSettings(IAxiosFileProvider? fileProvider = null, bool reload = false)
    {
        if(!reload && Singleton<DataSettings>.Instance != null)
            return Singleton<DataSettings>.Instance;

        Singleton<DataSettings>.Instance = Singleton<AppSettings>.Instance.Get<DataSettings>();

        return Singleton<DataSettings>.Instance;
    }
    /// <summary>
    /// Save data tConfigSettings
    /// </summary>
    /// <param name="dataSettings">Data tConfigSettings</param>
    /// <param name="fileProvider">File provider</param>
    public static void SaveSettings(DataSettings dataSettings, IAxiosFileProvider fileProvider)
    {
        AppSettingsHelper.SaveAppSettings(new List<IConfig> { dataSettings }, fileProvider);
        LoadSettings(fileProvider, reload: true);
    }
    /// <summary>
    /// Gets a value indicating whether database is already installed.
    /// This is usually used to determine whether we need to install database or upgrade it during application installation.
    /// </summary>
    public static bool IsDatabaseInstalled()
    {
        /*
         * Load settings and check whether the connection string is empty or not. 
         * If it is not empty, we assume that the database is installed
         */
        mIsDatabaseInstalled ??= !string.IsNullOrEmpty(LoadSettings()?.ConnectionString);

        return mIsDatabaseInstalled.Value;
    }
    /// <summary>
    /// Gets the command execution timeout.
    /// </summary>
    /// <value>
    /// Number of seconds. Negative timeout value means that a default timeout will be used. 0 timeout value corresponds to infinite timeout.
    /// </value>
    public static int GetSqlCommandTimeout()
    {
        return LoadSettings()?.SQLCommandTimeout ?? -1;
    }
    /// <summary>
    /// Gets a value that indicates whether to add NoLock hint to SELECT statements (applies only to SQL Server, otherwise returns false)
    /// </summary>
    public static bool UseNoLock()
    {
        // Get the settings
        var tConfigSettings = LoadSettings();

        if(tConfigSettings is null)
            return false;

        return tConfigSettings.DataProvider == DataProviderType.SqlServer && tConfigSettings.WithNoLock;
    }
    #endregion
}
