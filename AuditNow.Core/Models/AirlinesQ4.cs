using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AirlinesQ4 : BaseEntity
{

    [Required]
    public int AirlinesID { get; set; }
    [MaxLength(255)]
    public string? Airport { get; set; }
    [MaxLength(255)]
    public string? Terminal { get; set; }
    [MaxLength(255)]
    public string? Airline { get; set; }
    [MaxLength(255)]
    public string? Code { get; set; }
    public string? Year { get; set; }
    [MaxLength(255)]
    public string? Month { get; set; }
    [MaxLength(255)]
    public string? Type { get; set; }
    [MaxLength(255)]
    public string? Class { get; set; }
    public DateTime? ArrivalTime { get; set; }
    [MaxLength(255)]
    public string? FirstBag { get; set; }
    [MaxLength(255)]
    public string? LastBag { get; set; }
    [MaxLength(255)]
    public string? PAXQueingTime { get; set; }
    [MaxLength(255)]
    public string? TimeForLastPAXToEnterAircraft { get; set; }
    [MaxLength(255)]
    public string? WaitingTime { get; set; }
    [MaxLength(255)]
    public string? ProcessingTime { get; set; }
}
 