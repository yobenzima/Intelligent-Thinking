using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Domain.Models.Branches;
/// <summary>
/// Branch context
/// </summary>
public partial interface IBranchContext
{
    /// <summary>
    /// Get the current branch
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<Branch> GetCurrentBranchAsync();
    /// <summary>
    /// Get the current branch
    /// </summary>
    /// <returns>Current branch</returns>
    Branch GetCurrentBranch();
    /// <summary>
    /// Get the active branch scope configuration
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<int> GetActiveBranchScopeConfigurationAsync();
}
