using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;

public class PermissionDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public string Category { get; set; } = String.Empty;
    public string MenuItemId { get; set; } = String.Empty;
    public string ActionName { get; set; } = String.Empty;
    public string ResourceName { get; set; } = String.Empty;
}
