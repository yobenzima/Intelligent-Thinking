using AuditNow.Core.Common;

using System.Threading.Tasks;

namespace AuditNow.Services;

/// <summary>
/// Write operations for entities.
/// </summary>
public interface IEntityWriteService<T>
{
    Task<Result<int>> Delete(T entity);
    Task<Result<int>> DeleteAsync(T entity);
    Task<Result<int>> Insert(T entity);
    Task<Result<int>> InsertAsync(T entity);
    Task<Result<int>> Update(int id, T entity);
    Task<Result<int>> UpdateAsync(int id, T entity);
}