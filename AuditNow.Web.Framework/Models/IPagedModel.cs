using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework.Models;

/// <summary>
/// Represents a model that has been paged.
/// </summary>
/// <typeparam name="T"></typeparam>
public partial interface IPagedModel<in T> where T : BaseAuditNowModel
{
}
