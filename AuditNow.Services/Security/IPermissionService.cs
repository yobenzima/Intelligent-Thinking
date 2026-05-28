using AuditNow.Core.Domain.Models.Permissions;
using AuditNow.Core.Domain.Models.UserGroup;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Security;

/// <summary>
/// PermissionRecord service interface
/// </summary>
public partial interface IPermissionService
{
    /// <summary>
    ///     Gets a permission
    /// </summary>
    /// <param name="permissionId">PermissionRecord identifier</param>
    /// <returns>PermissionRecord</returns>
    Task<PermissionRecord> GetPermissionRecordByIdAsync(int permissionId);

    /// <summary>
    ///     Gets a permission
    /// </summary>
    /// <param name="systemName">PermissionRecord system name</param>
    /// <returns>PermissionRecord</returns>
    Task<PermissionRecord> GetPermissionRecordBySystemNameAsync(string systemName);

    /// <summary>
    ///     Gets all permissions
    /// </summary>
    /// <returns>Permissions</returns>
    Task<IList<PermissionRecord>> GetAllPermissionRecordsAsync();

    /// <summary>
    ///     Inserts a permission
    /// </summary>
    /// <param name="permission">PermissionRecord</param>
    Task InsertPermissionAsync(PermissionRecord permission);

    /// <summary>
    ///     Updates the permission
    /// </summary>
    /// <param name="permission">PermissionRecord</param>
    Task UpdatePermissionAsync(PermissionRecord permission);

    /// <summary>
    ///     Delete a permission
    /// </summary>
    /// <param name="permission">PermissionRecord</param>
    Task DeletePermissionAsync(PermissionRecord permission);

    /// <summary>
    ///     AuthorizeAsync permission
    /// </summary>
    /// <param name="permission">PermissionRecord</param>
    /// <returns>true - authorized; otherwise, false</returns>
    Task<bool> AuthorizeAsync(PermissionRecord permission);

    /// <summary>
    ///     AuthorizeAsync permission
    /// </summary>
    /// <param name="permission">PermissionRecord</param>
    /// <param name="groupUser">GroupUser</param>
    /// <returns>true - authorized; otherwise, false</returns>
    Task<bool> AuthorizeAsync(PermissionRecord permission, GroupUser groupUser);

    /// <summary>
    ///     AuthorizeAsync permission
    /// </summary>
    /// <param name="permissionSystemName">PermissionRecord system name</param>
    /// <returns>true - authorized; otherwise, false</returns>
    Task<bool> AuthorizeAsync(string permissionSystemName);

    /// <summary>
    ///     AuthorizeAsync permission
    /// </summary>
    /// <param name="permissionSystemName">PermissionRecord system name</param>
    /// <param name="groupUser">GroupUser</param>
    /// <returns>true - authorized; otherwise, false</returns>
    Task<bool> AuthorizeAsync(string permissionSystemName, GroupUser groupUser);

    /// <summary>
    ///     Gets a permission actions
    /// </summary>
    /// <param name="systemName">PermissionRecord system name</param>
    /// <param name="customerGroupId">GroupUser group ident</param>
    /// <returns>PermissionRecord action</returns>
    Task<IList<PermissionRecord>> GetPermissionActionsAsync(string systemName, int groupId);

    /// <summary>
    ///     Inserts a permission action
    /// </summary>
    /// <param name="permissionAction">PermissionRecord</param>
    Task InsertPermissionActionAsync(PermissionRecord permissionAction);

    /// <summary>
    ///     Inserts a permission action record
    /// </summary>
    /// <param name="permissionAction">PermissionRecord</param>
    Task DeletePermissionActionAsync(PermissionRecord permissionAction);

    /// <summary>
    ///     AuthorizeAsync permission for action
    /// </summary>
    /// <param name="permissionSystemName">PermissionRecord record system name</param>
    /// <param name="permissionActionName">PermissionRecord action name</param>
    /// <returns>true - authorized; otherwise, false</returns>
    Task<bool> AuthorizeActionAsync(string permissionSystemName, string permissionActionName);
}
