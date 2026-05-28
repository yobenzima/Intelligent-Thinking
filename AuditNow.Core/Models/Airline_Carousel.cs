using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Airline_Carousel : BaseEntity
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
    public DateTime? First_Bag_Time { get; set; }
    public DateTime? Last_Bag_Time { get; set; }
    public DateTime? First_Last_Bag_Average_Time { get; set; }
}
 