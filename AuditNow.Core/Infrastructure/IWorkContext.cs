using Axios.Core.Domain;

namespace Axios.Core.Infrastructure;

/// <summary>
///     Work context - get current information about current user/branch
/// </summary>
public interface IWorkContext
{
    /// <summary>
    ///     Gets the current user
    /// </summary>
    User CurrentUser { get; }

    /// <summary>
    ///     Gets or sets the current branch
    /// </summary>
    Branch CurrentBranch { get; }
}

public interface IWorkContextSetter
{
    /// <summary>
    ///     Set the current user by Middleware
    /// </summary>
    /// <returns></returns>
    Task<User> SetCurrentUser();

    /// <summary>
    ///     Set the current user
    /// </summary>
    /// <returns></returns>
    Task<User> SetCurrentUser(User user);
}