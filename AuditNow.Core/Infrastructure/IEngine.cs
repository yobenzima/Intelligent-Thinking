using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Infrastructure;
/// <summary>
/// Classes implementing this interface can serve as a portal for the various services composing the AuditNow.engine.
/// For example editors, modules and others. In the engine's initialization process, this class is used to load all.
/// </summary>
public partial interface IEngine
{
    /// <summary>
    /// Add and configure services
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application.</param>
    void ConfigureServices(IServiceCollection services, IConfiguration configuration);  
    /// <summary>
    /// Configure the HTTP request pipeline.
    /// </summary>
    /// <param name="application">Builder for the configuring an applications's request pipeline.</param>
    void ConfigureRequestPipeline(IApplicationBuilder application);
    /// <summary>
    /// Resolve dependency
    /// </summary>
    /// <typeparam name="T">Type of resolved service</typeparam>
    /// <param name="scope">Scope</param>
    /// <returns></returns>
    T Resolve<T>(IServiceScope scope = null) where T : class;
    /// <summary>
    /// Resolve dependency
    /// </summary>
    /// <param name="type">Type of resolved service</param>
    /// <param name="scope">Scope</param>
    /// <returns></returns>
    object Resolve(Type type, IServiceScope scope = null);
    /// <summary>
    /// Resolve all dependencies
    /// </summary>
    /// <typeparam name="T">Type of resloved services</typeparam>
    /// <returns>Collection of resolved services</returns>
    IEnumerable<T> ResolveAll<T>();
    /// <summary>
    /// Resolve unregistered service
    /// </summary>
    /// <param name="type">Type of service</param>
    /// <returns>Resolved service</returns>
    object ResolveUnregistered(Type type);
}
