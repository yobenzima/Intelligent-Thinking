using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain.Permissions;

public class PermissionRecord : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int PermissionCategoryId { get; set; }
    public long SyncTS { get; set; }
}
