using AuditNow.Core.Data;
using AuditNow.Core.Infrastructure;
using AuditNow.Data;
using AuditNow.Data.Migrations;
using AuditNow.Services.Installation;
using AuditNow.Services.Logging;
using AuditNow.Services.Plugins;
using AuditNow.Web.Framework.Mvc.Routing;

using Microsoft.AspNetCore.Builder;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework.Infrastructure.Extensions;

public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Configure the HTTP request pipeline.
    /// </summary>
    /// <param name="application">Builder for the configuring an applications's request pipeline.</param>
    public static void ConfigureRequestPipeline(this IApplicationBuilder application)
    {
        EngineContext.Current.ConfigureRequestPipeline(application);
    }

    public static async Task StartEngineAsync(this IApplicationBuilder application)
    {
        var tEngine = EngineContext.Current;

        // Further actions performed after the engine has been created and the database has been initialized
        if(DataSettingsManager.IsDatabaseInstalled())
        {
            // Log the start of the application
            //await tEngine.Resolve<ILogger>().InformationAsync("Application has started...");

            // Update and install plugins
            var tPluginService = tEngine.Resolve<IPluginService>();
            await tEngine.Resolve<IPluginService>().InstallPluginsAsync();
            await tEngine.Resolve<IPluginService>().UpdatePluginsAsync();

            var tMigrationManager = tEngine.Resolve<IMigrationManager>();
            var tAssembly = Assembly.GetAssembly(typeof(ApplicationBuilderExtensions));
            tMigrationManager.ApplyUpMigrations(tAssembly!, MigrationProcessType.Update);
            tAssembly = Assembly.GetAssembly(typeof(IMigrationManager));
            tMigrationManager.ApplyUpMigrations(tAssembly!, MigrationProcessType.Update);
        }
    }

    /// <summary>
    /// Configure middleware checking whether database is installed
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public static void UseInstallUrl(this IApplicationBuilder application)
    {
        application.UseMiddleware<InstallUrlMiddleware>();
    }

    /// <summary>
    /// Configure Endpoints routing
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public static void UseAxiosEndpoints(this IApplicationBuilder application)
    {
        //Execute the endpoint selected by the routing middleware
        application.UseEndpoints(endpoints =>
        {
            //register all routes
            EngineContext.Current.Resolve<IRoutePublisher>().RegisterRoutes(endpoints);
        });
    }
}
