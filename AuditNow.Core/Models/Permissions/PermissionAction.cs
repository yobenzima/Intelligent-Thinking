using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Domain.Models.Permissions;

public class PermissionAction : BaseEntity
{
    public string Code { get; set; } 
    public string Name { get; set; } 
    public string? Description { get; set; }
}
