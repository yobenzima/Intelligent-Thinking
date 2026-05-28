
using Axios.Core.Domain.Permissions;

namespace Axios.Core.Common.Security;

/// <summary>
///     Standard permissions
/// </summary>
public static partial class StandardPermission
{
    //admin area permissions
    public static readonly PermissionRecord ManageAccessAdminPanel = new() {
        Name = "Access admin",
        Description = PermissionSystemName.AccessAdminPanel,
        PermissionCategoryId = 1
    };
}