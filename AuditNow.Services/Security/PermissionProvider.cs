using Axios.Core.Common.Security;
using Axios.Core.Domain.Permissions;

namespace Axios.Services.Security;

public class PermissionProvider : IPermissionProvider
{
    public virtual IEnumerable<PermissionRecord> GetPermissions()
    {
        return new[] {
            StandardPermission.ManageAccessAdminPanel,
        };
    }

    public virtual IEnumerable<DefaultPermission> GetDefaultPermissions()
    {
        return new[] {
            new DefaultPermission {
                UserGroupSystemName = SystemUserGroupNames.Administrators,
                Permissions = new[] {
                    StandardPermission.ManageAccessAdminPanel,
                }
            },
        };
    }
}