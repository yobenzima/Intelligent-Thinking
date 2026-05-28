using AuditNow.Core.Infrastructure;
using AuditNow.Web.Framework.Infrastructure.Extensions;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework.Infrastructure;
/// <summary>
/// Represents object for the configuring MVC on application startup
/// </summary>
public partial class AuditNowMvcStartup : IAuditNowStartup
{
    /// <summary>
    /// Gets order of this startup configuration implementation
    /// </summary>
    public int Order => 1000;
    /// <summary>
    /// Configure the using of added middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public void Configure(IApplicationBuilder application)
    {
    }
    
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Add MVC services
        services.AddAxiosMvc();

        services.AddWebEncoders();
    }
}

