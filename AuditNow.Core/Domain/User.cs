using System.ComponentModel.DataAnnotations;

namespace Axios.Core.Domain
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? EmailAddress { get; set; }
        public string PasswordSalt { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public Boolean IsLocked { get; set; }
        public Boolean IsEnabled { get; set; }
        public string? PermittedWorkstations { get; set; }
        public DateTime? AccountExpirationTS { get; set; }
        public DateTime? LastLogonTS { get; set; }
        public int BadLogonCount { get; set; }
        public DateTime? LastBadPasswordAttemptTS { get; set; }
        public DateTime? AccountLockoutTS { get; set; }
        public Boolean ChangePasswordAtNextLogon { get; set; }
        public Boolean UserCannotChangePassword { get; set; }
        public Boolean PasswordNeverExpires { get; set; }
        public string? Domain { get; set; }
        public string? Sid { get; set; }
        public long SyncTS { get; set; }
    }
}
