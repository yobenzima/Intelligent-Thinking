using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Configuration;
/// <summary>
/// Represents installation configuration parameters
/// </summary>
public partial class InstallationConfig : IConfig
{
    /// <summary>
    /// Gets or sets a value indicating whether to install sample data during installation
    /// </summary>
    public bool DisableSampleData { get; protected set; } = false;
    /// <summary>
    /// Gets or sets a list of plugins ignored during installation
    /// </summary>
    public string DisabledPlugins { get; protected set; } = string.Empty;
}
