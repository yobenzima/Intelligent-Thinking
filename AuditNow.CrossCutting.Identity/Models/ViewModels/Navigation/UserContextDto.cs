using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;

public class UserContextDto
{
    public List<MenuItemDto> Menus { get; set; } = new();

    public List<string> Permissions { get; set; } = new();
}
