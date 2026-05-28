using AuditNow.Core;
using AuditNow.CrossCutting.Identity.Data;
using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.CrossCutting.Identity.Models;
using AuditNow.CrossCutting.Identity.Models.ViewModels;
using AuditNow.Data;
using AuditNow.Services.Emails;
using AuditNow.Services.JwtTokens;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

using System.IdentityModel.Tokens.Jwt;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Security.Claims;
using System.Text;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/useraccount")]
    [ApiController]
    public class UserAccountController : ApiController
    {
        private readonly SignInManager<ApplicationUser> mSignInManager;
        private readonly UserManager<ApplicationUser> mUserManager;
        private readonly AppJwtSettings mAppJwtSettings;
        private readonly ITokenService mTokenService;
        private readonly IEmailService mEmailService;
        private readonly AuditNowIdentityDbContext mAuditNowIdentityDbContext;

        public UserAccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IOptions<AppJwtSettings> appJwtSettings,
            ITokenService tokenService,
            IEmailService emailService,
            AuditNowIdentityDbContext auditNowIdentityDbContext)
        {
            mUserManager = userManager;
            mSignInManager = signInManager;
            mAppJwtSettings = appJwtSettings.Value;
            mTokenService = tokenService;
            mEmailService = emailService;
            mAuditNowIdentityDbContext = auditNowIdentityDbContext;
        }

        [HttpPost]
        [Route("Register")]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return CustomResponse(ModelState);

            var tUser = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
            };

            var tEmailConfirmationCode = CommonHelper.GenerateVerificationCode();
            tUser.VerificationCode = tEmailConfirmationCode;
            tUser.VerificationCodeExpiry = DateTime.Now.AddDays(2);// Code valid for 2 days.
            tUser.IsVerified = false;
            tUser.EmailConfirmed = false;

            using var tTransaction = await mAuditNowIdentityDbContext.Database.BeginTransactionAsync();

            var tResult = await mUserManager.CreateAsync(tUser, model.Password!);

            if (!tResult.Succeeded)
            {
                foreach (var error in tResult.Errors)
                    AddError(error.Description);

                return CustomResponse();
            }
            // New users are not auto-assigned elevated roles.
            // Admins can assign roles later via role-management workflows.
            await tTransaction.CommitAsync();

            // Send confirmation email
            await mEmailService.SendConfirmationEmailAsync(model.Email!, tEmailConfirmationCode);

            return Ok(tUser);
        }

        [HttpPost]
        [Route("Reregistration")]
        public async Task<ActionResult> Reregistration(ReregisterViewModel model)
        {
            if (!ModelState.IsValid)
                return CustomResponse(ModelState);

            var tUser = await mUserManager.FindByEmailAsync(model.Email!);

            if (tUser == null)
            {
                AddError("No account found with this email address.");
                return CustomResponse();
            }

            if (tUser.IsVerified || tUser.EmailConfirmed)
            {
                AddError("Account is already verified. Please log in.");
                return CustomResponse();
            }

            // If password is supplied, update it
            if (!string.IsNullOrEmpty(model.Password))
            {
                var tToken = await mUserManager.GeneratePasswordResetTokenAsync(tUser);
                var tPasswordResult = await mUserManager.ResetPasswordAsync(tUser, tToken, model.Password);

                if (!tPasswordResult.Succeeded)
                {
                    foreach (var error in tPasswordResult.Errors)
                        AddError(error.Description);
                    return CustomResponse();
                }
            }

            // Generate new verification code and expiry
            tUser.VerificationCode = CommonHelper.GenerateVerificationCode();
            tUser.VerificationCodeExpiry = DateTime.Now.AddDays(2);

            // Save changes
            var tUpdateResult = await mUserManager.UpdateAsync(tUser);
            if (!tUpdateResult.Succeeded)
            {
                foreach (var error in tUpdateResult.Errors)
                    AddError(error.Description);
                return CustomResponse();
            }

            // Resend confirmation email
            await mEmailService.SendConfirmationEmailAsync(tUser.Email!, tUser.VerificationCode);

            return Ok("A new verification code has been sent to your email.");
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginViewModel loginUser)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var tResult = await mSignInManager.PasswordSignInAsync(loginUser.Email!, loginUser.Password!, false, true);

            if (tResult.Succeeded)
            {
                // Get the ApplicationUser
                var tUser = await mUserManager.FindByEmailAsync(loginUser.Email!);

                if (tUser == null)
                    return NotFound();

                //var tAccessToken = GenerateJwtToken(tUser);
                (string AccessToken, RefreshToken RefreshToken) tJwtTokens = GenerateJwtTokens(tUser);

                // Save the refresh tToken. We are calling the AuditNowIdentityDbContext directly here
                // as opposed to going through a repository or service layer.
                mAuditNowIdentityDbContext.RefreshTokens.Add(tJwtTokens.RefreshToken);
                await mAuditNowIdentityDbContext.SaveChangesAsync();

                return Ok(new ApiAuthResponse
                {
                    AccessToken = tJwtTokens.AccessToken,
                    RefreshToken = tJwtTokens.RefreshToken.Token,
                });
            }

            if (tResult.IsLockedOut)
            {
                AddError("This tUser is temporarily blocked");
                return CustomResponse();
            }

            AddError("Incorrect tUser or password");
            return CustomResponse();
        }

        [HttpPost]
        [Route("ConfirmRegistration")]
        public async Task<ActionResult> ConfirmRegistration(ConfirmRegistrationViewModel request)
        {
            if (!ModelState.IsValid)
                return CustomResponse(ModelState);

            var tUser = await mUserManager.FindByEmailAsync(request.Email!);
            if (tUser == null)
            {
                AddError("Unauthorized");
                return CustomResponse();
            }

            // Check if the code is valid and has not expired
            if (tUser.VerificationCode != request.Code || tUser.VerificationCodeExpiry < DateTime.Now)
            {
                AddError("Invalid or expired verification code.");
                return CustomResponse();
            }

            // Mark the tUser as verified
            tUser.IsVerified = true;
            tUser.EmailConfirmed = true;
            tUser.VerificationCode = null; // Clear the code to prevent reuse
            tUser.VerificationCodeExpiry = null;

            var tResult = await mUserManager.UpdateAsync(tUser);

            if (tResult.Succeeded)
            {
                return Ok(new { Message = "Registration successfully confirmed." });
            }

            foreach (var error in tResult.Errors)
                AddError(error.Description);

            return CustomResponse();
        }

        [HttpPost]
        [Route("ResendConfirmationEmail")]
        public async Task<ActionResult> ResendConfirmationEmail(ResendConfirmationEmailViewModel request)
        {
            if (!ModelState.IsValid)
                return CustomResponse(ModelState);

            var tUser = await mUserManager.FindByEmailAsync(request.Email!);
            if (tUser == null)
            {
                AddError("Unauthorized");
                return CustomResponse();
            }
            if (tUser.IsVerified)
            {
                AddError("This tUser is already verified.");
                return CustomResponse();
            }
            // Generate a new verification code
            var tNewVerificationCode = CommonHelper.GenerateVerificationCode();
            tUser.VerificationCode = tNewVerificationCode;
            tUser.VerificationCodeExpiry = DateTime.Now.AddDays(2); // Code valid for 2 days
            var tResult = await mUserManager.UpdateAsync(tUser);
            if (!tResult.Succeeded)
            {
                foreach (var error in tResult.Errors)
                    AddError(error.Description);
                return CustomResponse();
            }
            // Send the confirmation email
            await mEmailService.SendConfirmationEmailAsync(request.Email!, tNewVerificationCode);
            return Ok(new { Message = "A new confirmation email has been sent." });
        }

        [HttpPost]
        [Route("Logout")]
        public async Task<IActionResult> Logout()
        {
            await mSignInManager.SignOutAsync();
            return Ok(new { Message = "Logged out successfully." });
        }

        [HttpPost]
        [Route("RefreshToken")]
        public async Task<IActionResult> RefreshToken(RefreshToken refreshToken)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            // FIX: Replace .WhereAwait with a direct query for the tUser
            var tUser = await mUserManager.FindByIdAsync(refreshToken.UserId.ToString());

            if (tUser == null)
            {
                AddError("Invalid access tToken or refresh tToken");
                return CustomResponse();
            }
            var tUserEmail = tUser.Email;
            // tUser is already loaded, so this is redundant, but keeping the logic as in original
            // If you want to keep the FindByEmailAsync, you can, but it's not necessary
            // var tUser = await mUserManager.FindByEmailAsync(tUserEmail!);
            // if (tUser == null)
            // {
            //     AddError("The tUser does not exist");
            //     return CustomResponse();
            // }
            var tSavedRefreshToken = mAuditNowIdentityDbContext.RefreshTokens.SingleOrDefault(rt => rt.Token == refreshToken.Token);
            if (tSavedRefreshToken == null)
            {
                AddError("The refresh tToken does not exist");
                return CustomResponse();
            }
            if (tSavedRefreshToken.IsUsed)
            {
                AddError("The refresh tToken has been used");
                return CustomResponse();
            }
            if (tSavedRefreshToken.IsRevoked)
            {
                AddError("The refresh tToken has been revoked");
                return CustomResponse();
            }
            if (tSavedRefreshToken.ExpiryDate < DateTime.Now)
            {
                AddError("The refresh tToken has expired");
                return CustomResponse();
            }
            if (tSavedRefreshToken.UserId != tUser.Id)
            {
                AddError("The refresh tToken does not match the tUser");
                return CustomResponse();
            }
            // Mark the old refresh tToken as used
            tSavedRefreshToken.IsUsed = true;
            tSavedRefreshToken.IsRevoked = true;
            tSavedRefreshToken.ExpiryDate = DateTime.Now;
            tSavedRefreshToken.IpAddress = GetIpAddress();
            mAuditNowIdentityDbContext.RefreshTokens.Update(tSavedRefreshToken);
            await mAuditNowIdentityDbContext.SaveChangesAsync();
            // Generate new tokens
            (string AccessToken, RefreshToken RefreshToken) tJwtTokens = GenerateJwtTokens(tUser);
            // Save the new refresh tToken
            mAuditNowIdentityDbContext.RefreshTokens.Add(tJwtTokens.RefreshToken);
            await mAuditNowIdentityDbContext.SaveChangesAsync();
            return Ok(new ApiAuthResponse
            {
                AccessToken = tJwtTokens.AccessToken,
                RefreshToken = tJwtTokens.RefreshToken.Token,
            });
        }

        [HttpPost]
        [Route("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return CustomResponse(ModelState);

            var tUser = await mUserManager.FindByEmailAsync(model.Email!);
            if (tUser == null || !(await mUserManager.IsEmailConfirmedAsync(tUser)))
                // Don't reveal existence, but still return generic response without tToken
                return Ok(new { Message = "If the email is registered, a password reset link has been sent." });

            // Generate password reset tToken
            var tToken = await mUserManager.GeneratePasswordResetTokenAsync(tUser);
            //var tEncodedToken = System.Web.HttpUtility.UrlEncode(tToken);
            var tEncodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(tToken));
            // Return tToken to client (MVC app), do NOT send email or generate link
            return Ok(new { Token = tEncodedToken, Message = "If the email is registered, a password reset link has been sent." });
        }

        [HttpGet]
        [Route("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var tUsers = await mUserManager.Users.ToListAsync();
            return Ok(tUsers);
        }

        [HttpGet]
        [Route("GetUserByEmail")]
        public async Task<IActionResult> GetUserByEmail([FromBody] string email)
        {
            var tUser = await mUserManager.FindByEmailAsync(email);
            if (tUser == null)
            {
                return NotFound();
            }
            return Ok(tUser);
        }
        [HttpGet]
        [Route("GetUserById")]
        public async Task<IActionResult> GetUserById([FromBody] Guid id)
        {
            var tUser = await mUserManager.FindByIdAsync(id.ToString());
            if (tUser == null)
            {
                return NotFound();
            }
            return Ok(tUser);
        }

        [HttpGet]
        [Authorize]
        [Route("GetUserDetails")]
        public async Task<IActionResult> GetUserDetails()
        {
            var tUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrWhiteSpace(tUserId))
            {
                AddError("Unable to resolve current user.");
                return CustomResponse();
            }

            var tUser = await mUserManager.FindByIdAsync(tUserId);
            if (tUser == null)
            {
                AddError("The user does not exist");
                return CustomResponse();
            }

            var tRoleNames = (await mUserManager.GetRolesAsync(tUser))
                .OrderBy(x => x)
                .ToList();

            var tRoleIds = await mAuditNowIdentityDbContext.UserRoles
                .Where(x => x.UserId == tUser.Id)
                .Select(x => x.RoleId)
                .ToListAsync();

            var tViewModel = new UpdateUserViewModel
            {
                Id = tUser.Id,
                Email = tUser.Email,
                EmailConfirmed = tUser.EmailConfirmed,
                FirstName = tUser.FirstName,
                LastName = tUser.LastName,
                PhoneNumber = tUser.PhoneNumber,
                PhoneNumberConfirmed = tUser.PhoneNumberConfirmed,
                IsVerified = tUser.IsVerified,
                TwoFactorEnabled = tUser.TwoFactorEnabled,
                AvatarUrl = tUser.AvatarUrl,
                Roles = tRoleIds,
                RoleNames = tRoleNames
            };

            return Ok(tViewModel);
        }

        /// <summary>
        /// Update User Details
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Authorize]
        [Route("UpdateUserDetails")]
        public async Task<IActionResult> UpdateUserDetails(UpdateUserViewModel model)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var tUser = await mUserManager.FindByIdAsync(model.Id.ToString());
            if (tUser == null)
            {
                AddError("The user does not exist");
                return CustomResponse();
            }

            tUser.Email = model.Email;
            tUser.UserName = model.Email;
            tUser.FirstName = model.FirstName;
            tUser.LastName = model.LastName;
            tUser.PhoneNumber = model.PhoneNumber;
            tUser.AvatarUrl = model.AvatarUrl;

            var tResult = await mUserManager.UpdateAsync(tUser);
            if (!tResult.Succeeded)
            {
                foreach (var error in tResult.Errors)
                    AddError(error.Description);
                return CustomResponse();
            }

            var tRoleNames = (await mUserManager.GetRolesAsync(tUser))
                .OrderBy(x => x)
                .ToList();

            var tRoleIds = await mAuditNowIdentityDbContext.UserRoles
                .Where(x => x.UserId == tUser.Id)
                .Select(x => x.RoleId)
                .ToListAsync();

            return Ok(new UpdateUserViewModel
            {
                Id = tUser.Id,
                Email = tUser.Email,
                EmailConfirmed = tUser.EmailConfirmed,
                FirstName = tUser.FirstName,
                LastName = tUser.LastName,
                PhoneNumber = tUser.PhoneNumber,
                PhoneNumberConfirmed = tUser.PhoneNumberConfirmed,
                IsVerified = tUser.IsVerified,
                TwoFactorEnabled = tUser.TwoFactorEnabled,
                AvatarUrl = tUser.AvatarUrl,
                Roles = tRoleIds,
                RoleNames = tRoleNames
            });
        }
        //Reset Password
        [HttpPost]
        [Route("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return CustomResponse(ModelState);

            var tUser = await mUserManager.FindByEmailAsync(model.Email!);
            if (tUser is null)
                return Ok(new { Message = "If the email is registered, a password reset link has been sent." }); // Don't reveal that the tUser does not exist


            // Decode the Base64Url-encoded token to get the original Identity token
            string tDecodedToken;
            try
            {
                var tTokenBytes = WebEncoders.Base64UrlDecode(model.Token!);
                tDecodedToken = Encoding.UTF8.GetString(tTokenBytes);
            }
            catch
            {
                AddError("Invalid or malformed token.");
                return CustomResponse();
            }

            var tResult = await mUserManager.ResetPasswordAsync(tUser, tDecodedToken, model.ConfirmPassword!);
            if (tResult.Succeeded)
                return Ok(new { Success = true, Message = "Password has been reset successfully." });

            foreach (var error in tResult.Errors)
                AddError(error.Description);
            return CustomResponse();
        }

        // --- Verify reset token (does NOT consume the token) ---
        [HttpPost("VerifyResetToken")]
        public async Task<IActionResult> VerifyResetToken([FromBody] VerifyResetTokenViewModel model)
        {
            if (!ModelState.IsValid)
                return CustomResponse(ModelState);

            var tUser = await mUserManager.FindByEmailAsync(model.Email!);
            // Generic response when user not found
            if (tUser == null)
                return Ok(new { valid = false });

            string tDecodedToken;
            try
            {
                var tTokenBytes = WebEncoders.Base64UrlDecode(model.Token!);
                tDecodedToken = Encoding.UTF8.GetString(tTokenBytes);
            }
            catch
            {
                // Malformed token -> invalid
                return Ok(new { valid = false });
            }

            var tTokenProvider = mUserManager.Options.Tokens.PasswordResetTokenProvider;
            var tIsTokenValid = await mUserManager.VerifyUserTokenAsync(tUser, tTokenProvider, "ResetPassword", tDecodedToken);

            return Ok(new { valid = tIsTokenValid });
        }
        #region Helpers
        private (string AccessToken, RefreshToken RefreshToken) GenerateJwtTokens(ApplicationUser user)
        {
            var tJwtToken = mTokenService.GenerateJwtTokens(user);
            return tJwtToken;
        }

        private string GetIpAddress()
        {
            // Get the IP address from the current HTTP context
            var tServiceProvider = HttpContext.RequestServices;
            var tHttpContext = tServiceProvider.GetService<IHttpContextAccessor>()?.HttpContext;
            if (tHttpContext is not null)
            {
                if (tHttpContext.Request != null && tHttpContext.Request.Headers != null)
                {
                    if (tHttpContext.Request.Headers.TryGetValue("X-Forwarded-For", out var tForwardedFor) && !StringValues.IsNullOrEmpty(tForwardedFor))
                    {
                        return tForwardedFor.ToString();
                    }
                    return tHttpContext.Connection?.RemoteIpAddress?.ToString() ?? "Unknown";
                }
            }
            return "unknown";
        }

        private async Task<string> GeneratePasswordResetToken(ApplicationUser user)
        {
            var tToken = await mUserManager.GeneratePasswordResetTokenAsync(user);
            return tToken;
        }
        #endregion
    }
}
