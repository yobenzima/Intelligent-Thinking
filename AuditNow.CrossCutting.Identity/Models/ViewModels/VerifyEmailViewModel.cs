using System.ComponentModel.DataAnnotations;

namespace AuditNow.CrossCutting.Identity.Models.ViewModels;

public class VerifyEmailViewModel
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Verification code is required")]
    [Display(Name = "Verification Code")]
    [StringLength(12, MinimumLength = 8, ErrorMessage = "Verification code must at least be 8 characters")]
    public string VerificationCode { get; set; } = string.Empty;
}