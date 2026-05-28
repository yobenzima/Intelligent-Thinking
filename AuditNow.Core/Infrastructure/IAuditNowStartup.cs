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
/// Represents object for the configuring services and middleware on application startup
/// </summary>
public partial interface IAuditNowStartup
{
    /// <summary>
    /// Configure services
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application.</param>
    void ConfigureServices(IServiceCollection services, IConfiguration configuration);
    /// <summary>
    /// Configure the using of the addes middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    void Configure(IApplicationBuilder application);
    /// <summary>
    /// Gets the order of this startup implementation
    /// </summary>
    int Order { get; }
}
