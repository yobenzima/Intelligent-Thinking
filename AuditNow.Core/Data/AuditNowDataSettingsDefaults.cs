using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Data;

public static partial class AuditNowDataSettingsDefaults
{
    /// <summary>
    /// Gets a path to the file that contains data settings
    /// </summary>
    public static string FilePath => "~/App_Data/dataSettings.json";
}
