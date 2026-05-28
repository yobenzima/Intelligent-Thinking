using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;

public class MenuItemDto
{
    public Guid Id { get; set; }

    public string? DisplayName { get; set; }

    public string? Controller { get; set; }

    public string? Action { get; set; }

    public string? Area { get; set; }

    public string? IconClass { get; set; }

    public int SortOrder { get; set; }

    public List<MenuItemDto> Children { get; set; } = new();
}
