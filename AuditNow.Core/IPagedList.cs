using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;
/// <summary>
/// A collection of objects that has been put into into pages.
/// </summary>
public partial interface IPagedList<T>: IList<T>
{
    /// <summary>
    /// The 0-based index of the page
    /// </summary>
    int PageIndex { get; }
    /// <summary>
    /// The number of items in each page
    /// </summary>
    int PageSize { get; }
    /// <summary>
    /// Total number of items
    /// </summary>
    int TotalCount { get; }
    /// <summary>
    /// The 1-based current page index
    /// </summary>
    int PageNumber { get; }
    /// <summary>
    /// The total number of pages
    /// </summary>
    int TotalPages { get; }
    /// <summary>
    /// Whether there are pages before current page
    /// </summary>
    bool HasPreviousPage { get; }
    /// <summary>
    /// Whether there are pages after current page
    /// </summary>
    bool HasNextPage { get; }
    /// <summary>
    /// The 1-based index of the first item in the page
    /// </summary>
    int FirstItemItem { get; }
    /// <summary>
    /// The 1-based index of the last item in the page
    /// </summary>
    int LastItemItem { get; }
    /// <summary>
    /// Whether the page is the first page
    /// </summary>
    bool IsFirstPage { get; }
    /// <summary>
    /// Whether the page is the last page
    /// </summary>
    bool IsLastPage { get; }
}
