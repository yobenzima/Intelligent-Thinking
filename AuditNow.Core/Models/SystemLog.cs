using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class SystemLog : BaseEntity
{
    [Required]
    public long LogID { get; set; }
    public int? UserID { get; set; }
    public int? ContactID { get; set; }
    [Required]
    [MaxLength(200)]
    public string message_ { get; set; } 
    [Required]
    [MaxLength(25)]
    public string TransactionType { get; set; } 
    [Required]
    public DateTime LogDate { get; set; }
}
 