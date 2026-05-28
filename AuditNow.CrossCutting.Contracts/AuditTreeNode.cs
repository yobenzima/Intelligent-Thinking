using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.CrossCutting.Contracts;

public class AuditTreeNode
{
    public string Id { get; set; } = default!;
    public string? ParentId { get; set; }
    public string Name { get; set; } = default!;
    public string Type { get; set; } = default!;
    public bool HasChildren { get; set; }
}
