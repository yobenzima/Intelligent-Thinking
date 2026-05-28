using AuditNow.Core.Configuration;
using AuditNow.Core.Models;

namespace AuditNow.Core.Domain.Models.Configuration;

public class UserSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating the user login type.
    /// </summary>
    public UserLoginType UserLoginType { get; set; } = UserLoginType.UsernameOrEmail;

    /// <summary>
    /// Default password format for customers
    /// </summary>
    public PasswordFormat DefaultPasswordFormat { get; set; } = PasswordFormat.Hashed;

    /// <summary>
    /// Gets or sets a user password format (SHA1, MD5) when passwords are hashed.
    /// </summary>
    public string HashedPasswordFormat { get; set; } = "SHA1";

    /// <summary>
    /// Gets or sets the minimum password length.
    /// </summary>
    public int PasswordMinLength { get; set; } = 6;

    /// <summary>
    /// Gets or sets a value indicating whether password requires digits.
    /// </summary>
    public bool PasswordRequireDigit { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether password requires uppercase chars.
    /// </summary>
    public bool PasswordRequireUppercase { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether password requires lowercase chars.
    /// </summary>
    public bool PasswordRequireLowercase { get; set; } = true;

    /// <summary>
    /// Gets or sets the number of required unique chars in passwords.
    /// </summary>
    public int PasswordRequiredUniqueChars { get; set; } = 1;

    /// <summary>
    /// Gets or sets a value indicating whether password requires non alphanumeric chars.
    /// </summary>
    public bool PasswordRequireNonAlphanumeric { get; set; } = true;

    /// <summary>
    /// User registration type
    /// </summary>
    public UserRegistrationType UserRegistrationType { get; set; } = UserRegistrationType.Standard;

    #region Form fields

    /// <summary>
    /// Gets or sets a value indicating whether 'Gender' is enabled.
    /// </summary>
    public bool GenderEnabled { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether 'Title' is enabled.
    /// </summary>
    public bool TitleEnabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether 'FirstName' is required.
    /// </summary>
    public bool FirstNameRequired { get; set; } = false;

    /// <summary>
    /// Gets or sets a value indicating whether 'LastName' is required.
    /// </summary>
    public bool LastNameRequired { get; set; } = false;

    /// <summary>
    /// Gets or sets a value indicating whether 'Date of Birth' is enabled.
    /// </summary>
    public bool DateOfBirthEnabled { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether 'country' is required.
    /// </summary>
    public bool CountryRequired { get; set; } = false;

    /// <summary>
    /// Gets or sets a value indicating whether 'province' is required.
    /// </summary>
    public bool ProvinceRequired { get; set; } = false;

    /// <summary>
    /// Gets or sets a value indicating whether Captcha is enabled.
    /// </summary>
    public bool DisplayCaptcha { get; set; }
    #endregion

    /// <summary>
    /// Identifier of a user role that new registered customers will be assigned to.
    /// </summary>
    public int? RegisterUserRoleId { get; set; }
}
