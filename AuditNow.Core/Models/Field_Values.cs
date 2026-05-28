using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Field_Values
{
    [Required]
    public int value_id { get; set; }
    public int? field_id { get; set; }
    [MaxLength(100)]
    public string? value { get; set; }
    public string? value_updated { get; set; }
    [MaxLength(50)]
    public string? updated_by { get; set; }
}
 