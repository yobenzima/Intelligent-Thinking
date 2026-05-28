using AuditNow.Core;
using AuditNow.Core.Caching;
using AuditNow.Core.Configuration;
using AuditNow.Core.Domain.Models.Branches;
using AuditNow.Core.Events;
using AuditNow.Core.Infrastructure;
using AuditNow.Data;
using AuditNow.Services.Configuration;
using AuditNow.Services.Events;
using AuditNow.Services.Installation;
using AuditNow.Services.Plugins;
using AuditNow.Web.Framework.Mvc.Routing;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AuditNow.Web.Framework.Infrastructure;

/// <summary>
/// Represents the registering services on application startup
/// </summary>
public partial class AuditNowStartup : IAuditNowStartup
{
    /// <summary>
    /// Gets order of this startup configuration implementation
    /// </summary>
    public int Order => 2000;
    /// <summary>
    /// Configure the using of added middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public void Configure(IApplicationBuilder application)
    {
    }
    /// <summary>
    /// Add and configure any of the middleware
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // File provider
        services.AddScoped<IAxiosFileProvider, AuditNowFileProvider>();
        // Web helper
        services.AddScoped<IWebHelper, WebHelper>();
        // Action context accessor
        services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

        // Event Publisher
        services.AddScoped<IEventPublisher, EventPublisher>();

        services.AddTransient(typeof(IConcurrentCollection<>), typeof(ConcurrentTrie<>));
        // Caching
        services.AddSingleton<ICacheKeyManager, CacheKeyManager>();
        services.AddScoped<IShortTermCacheManager, PerRequestCacheManager>();
        var tAppSettings = Singleton<AppSettings>.Instance;
        var tDistributedCacheConfig = tAppSettings.Get<DistributedCacheConfig>();
        if(tDistributedCacheConfig.Enabled)
        {
            services.AddDistributedMemoryCache();
        }
        else
        {
            services.AddSingleton<IStaticCacheManager, MemoryCacheManager>();
        }

        //services.AddScoped<IBranchContext, WebBranchContext>();
        //// Branch Service
        //services.AddTransient<IBranchService, BranchService>();
        // PluginService
        services.AddScoped<IPluginService, PluginService>();

        //installation service
        services.AddScoped<IInstallationService, InstallationService>();

        // Register the Lazy resolver for .Net IoC
        //var useAutofac = tAppSettings.Get<CommonConfig>().UseAutofac;
        services.AddScoped(typeof(Lazy<>), typeof(LazyInstance<>));

        services.AddSingleton<IRoutePublisher, RoutePublisher>();

        // Register all settings
        var tTypeFinder = Singleton<ITypeFinder>.Instance;
        var tSettings = tTypeFinder.FindClassesOfType(typeof(ISettings), false).ToList();
               
        foreach(var tSetting in tSettings)
        {
            services.AddScoped(tSetting, serviceProvider =>
            {
                // Register all for branch
                var tBranchId = DataSettingsManager.IsDatabaseInstalled()
                    ? serviceProvider.GetRequiredService<IBranchContext>().GetCurrentBranch()?.Id ?? 0 : 0;

                return serviceProvider.GetRequiredService<ISettingService>().LoadSettingAsync(tSetting, tBranchId).Result;
            });
        }
        services.AddScoped<ISettingService, SettingService>();
    }
}
