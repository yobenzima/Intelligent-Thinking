using AuditNow.Core;
using AuditNow.Core.Domain.Models.UserGroup;

public interface IGroupService
{
    /// <summary>
    ///     Gets a value indicating whether groupUser is in a certain groupUser group
    /// </summary>
    /// <param name="groupUser">GroupUser</param>
    /// <param name="groupUserSystemName">GroupUser group system name</param>
    /// <param name="onlyActiveGroupUsers">A value indicating whether we should look only in active groupUser groups</param>
    /// <param name="isSystem">A value indicating whether we should look only in system groups</param>
    /// <returns>Result</returns>
    Task<bool> IsInUserGroup(GroupUser groupUser,
        string groupUserSystemName,
        bool onlyActiveGroupUsers = true,
        bool? isSystem = null);

    /// <summary>
    ///     Gets a value indicating whether groupUser is staff
    /// </summary>
    /// <param name="groupUser">GroupUser</param>
    /// <returns>Result</returns>
    Task<bool> IsStaff(GroupUser groupUser);

    /// <summary>
    ///     Gets a value indicating whether groupUser is administrator
    /// </summary>
    /// <param name="groupUser">GroupUser</param>
    /// <returns>Result</returns>
    Task<bool> IsAdmin(GroupUser groupUser);

    /// <summary>
    ///     Gets a value indicating whether groupUser is sales manager
    /// </summary>
    /// <param name="groupUser">GroupUser</param>
    /// <returns>Result</returns>
    Task<bool> IsSalesManager(GroupUser groupUser);

    /// <summary>
    ///     Gets a value indicating whether groupUser is vendor
    /// </summary>
    /// <param name="groupUser">GroupUser</param>
    /// <returns>Result</returns>
    Task<bool> IsVendor(GroupUser groupUser);

    /// <summary>
    ///     Gets a value indicating whether groupUser is owner sub-account
    /// </summary>
    /// <param name="groupUser">GroupUser</param>
    /// <returns>Result</returns>
    Task<bool> IsOwner(GroupUser groupUser);

    /// <summary>
    ///     Gets a value indicating whether groupUser is guest
    /// </summary>
    /// <param name="groupUser">GroupUser</param>
    /// <returns>Result</returns>
    Task<bool> IsGuest(GroupUser groupUser);

    /// <summary>
    ///     Gets a value indicating whether groupUser is registered
    /// </summary>
    /// <param name="groupUser">GroupUser</param>
    /// <returns>Result</returns>
    Task<bool> IsRegistered(GroupUser groupUser);


    /// <summary>
    ///     Inserts a groupUser group
    /// </summary>
    /// <param name="groupUser">GroupUser group</param>
    Task InsertCustomerGroup(GroupUser groupUser);

    /// <summary>
    ///     Updates the groupUser group
    /// </summary>
    /// <param name="groupUser">GroupUser group</param>
    Task UpdateCustomerGroup(GroupUser groupUser);

    /// <summary>
    ///     Delete a groupUser group
    /// </summary>
    /// <param name="groupUser">GroupUser group</param>
    Task DeleteCustomerGroup(GroupUser groupUser);

    /// <summary>
    ///     Gets a groupUser group
    /// </summary>
    /// <param name="groupUserId">GroupUser group identifier</param>
    /// <returns>GroupUser group</returns>
    Task<GroupUser> GetCustomerGroupById(string groupUserId);

    /// <summary>
    ///     Gets a groupUser group
    /// </summary>
    /// <param name="systemName">GroupUser group system name</param>
    /// <returns>GroupUser group</returns>
    Task<GroupUser> GetCustomerGroupBySystemName(string systemName);

    /// <summary>
    ///     Gets all groupUser groups
    /// </summary>
    /// <param name="ids">Group id's </param>
    /// <returns>GroupUser groups</returns>
    Task<IList<GroupUser>> GetAllByIds(string[] ids);

    /// <summary>
    ///     Gets all groupUser groups
    /// </summary>
    /// <returns>GroupUser groups</returns>
    Task<IPagedList<GroupUser>> GetAllGroupUsers(string name = "", int pageIndex = 0,
        int pageSize = int.MaxValue, bool showHidden = false);
}