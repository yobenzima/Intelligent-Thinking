using AutoMapper;
using Microsoft.Extensions.Logging;

using AuditNow.Core.Exceptions;
using AuditNow.Core.Infrastructure.AutoMapper;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Infrastructure;

public partial class AuditNowEngine : IEngine
{
    #region Utility Methods
    /// <summary>
    /// Get IServiceProvider
    /// </summary>
    /// <param name="scope"></param>
    /// <returns></returns>
    protected virtual IServiceProvider GetServiceProvider(IServiceScope scope = null)
    {
        if(scope == null)
        {
            var tAccessor = ServiceProvider?.GetService<IHttpContextAccessor>();
            var tContext = tAccessor?.HttpContext;
            return tContext?.RequestServices ?? ServiceProvider;
        }
        return scope.ServiceProvider;
    }
    /// <summary>
    /// Run startup tasks
    /// </summary>
    /// <param name="scope"></param>
    protected virtual void RunStartupTasks()
    {
        //First find startup tasks provided by other assemblies
        var tTypeFinder = Singleton<ITypeFinder>.Instance;
        // These are assemblies or classes that implement IStartupTask
        var tStartupTasks = tTypeFinder.FindClassesOfType<IStartupTask>();

        /* 
         * Create and sort instances of startup tasks.
         * We start up tasks based on their order even for not installed plugins
         * otherwise DbContext initilizers will not run and plugin installation will fail.
         */
        var tInstances = tStartupTasks
            .Select(startupTask => (IStartupTask)Activator.CreateInstance(startupTask))
            .Where(startupTask => startupTask is not null)
            .OrderBy(startupTask => startupTask?.Order);

        //Execute tasks
        foreach(var tTask in tInstances)
            tTask?.Execute();
    }
    /// <summary>
    /// Add AutoMapper
    /// </summary>
    protected virtual void AddAutomapper()
    {
        //First mapper coinfiguration provided by other assemblies
        var tTypeFinder = Singleton<ITypeFinder>.Instance;
        // These are assemblies or classes that implement IOrderedMapperProfile
        var tMapperConfigurations = tTypeFinder.FindClassesOfType<IOrderedMapperProfile>();

        var tInstances = tMapperConfigurations
            .Select(mapperConfig =>
            {
                var tInstance = Activator.CreateInstance(mapperConfig);
                return tInstance as IOrderedMapperProfile;
            })
            .Where(mapperConfig => mapperConfig is not null)
            .OrderBy(mapperConfig => mapperConfig!.Order);

        //Create mapper configuration
        var tMapperConfig = new MapperConfiguration(cfg =>
        {
            foreach(var tInstance in tInstances)
                cfg.AddProfile(tInstance?.GetType());
        }, new LoggerFactory());

        //Initialize (register) AutoMapper
        AutoMapperConfiguration.Init(tMapperConfig);
    }
    /// <summary>
    /// Get assembly by name
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    /// <returns></returns>
    protected virtual Assembly? CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
    {
        var tAssemblyFullName = args.Name;
        //Try to load assembly from already loaded assemblies
        var tAssembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.FullName == tAssemblyFullName);
        if(tAssembly is not null)
            return tAssembly;

        // Get the assembly from type finder
        var tTypeFinder = Singleton<ITypeFinder>.Instance;
        return tTypeFinder?.GetAssemblyByName(tAssemblyFullName);
    }
    #endregion

    #region Methods
    /// <summary>
    /// Configure HTTP request pipeline
    /// </summary>
    /// <param name="application"></param>
    public void ConfigureRequestPipeline(IApplicationBuilder application)
    {
        ServiceProvider = application.ApplicationServices;

        // Find startup configuration provided by other assemblies
        var tTypeFinder = Singleton<ITypeFinder>.Instance;
        var tStartupConfigurations = tTypeFinder.FindClassesOfType<IAuditNowStartup>();

        // Create and sort instances of startup configurations
        var tInstances = tStartupConfigurations
            .Select(tStartup => (IAuditNowStartup)Activator.CreateInstance(tStartup))
            .Where(tStartup => tStartup is not null)
            .OrderBy(tStartup => tStartup?.Order);

        // Configure request pipeline
        foreach(var tInstance in tInstances)
            tInstance?.Configure(application);
    }
    /// <summary>
    /// Add and configure services
    /// </summary>
    /// <param name="services">Collection os service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public virtual void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register engine implementation (itself i.e. this)
        services.AddSingleton<IEngine>(this);

        // Find startup configuration provided by other assemblies
        var tTypeFinder = Singleton<ITypeFinder>.Instance;
        var tStartupConfigurations = tTypeFinder.FindClassesOfType<IAuditNowStartup>();

        // Create and sort instances of startup configurations
        var tInstances = tStartupConfigurations
            .Select(tStartup => (IAuditNowStartup?)Activator.CreateInstance(tStartup))
            .Where(tStartup => tStartup != null)
            .OrderBy(tStartup => tStartup?.Order);

        // Configure services
        foreach(var tInstance in tInstances)
            tInstance?.ConfigureServices(services, configuration);

        services.AddSingleton(services);

        // Register mapper configuration
        AddAutomapper();

        // Run startup tasks
        RunStartupTasks();

        // Register and resolve dependencies here, otherwise, the plugins will throw an exception when rendering views
        AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;
    }
    /// <summary>
    /// Resolve dependency
    /// </summary>
    /// <typeparam name="T">Type of resolved service</typeparam>
    /// <param name="scope">Scope</param>
    /// <returns>Resolved service</returns>
    public virtual T Resolve<T>(IServiceScope scope = null) where T : class
    {
        return (T)Resolve(typeof(T), scope);
    }
    /// <summary>
    /// Resolve dependency
    /// </summary>
    /// <param name="type">Type of resolved service</param>
    /// <param name="scope">Scope</param>
    /// <returns>Resolved service</returns>
    public virtual object Resolve(Type type, IServiceScope scope = null)
    {
        return GetServiceProvider(scope)?.GetService(type);
    }
    /// <summary>
    /// Resolve dependencies
    /// </summary>
    /// <typeparam name="T">Type of resolved services</typeparam>
    /// <returns>Collection of resolved services</returns>
    public virtual IEnumerable<T> ResolveAll<T>()
    {
        return (IEnumerable<T>)GetServiceProvider().GetServices(typeof(T));
    }
    /// <summary>
    /// Resolve unregistered service
    /// </summary>
    /// <param name="type">Type of service</param>
    /// <returns>Resolved service</returns>
    public virtual object ResolveUnregistered(Type type)
    {
        Exception tInnerException = null;
        foreach(var tConstructor in type.GetConstructors())

            try
            {
                var tParameters = tConstructor.GetParameters().Select(parameter =>
                {
                    var tService = Resolve(parameter.ParameterType) ?? throw new AuditNowException($"Unknown dependency {parameter.ParameterType.Name}");
                    return tService;
                });
                // All is good, return the tInstance
                return Activator.CreateInstance(type, tParameters.ToArray());
            }
            catch(Exception ex)
            {
                tInnerException = ex;
            }

        throw new AuditNowException($"No constructor available for type {type.Name}", tInnerException);

    }
    #endregion

    #region Properties
    /// <summary>
    /// Service provider
    /// </summary>
    public virtual IServiceProvider ServiceProvider { get; protected set; }
    #endregion
}
