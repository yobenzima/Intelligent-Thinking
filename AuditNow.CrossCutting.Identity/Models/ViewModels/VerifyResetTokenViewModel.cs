using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.CrossCutting.Identity.Models.ViewModels;

public class VerifyResetTokenViewModel
{
    [Required, EmailAddress]
    public string? Email { get; set; }

    // This is the Base64Url-encoded token sent to the user (do not decode in client)
    [Required]
    public string? Token { get; set; }
}
