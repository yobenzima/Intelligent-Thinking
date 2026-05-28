using AuditNow.Core;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace AuditNow.Services;

/// <summary>
/// Read-only operations for entities.
/// </summary>
public interface IEntityReadService<T>
{
    T? GetById(int id);
    Task<T?> GetByIdAsync(int id);
    IList<T> GetByIds(int[] ids);
    //Task<IList<T>> GetByIdsAsync(int[] ids);
    IList<T> GetAll();
    Task<IList<T>> GetAllAsync();
    IPagedList<T> GetPaged(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false);
    Task<IPagedList<T>> GetPagedAsync(int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false);
}