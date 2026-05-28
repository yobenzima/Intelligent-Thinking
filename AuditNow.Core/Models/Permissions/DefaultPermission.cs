
using AuditNow.Core.Domain.Models.Permissions;

/// <summary>
///     Represents a default permission
/// </summary>
public class DefaultPermission
{
    /// <summary>
    ///     Gets or sets the customer group system name
    /// </summary>
    public string? UserGroupSystemName { get; set; }

    /// <summary>
    ///     Gets or sets the permissions
    /// </summary>
    public IEnumerable<PermissionRecord> Permissions { get; set; } = new List<PermissionRecord>();
}