using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class UserHandheld : BaseEntity
{
    [Required]
    public int UserID { get; set; }
    [Required]
    public int HandheldID { get; set; }
    [Required]
    [MaxLength(12)]
    public string UserName { get; set; } 
    [Required]
    [MaxLength(25)]
    public string Password { get; set; } 
    [MaxLength(25)]
    public string? SQLUser { get; set; }
    [MaxLength(25)]
    public string? SQLPassword { get; set; }
    [Required]
    [MaxLength(200)]
    public string HandheldName { get; set; } 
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
    [MaxLength(25)]
    public string? Mobile { get; set; }
}
 