using AuditNow.Core.GuardClauses;
using AuditNow.Core.Infrastructure;

using Microsoft.AspNetCore.Server.Kestrel;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Configuration;
/// <summary>
/// Represents the app settings helper
/// </summary>
public partial class AppSettingsHelper
{
    #region Fields
    protected static Dictionary<string, int>? mConfigurationOrder;
    #endregion

    #region Methods
    public static AppSettings SaveAppSettings(IList<IConfig> configurations, IAxiosFileProvider fileProvider, bool overwrite = true)
    {
        Guard.Against.Null(configurations, nameof(configurations), "Configurations are not provided.");

        mConfigurationOrder ??= configurations.ToDictionary(config => config.Name, config => config.GetOrder());

        // Load app settings from Singleton instance, if it exists, otherwise create a new instance
        var tAppSettings = Singleton<AppSettings>.Instance ?? new AppSettings();
        // Update app settings
        tAppSettings.Update(configurations);
        // Save app settings instance to Singleton
        Singleton<AppSettings>.Instance = tAppSettings;

        var tFilePath = fileProvider.MapPath(AuditNowConfigurationDefaults.AppSettingsFilePath);
        bool tExists = fileProvider.FileExists(tFilePath);
        fileProvider.CreateFile(tFilePath);

        // Get configuration parameters
        var tConfiguration = JsonConvert.DeserializeObject<AppSettings>(fileProvider.ReadAllText(tFilePath, Encoding.UTF8))
            ?.Configuration ?? new();

        foreach(var tConfig in configurations)
            tConfiguration[tConfig.Name] = JToken.FromObject(tConfig);

        // Sort configuration parameters by order e.g. database, logging, and the one with Order 0 will be first 
        tAppSettings.Configuration = tConfiguration
            .SelectMany(tOutConfig => mConfigurationOrder.Where(tInConfig => tInConfig.Key == tOutConfig.Key).DefaultIfEmpty(),
                (tOutConfig, tInConfig) => new {OutConfig = tOutConfig, InCofig = tInConfig })
            .OrderBy(tConfig => tConfig.InCofig.Value)
            .Select(tConfig => tConfig.OutConfig)
            .ToDictionary(tConfig => tConfig.Key, tConfig => tConfig.Value);

        if(!tExists || overwrite)
        {
            var tAppSettingsJson = JsonConvert.SerializeObject(tAppSettings, Formatting.Indented);
            fileProvider.WriteAllText(tFilePath, tAppSettingsJson, Encoding.UTF8);
        }

        return tAppSettings;
    }
    #endregion
}
