using Microsoft.AspNetCore.Routing;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework.Mvc.Routing;
/// <summary>
/// Represents route publisher
/// </summary>
public partial interface IRoutePublisher
{
    /// <summary>
    /// Register routes
    /// </summary>
    /// <param name="endpointRouteBuilder">Route builder</param>
    void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder);
}
