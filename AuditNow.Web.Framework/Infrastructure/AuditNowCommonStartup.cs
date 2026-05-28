using AuditNow.Core.Infrastructure;
using AuditNow.Web.Framework.Infrastructure.Extensions;
using AuditNow.Web.Framework.Mvc.Routing;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework.Infrastructure;

public partial class AuditNowCommonStartup : IAuditNowStartup
{
    /// <summary>
    /// Gets order of this startup configuration implementation
    /// </summary>
    public int Order => 100;
    /// <summary>
    /// Configure the using of added middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public void Configure(IApplicationBuilder application)
    {
        application.UseInstallUrl();
    }
    /// <summary>
    /// Add and configure any of the middleware
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        //add options feature
        services.AddOptions();
    }
}
