using System.ComponentModel.DataAnnotations;

namespace AuditNow.CrossCutting.Identity.Models.ViewModels;

public class LoginViewModel
{
    [Required]
    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    public string? Password { get; set; }
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
    public string? SiteKey { get; set; }
}
