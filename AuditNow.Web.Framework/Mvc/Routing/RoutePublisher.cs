using AuditNow.Core.Infrastructure;

using Microsoft.AspNetCore.Routing;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework.Mvc.Routing;
/// <summary>
/// Represents implementation of route publisher
/// </summary>
public partial class RoutePublisher : IRoutePublisher
{
    #region Fields
    protected readonly ITypeFinder mTypeFinder;
    #endregion

    #region Ctor
    public RoutePublisher(ITypeFinder typeFinder)
    {
        mTypeFinder = typeFinder;
    }
    #endregion

    #region Methods
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        // Find all route providers provided by other assemblies
        var tRouteProviders = mTypeFinder.FindClassesOfType<IRouteProvider>();

        // Create and sort instances of route providers
        var tInstances = tRouteProviders
            .Select(routeProvider => (IRouteProvider)Activator.CreateInstance(routeProvider))
            .OrderByDescending(routeProvider => routeProvider?.Priority)
            .ToList();

        // Register all routes
        foreach (var tRouteProvider in tInstances)
            tRouteProvider?.RegisterRoutes(endpointRouteBuilder);
    }
    #endregion
}
