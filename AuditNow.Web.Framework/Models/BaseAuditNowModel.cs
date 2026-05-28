using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework.Models;

/// <summary>
/// Defines the base AuditNow.model.
/// This is meant to be used for reading and writing data.
/// </summary>
public partial record BaseAuditNowModel
{
    #region Methods
    /// <summary>
    /// Can be overridden for custom initialization.
    /// </summary>
    protected virtual void PostInitialize()
    {
    }
    #endregion

    #region Ctor
    public BaseAuditNowModel()
    {
        CustomProperties = new Dictionary<string, string>();
        PostInitialize();
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets or sets the custom properties to store additional data for models.
    /// </summary>
    public Dictionary<string, string>? CustomProperties { get; set; }
    #endregion
}
