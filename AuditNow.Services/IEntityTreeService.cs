using AuditNow.Core.Models.ViewModels;

using System.Threading.Tasks;

namespace AuditNow.Services;

/// <summary>
/// Operations for hierarchical/tree-like entities.
/// </summary>
public interface IEntityTreeService<T>
{
    Task<T?> GetAuditTreeById(int id);
    Task<T?> GetAuditTreeByIdAsync(int id);
}