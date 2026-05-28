using AuditNow.Core.Domain.Models.Permissions;

namespace AuditNow.Services.Security;

/// <summary>
///     PermissionRecord provider
/// </summary>
public partial interface IPermissionProvider
{
    /// <summary>
    ///     Get permissions
    /// </summary>
    /// <returns>Permissions</returns>
    IEnumerable<PermissionRecord> GetPermissions();

    /// <summary>
    ///     Get default permissions
    /// </summary>
    /// <returns>Default permissions</returns>
    IEnumerable<DefaultPermission> GetDefaultPermissions();
}