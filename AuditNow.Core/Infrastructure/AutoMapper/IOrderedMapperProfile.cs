
namespace AuditNow.Core.Infrastructure.AutoMapper;
/// <summary>
/// Mapper profile registrar interface
/// </summary>
public interface IOrderedMapperProfile
{
    /// <summary>
    /// Gets the order of this mapper profile implementation
    /// </summary>
    int Order { get; }
}
