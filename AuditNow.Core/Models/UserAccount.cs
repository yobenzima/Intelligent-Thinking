using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class UserAccount : BaseEntity
{
    [Required]
    [MaxLength(75)]
    public string AccountName { get; set; } 
    [Required]
    [MaxLength(12)]
    public string Salutation { get; set; } 
    [Required]
    [MaxLength(25)]
    public string FirstName { get; set; } 
    [Required]
    [MaxLength(25)]
    public string LastName { get; set; } 
    [MaxLength(125)]
    public string? Email { get; set; }
}
 