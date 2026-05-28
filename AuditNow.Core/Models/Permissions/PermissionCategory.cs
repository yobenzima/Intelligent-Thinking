using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Domain.Models.Permissions;

public class PermissionCategory : BaseEntity
{
    public string Code { get; set; } 
    public string Name { get; set; } 
    public string? Description { get; set; }
    public long SyncTS { get; set; }
}
