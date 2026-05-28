using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class AccountContact
{
    [Key]
    public int AccountContactID { get; set; }
    [Required]
    public int AccountID { get; set; }
    public int? ContactID { get; set; }
    public int? UserID { get; set; }
    [Required]
    public bool IsAccountMainContact { get; set; }
    public DateTime? LastUpdated { get; set; }
    [MaxLength(12)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
}
 