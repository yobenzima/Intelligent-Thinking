namespace AuditNow.Core.Models;

/// <summary>
/// Represents the user registration type formatting enumeration
/// </summary>
public enum UserRegistrationType
{
    /// <summary>
    /// Standard account creation
    /// </summary>
    Standard = 1,

    /// <summary>
    /// Email validation is required after registration
    /// </summary>
    EmailValidation = 2,

    /// <summary>
    /// A customer should be approved by administrator
    /// </summary>
    AdminApproval = 3,

    /// <summary>
    /// Registration is disabled
    /// </summary>
    Disabled = 4
}

/// <summary>
/// Represents the customer login type.
/// </summary>
public enum UserLoginType
{
    /// <summary>
    /// The username will be used to login.
    /// </summary>
    Username = 10,
    /// <summary>
    /// The email will be used to login.
    /// </summary>
    Email = 20,
    /// <summary>
    /// The username or the email address can be used to login.
    /// </summary>
    UsernameOrEmail = 30
}
/// <summary>
/// Password format enumeration
/// </summary>
public enum PasswordFormat
{
    Clear = 0,
    Hashed = 1,
    Encrypted = 2
}