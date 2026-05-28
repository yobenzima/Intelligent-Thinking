using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Models;

public class RolePermission
{
    [Key]
    public Guid Id { get; set; }
    public Guid RoleId { get; set; }
    public Guid PermissionsId { get; set; }
    public Permission Permission { get; set; } = null!;
}
