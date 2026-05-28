using AuditNow.Core;
using AuditNow.Core.Data;
using AuditNow.Data;

using Microsoft.AspNetCore.Http;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Installation;

/// <summary>
/// Represents middleware that checks whether database is installed and redirects to installation URL in otherwise
/// </summary>
public partial class InstallUrlMiddleware
{
    #region Fields
    protected readonly RequestDelegate mNext;
    #endregion

    #region Ctor
    public InstallUrlMiddleware(RequestDelegate next)
    {
        mNext = next;
    }
    #endregion

    #region Methods
    /// <summary>
    /// Invoke middleware actions
    /// </summary>
    /// <param name="context">HTTP context</param>
    /// <param name="webHelper">Web helper</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task Invoke(HttpContext context, IWebHelper webHelper)
    {
        if(!DataSettingsManager.IsDatabaseInstalled())
        {
            // Redirect to installation URL
            var tInstallUrl = $"{webHelper.GetBranchLocation()}{AxiosInstallationDefaults.InstallPath}";

            if(!webHelper.GetThisPageUrl(false).StartsWith(tInstallUrl, StringComparison.InvariantCultureIgnoreCase))
            {
                // Redirect to installation URL
                context.Response.Redirect(tInstallUrl);
                return;
            }
        }

        // Call the next middleware
        await mNext(context);
    }
    #endregion)
}
