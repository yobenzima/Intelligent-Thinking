using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AuditNow.Services.API.Middleware;

public class AuthorizationLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthorizationLoggingMiddleware> _logger;

    public AuthorizationLoggingMiddleware(RequestDelegate next, ILogger<AuthorizationLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        var authorizeData = endpoint?.Metadata.GetMetadata<AuthorizeAttribute>();
        
        if (authorizeData != null)
        {
            _logger.LogInformation("Authorization required for {Path}", context.Request.Path);
            _logger.LogInformation("User authenticated: {IsAuth}", context.User.Identity?.IsAuthenticated);
            
            if (context.User.Identity?.IsAuthenticated == true)
            {
                _logger.LogInformation("User: {User}", context.User.Identity.Name);
                _logger.LogInformation("Required roles: {Roles}", authorizeData.Roles);
                _logger.LogInformation("User roles: {UserRoles}", 
                    string.Join(", ", context.User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value)));
            }
            else
            {
                _logger.LogWarning("User not authenticated for {Path}", context.Request.Path);
            }
        }

        await _next(context);
    }
}