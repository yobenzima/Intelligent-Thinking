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
public partial interface IConfig
{
    /// <summary>
    /// Gets the section name to load the configuration
    /// </summary>
    [JsonIgnore]
    string Name => GetType().Name;
    /// <summary>
    /// Gets the order of the configuration
    /// </summary>
    /// <returns></returns>
    public int GetOrder() => 1;
}
