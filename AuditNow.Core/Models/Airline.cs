using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Airline : BaseEntity
{
    [Required]
    public int AirlineID { get; set; }
    [Required]
    public int AccountID { get; set; }
    [Required]
    [MaxLength(150)]
    public string AirlineTitle { get; set; } 
    [Required]
    [MaxLength(5)]
    public string AirlineCode { get; set; } 
    [Required]
    public bool Active { get; set; }
    [Required]
    [MaxLength(50)]
    public string LastUpdatedBy { get; set; } 
    [Required]
    public DateTime LastUpdatedDate { get; set; }
}
 