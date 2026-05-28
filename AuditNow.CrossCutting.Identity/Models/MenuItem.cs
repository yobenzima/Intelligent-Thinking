using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AuditNow.CrossCutting.Identity.Models;

public class MenuItem
{
    [Key]
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string? DisplayName { get; set; }
    public string? Controller { get; set; }
    public string? Action { get; set; }
    public string? Area { get; set; }
    public string? IconClass { get; set; }
    public int SortOrder { get; set; } = -1;
    public bool IsEnabled { get; set; }
    public virtual ICollection<MenuItem> Children { get; set; } = new List<MenuItem>();
}
