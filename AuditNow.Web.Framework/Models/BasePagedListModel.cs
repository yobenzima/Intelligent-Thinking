using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework.Models;

/// <summary>
/// Represents a base paged list model that has been paged.
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract partial record BasePagedListModel<T> : BaseAuditNowModel, IPagedModel<T> where T : BaseAuditNowModel
{
    /// <summary>
    /// Gets or sets data records
    /// </summary>
    public IEnumerable<T>? Data { get; set; }

    /// <summary>
    /// Gets or sets draw
    /// </summary>
    [JsonProperty(PropertyName = "draw")]
    public string? Draw { get; set; }

    /// <summary>
    /// Gets or sets a number of filtered data records
    /// </summary>
    [JsonProperty(PropertyName = "recordsFiltered")]
    public int RecordsFiltered { get; set; }

    /// <summary>
    /// Gets or sets a number of total data records
    /// </summary>
    [JsonProperty(PropertyName = "recordsTotal")]
    public int RecordsTotal { get; set; }
}
