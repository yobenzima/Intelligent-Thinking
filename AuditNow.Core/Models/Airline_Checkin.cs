using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Airline_Checkin : BaseEntity
{
    [MaxLength(5)]
    public string? Airport { get; set; }
    [MaxLength(20)]
    public string? Terminal { get; set; }
    [MaxLength(60)]
    public string? Airline { get; set; }
    [MaxLength(5)]
    public string? Code { get; set; }
    public string? Year_Number { get; set; }
    [MaxLength(15)]
    public string? Month_Name { get; set; }
    [MaxLength(50)]
    public string? Class { get; set; }
    public DateTime? Waiting_Time { get; set; }
    public DateTime? Processing_Time { get; set; }
    public DateTime? Total_Time { get; set; }
}
 