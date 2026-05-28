
namespace AuditNow.CrossCutting.Identity.Identity.User;

public class PasswordPolicyOptions
{
    public List<string> BannedPasswords { get; set; } = new();
    public bool DisallowUsernameInPassword { get; set; } = true;
    public int PasswordResetTokenExpiryInHours { get; set; }
}