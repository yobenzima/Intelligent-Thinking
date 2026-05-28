using Microsoft.AspNetCore.Identity;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.CrossCutting.Identity.Configurations;

public class CustomPasswordValidator : IPasswordValidator<IdentityUser>
{
    private readonly HashSet<string> _commonPasswords = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "123456", "123456789", "qwerty"    
        // Read from Configuration or external source as needed
    };

    public async Task<IdentityResult> ValidateAsync(UserManager<IdentityUser> manager, IdentityUser user, string? password)
    {
        List<IdentityError> tErrors = new ();

        if(password == null)
            return await Task.FromResult(IdentityResult.Failed(new IdentityError { Code = "PasswordNull", Description = "Password is required." }));

        // Disallow containing username or email local-part
        if(!String.IsNullOrEmpty(user.UserName) && password.Contains(user.UserName, StringComparison.OrdinalIgnoreCase))
            tErrors.Add(new IdentityError { Code = "PasswordContainsUserName", Description = "Password cannot contain username." });

        var tEmailFragment = user.Email?.Split('@').FirstOrDefault();
        if(!String.IsNullOrEmpty(tEmailFragment) && password.Contains(tEmailFragment, StringComparison.OrdinalIgnoreCase))
            tErrors.Add(new IdentityError { Code = "PasswordContainsEmail", Description = "Password cannot contain email parts." });

        // Disallow common passwords
        if(_commonPasswords.Contains(password))
            tErrors.Add(new IdentityError { Code = "CommonPassword", Description = "This password is too common." });

        return await Task.FromResult(tErrors.Any() ? IdentityResult.Failed(tErrors.ToArray()) : IdentityResult.Success);
    }
}
