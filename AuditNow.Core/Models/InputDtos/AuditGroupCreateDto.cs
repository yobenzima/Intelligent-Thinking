using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.InputDtos;

public class AuditGroupCreateDto
{
    public string? AuditGroup { get; init; }
    public string? Comments { get; init; }
    public DateTime LastUpdated { get; init; }
    public string? UpdatedBy { get; init; }
    public bool Active { get; init; }
}
