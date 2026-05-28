using AuditNow.Core.Exceptions;

using Newtonsoft.Json.Linq;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AuditNow.Core.Configuration;
/// <summary>
/// Represents the configuration from app settings
/// </summary>
public partial class AppSettings
{
    #region Fields
    protected readonly Dictionary<Type, IConfig> mConfigurations;
    #endregion
    
    #region Ctor
    public AppSettings(IList<IConfig>? configurations = null)
    {
        mConfigurations = configurations
                            ?.OrderBy(config => config.GetOrder())
                            ?.ToDictionary(config => config.GetType(), config => config)
                          ?? new Dictionary<Type, IConfig>();
    }
    #endregion

    #region Methods
    /// <summary>
    /// Get configuration parameters by type
    /// </summary>
    /// <typeparam name="TConfig">Configuration type</typeparam>
    /// <returns></returns>
    /// <exception cref="ArgumentException">Configuration parameters</exception>
    public TConfig Get<TConfig>() where TConfig : class, IConfig
    {
        //if(mConfigurations.TryGetValue(typeof(TConfig), out IConfig? tConfig))
        //    return (TConfig)tConfig;
        if(mConfigurations[typeof(TConfig)] is not IConfig tConfig)
            throw new AuditNowException($"Configuration '{typeof(TConfig).Name}' not found");

        return (TConfig)tConfig;
    }
    /// <summary>
    /// Update configuration settings.
    /// </summary>
    /// <param name="configurations"></param>
    public void Update(IList<IConfig> configurations)
    {
        foreach(var tConfig in configurations)
            mConfigurations[tConfig.GetType()] = tConfig;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets or sets raw configuration parameters
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JToken>? Configuration { get;set; }
    #endregion
}
