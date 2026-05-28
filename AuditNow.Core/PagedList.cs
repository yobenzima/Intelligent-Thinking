using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;
/// <summary>
/// Paged list
/// </summary>
/// <typeparam name="T">T</typeparam>
[Serializable]
public partial class PagedList<T> : List<T>, IPagedList<T>
{
    public PagedList(IList<T> source, int pageIndex, int pageSize, int? totalCount = null)
    {
        // Minimum allowed page size is 1
        pageSize = Math.Max(pageSize, 1);
        // Total number of items (if not provided, get it from the source)
        TotalCount = totalCount ?? source.Count;
        // Total number of pages
        TotalPages = TotalCount / pageSize;

        /*
         * Add one more page if there are any items left. 
         * Note that the additional page will have less than pageSize items which is fine.
         */
        if(TotalCount % pageSize > 0)
            TotalPages++;

        PageSize = pageSize;
        PageIndex = pageIndex;
        AddRange(totalCount != null ? source : source.Skip(pageIndex * pageSize).Take(pageSize));
    }
    /// <summary>
    /// Page index
    /// </summary>
    public int PageIndex { get; }
    /// <summary>
    /// Page size
    /// </summary>
    public int PageSize { get; }
    /// <summary>
    /// Total count
    /// </summary>
    public int TotalCount { get; }
    /// <summary>
    /// Page number
    /// </summary>
    public int PageNumber { get; }
    /// <summary>
    /// Total pages
    /// </summary>
    public int TotalPages { get; }
    /// <summary>
    /// Has previous page
    /// </summary>
    public bool HasPreviousPage => PageIndex > 0;
    /// <summary>
    /// Has next page
    /// </summary>
    public bool HasNextPage => PageIndex + 1 < TotalPages;
    /// <summary>
    /// First item index
    /// </summary>
    public int FirstItemItem => (PageIndex * PageSize) + 1;
    /// <summary>
    /// Last item index
    /// </summary>
    public int LastItemItem => Math.Min(TotalCount, ((PageIndex * PageSize) + PageSize));
    /// <summary>
    /// Is first page
    /// </summary>
    public bool IsFirstPage => (PageIndex <= 0);
    /// <summary>
    /// Is last page
    /// </summary>
    public bool IsLastPage => (PageIndex >= (TotalPages - 1));
}
