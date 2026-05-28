using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework.Models;

/// <summary>
/// Represents the base AuditNow.entity model. 
/// This mirrors the database entity model.
/// </summary>
public partial record BaseAuditNowEntityModel : BaseAuditNowModel
{
    #region Properties
    /// <summary>
    /// Gets or sets the model identifier
    /// </summary>
    public virtual int Id { get; set; }
    #endregion
}
