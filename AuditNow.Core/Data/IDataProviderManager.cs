using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Data;
/// <summary>
/// Represents a data provider manager
/// </summary>
public partial interface IDataProviderManager
{
    #region Properties
    /// <summary>
    /// Gets data provider
    /// </summary>
    IDataProvider DataProvider { get; }
    #endregion
}
