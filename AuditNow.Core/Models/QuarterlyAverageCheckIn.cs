using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class QuarterlyAverageCheckIn : BaseEntity
{
    [Required]
    public int USNAverage { get; set; }
    [MaxLength(4)]
    public string? Airport { get; set; }
    [MaxLength(50)]
    public string? Airline { get; set; }
    [MaxLength(2)]
    public string? Qrter { get; set; }
    public int? Yr { get; set; }
    public DateTime? DomAverage { get; set; }
    public DateTime? IntAverage { get; set; }
    public DateTime? OverallAverage { get; set; }
    public DateTime? DomAirlineAverage { get; set; }
    public DateTime? IntAirlineAverage { get; set; }
    public DateTime? DomAirportAverage { get; set; }
    public DateTime? IntAirportAverage { get; set; }
    [MaxLength(10)]
    public string? Label { get; set; }
    [MaxLength(12)]
    public string? CheckinType { get; set; }
}
 