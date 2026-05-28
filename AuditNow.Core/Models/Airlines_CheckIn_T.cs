using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Airlines_CheckIn_T : BaseEntity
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
    [MaxLength(255)]
    public string? Class { get; set; }
    public DateTime? WaitingTime { get; set; }
    public DateTime? ProcessingTime { get; set; }
}
 