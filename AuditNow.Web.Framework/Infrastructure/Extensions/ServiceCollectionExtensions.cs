using AuditNow.Core.Infrastructure;
using AuditNow.Core;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuditNow.Core.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using FluentValidation;
using AuditNow.Services.Security;
using AuditNow.Services.Configuration;
using System.Reflection;

namespace AuditNow.Web.Framework.Infrastructure.Extensions;
/// <summary>
/// Represents extensions of IServiceCollection
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Add AuditNow.services
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <returns>Collection of service descriptors</returns>
    public static void ConfigureApplicationSettings(this IServiceCollection services, WebApplicationBuilder builder)
    {
        //create default file provider
        CommonHelper.DefaultFileProvider = new AuditNowFileProvider(builder.Environment);

        //register type finder
        var typeFinder = new WebAppTypeFinder();
        Singleton<ITypeFinder>.Instance = typeFinder;
        services.AddSingleton<ITypeFinder>(typeFinder);

        //add configuration parameters
        var tConfigurations = typeFinder
            .FindClassesOfType<IConfig>()
            .Select(tConfigType => Activator.CreateInstance(tConfigType) as IConfig)
            .ToList();

        foreach(var tConfig in tConfigurations)
            builder.Configuration.GetSection($"Configuration:{tConfig?.Name}").Bind(tConfig, options => options.BindNonPublicProperties = true);

        var appSettings = AppSettingsHelper.SaveAppSettings(tConfigurations!, CommonHelper.DefaultFileProvider, false);
        services.AddSingleton(appSettings);
    }

    public static void AddSettings(this IServiceCollection services)
    {
        //First find startup tasks provided by other assemblies
        var tTypeFinder = Singleton<ITypeFinder>.Instance;
        // These are assemblies or classes that implement IStartupTask
        var tSettings = tTypeFinder.FindClassesOfType<ISettings>();

        /* 
         * Create and sort instances of startup tasks.
         * We start up tasks based on their order even for not installed plugins
         * otherwise DbContext initilizers will not run and plugin installation will fail.
         */
        var tInstances = tSettings
            .Select(settings => (ISettings)Activator.CreateInstance(settings))
            .Where(settings => settings is not null);

        services.AddSingleton(tInstances);

    }

    /// <summary>
    /// Add services to the application and configure service provider
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="builder">A builder for web applications and services</param>
    public static void ConfigureApplicationServices(this IServiceCollection services,
        WebApplicationBuilder builder)
    {
        //add accessor to HttpContext
        services.AddHttpContextAccessor();

        //create engine and configure service provider
        var engine = EngineContext.Create();
        engine.ConfigureServices(services, builder.Configuration);
    }

    /// <summary>
    /// Register HttpContextAccessor
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    public static void AddHttpContextAccessor(this IServiceCollection services)
    {
        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
    }

    public static IMvcBuilder AddAxiosMvc(this IServiceCollection services)
    {
        var tMvcBuilder = services.AddControllersWithViews();

        // Register FluentValidation

       

        // Add available validators
        var tAssemblies = tMvcBuilder.PartManager.ApplicationParts
            .OfType<AssemblyPart>()
            .Where(part => part.Name.StartsWith("AuditNow.", StringComparison.CurrentCultureIgnoreCase))
            .Select(part => part.Assembly);
        services.AddValidatorsFromAssemblies(tAssemblies);

        return tMvcBuilder;
    }

    public static void RegisterSecurityService(this IServiceCollection serviceCollection)
    {
        //serviceCollection.AddScoped<IPermissionService, PermissionService>();
        //serviceCollection.AddScoped<IPermissionProvider, PermissionProvider>();
    }
}
