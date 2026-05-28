namespace AuditNow.CrossCutting.Identity.Models.ViewModels;

public class UpdateUserViewModel
{
    /// <summary>
    /// User Id
    /// </summary>
    public Guid Id { get; set; }
    /// <summary>
    /// User Email
    /// </summary>
    public string? Email { get; set; }
    /// <summary>
    /// Gets or sets a value indicating whether the user's email address has been confirmed.
    /// </summary>
    public bool EmailConfirmed { get; set; }
    /// <summary>
    /// User First Name
    /// </summary>
    public string? FirstName { get; set; }
    /// <summary>
    /// User Last Name
    /// </summary>
    public string? LastName { get; set; }
    /// <summary>
    /// User Full Name
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();
    /// <summary>
    /// User avatar path/url
    /// </summary>
    public string? AvatarUrl { get; set; }
    /// <summary>
    /// User Phone Number
    /// </summary>
    public string? PhoneNumber { get; set; }
    /// <summary>
    /// Gets or sets a value indicating whether the phone number associated with the user has been confirmed.
    /// </summary>
    public bool PhoneNumberConfirmed { get; set; }
    /// <summary>
    /// Is User Active
    /// </summary>
    public bool IsActive { get; set; }
    /// <summary>
    /// Is User Verified
    /// </summary>
    public bool IsVerified { get; set; }
    /// <summary>
    /// Gets or sets a value indicating whether two-factor authentication is enabled for the user.
    /// </summary>
    public bool TwoFactorEnabled { get; set; }
    /// <summary>
    /// User Roles
    /// </summary>
    public IList<Guid> Roles { get; set; } = new List<Guid>();
    /// <summary>
    /// User role names
    /// </summary>
    public IList<string> RoleNames { get; set; } = new List<string>();
}