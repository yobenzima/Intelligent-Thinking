using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Airline_Arrivals : BaseEntity
{
    [MaxLength(255)]
    public string? Airport { get; set; }
    [MaxLength(255)]
    public string? Terminal { get; set; }
    [MaxLength(255)]
    public string? Airline { get; set; }
    [MaxLength(255)]
    public string? Code { get; set; }
    public string? Year_Number { get; set; }
    [MaxLength(255)]
    public string? Month_Name { get; set; }
    public DateTime? Arrival_Time { get; set; }
}
 