using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class MergeField
{
    [Key]
    public int MergeFieldID { get; set; }
    public string? MergeFieldName { get; set; }
    public string? Table { get; set; }
    public string? Field { get; set; }
    public string? Query { get; set; }
    public DateTime? LastUpdated { get; set; }
    public bool Active { get; set; }
}
 