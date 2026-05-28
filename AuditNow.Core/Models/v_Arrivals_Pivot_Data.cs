using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class v_Arrivals_Pivot_Data : BaseEntity
{
    [MaxLength(255)]
    public string? Airline { get; set; }
    [MaxLength(255)]
    public string? Airport { get; set; }
    [MaxLength(255)]
    public string? Terminal { get; set; }
    [MaxLength(255)]
    public string? Code { get; set; }
    public DateTime? April { get; set; }
    public DateTime? August { get; set; }
    public DateTime? December { get; set; }
    public DateTime? February { get; set; }
    public DateTime? January { get; set; }
    public DateTime? July { get; set; }
    public DateTime? June { get; set; }
    public DateTime? March { get; set; }
    public DateTime? May { get; set; }
    public DateTime? November { get; set; }
    public DateTime? October { get; set; }
    public DateTime? September { get; set; }
    public string? Year_Number { get; set; }
}
 