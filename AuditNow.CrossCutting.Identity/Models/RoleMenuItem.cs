using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Models;

public class RoleMenuItem
{
    [Key]
    public Guid Id { get; set; }
    public Guid RoleId { get; set; }
    public Guid MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
}
