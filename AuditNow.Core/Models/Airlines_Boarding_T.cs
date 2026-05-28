using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Airlines_Boarding_T : BaseEntity
{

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
    public DateTime? PAXQueingTime { get; set; }
    public DateTime? TimeForLastPAXToEnterAircraft { get; set; }
}
 