using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class ImportInfoLog : BaseEntity
{
    [Required]
    public int ImportInfoLogID { get; set; }
    [Required]
    public int FlightID { get; set; }
    [MaxLength(200)]
    public string? HostAirportLocationICAO { get; set; }
    public DateTime? onChocks { get; set; }
    public DateTime? offChocks { get; set; }
    public DateTime? STD { get; set; }
    public DateTime? ATD { get; set; }
    public DateTime? ETD { get; set; }
    public DateTime? ATA { get; set; }
    public DateTime? ETA { get; set; }
    public DateTime? STA { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
 