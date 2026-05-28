using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Domain.Models.Permissions;

public class PermissionRecord : BaseEntity
{
    public string Name { get; set; } 
    public string? Description { get; set; }
    public int PermissionCategoryId { get; set; }
    public long SyncTS { get; set; }
}
