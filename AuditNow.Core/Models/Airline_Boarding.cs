using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Airline_Boarding : BaseEntity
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
    public DateTime? PAX_Queing_Time { get; set; }
    public DateTime? Last_PAX_Aircraft_Enter_Time { get; set; }
    public DateTime? Total_Time { get; set; }
}
 