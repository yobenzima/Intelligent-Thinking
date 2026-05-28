using AuditNow.Core.Data;
using AuditNow.Core.Domain.Models.Permissions;
using AuditNow.Core.Domain.Models.UserGroup;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Security;

public class PermissionService : IPermissionService
{
    #region Fields
    private readonly IRepository<PermissionRecord> mPermissionRecordRepository;
    private readonly IRepository<PermissionRecord> mPermissionActionRepository;
    //private readonly IGroupService mGroupService;
    #endregion

    #region Ctor
    public PermissionService(IRepository<PermissionRecord> permissionRepository, 
        IRepository<PermissionRecord> permissionActionRepository /*, 
        IGroupService groupService */)
    {
        mPermissionRecordRepository = permissionRepository;
        mPermissionActionRepository = permissionActionRepository;
        //mGroupService = groupService;
    }
    #endregion

    #region Methods
    public virtual Task<bool> AuthorizeAsync(PermissionRecord permission)
    {
        throw new NotImplementedException();
    }

    public virtual Task<bool> AuthorizeAsync(PermissionRecord permission, GroupUser groupUser)
    {
        throw new NotImplementedException();
    }

    public virtual async Task<bool> AuthorizeAsync(string permissionSystemName)
    {
        // TODO: Implement this method
        return await AuthorizeAsync(permissionSystemName, new GroupUser());
    }

    public virtual async Task<bool> AuthorizeAsync(string permissionSystemName, GroupUser groupUser)
    {
        if(string.IsNullOrEmpty(permissionSystemName))
            return false;
        // TODO: Implement this method
        //var tGroups = await mGroupService.GetAllGroupUsers(groupUser.GroupId.ToString());

        
        // TODO: Implement this method
        return false;
    }

    public virtual Task<bool> AuthorizeActionAsync(string permissionSystemName, string permissionActionName)
    {
        throw new NotImplementedException();
    }

    public virtual Task DeletePermissionAsync(PermissionRecord permission)
    {
        throw new NotImplementedException();
    }

    public virtual Task DeletePermissionActionAsync(PermissionRecord permissionAction)
    {
        throw new NotImplementedException();
    }
    /// <summary>
    /// Gets all permissions.
    /// </summary>
    /// <returns>Permissions</returns>
    public virtual Task<IList<PermissionRecord>> GetAllPermissionRecordsAsync()
    {
        //var tPermissions = mPermissionRecordRepository.GetPagedAsync(tQuery => {

        //    return from pr in tQuery
        //             orderby pr.Name
        //             select pr;
        //});

        //return tPermissions;
        return (Task<IList<PermissionRecord>>)Task.CompletedTask;
    }
    /// <summary>
    /// Gets all permission actions.
    /// </summary>
    /// <param name="systemName"></param>
    /// <param name="groupId"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public virtual async Task<IList<PermissionRecord>> GetPermissionActionsAsync(string systemName, int groupId)
    {
        return await Task.FromResult(mPermissionActionRepository.Table
               .Where(pa => pa.Name == systemName).ToList());       
    }

    public virtual async Task<PermissionRecord> GetPermissionRecordByIdAsync(int permissionId)
    {
        return mPermissionRecordRepository.GetById(permissionId);
    }

    public virtual Task<PermissionRecord> GetPermissionRecordBySystemNameAsync(string systemName)
    {
        throw new NotImplementedException();
    }

    public virtual async Task InsertPermissionAsync(PermissionRecord permission)
    {
        //await mPermissionRecordRepository.InsertAsync(permission);
    }

    public virtual async Task InsertPermissionActionAsync(PermissionRecord permissionAction)
    {
        //await mPermissionActionRepository.InsertAsync(permissionAction);
    }

    public virtual Task UpdatePermissionAsync(PermissionRecord permission)
    {
        throw new NotImplementedException();
    }
    #endregion
}
