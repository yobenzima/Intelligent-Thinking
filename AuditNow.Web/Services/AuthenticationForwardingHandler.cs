using System.Net.Http.Headers;

using Microsoft.AspNetCore.Authentication;

namespace AuditNow.Web.Services;

public sealed class AuthenticationForwardingHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor mHttpContextAccessor;
    private readonly ILogger<AuthenticationForwardingHandler> mLogger;

    public AuthenticationForwardingHandler(
        IHttpContextAccessor httpContextAccessor,
        ILogger<AuthenticationForwardingHandler> logger)
    {
        mHttpContextAccessor = httpContextAccessor;
        mLogger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Headers.Authorization is null)
        {
            var httpContext = mHttpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                mLogger.LogDebug("No HttpContext available while forwarding authentication.");
            }
            else if (httpContext.User.Identity?.IsAuthenticated == true)
            {
                var accessToken = await httpContext.GetTokenAsync("access_token").ConfigureAwait(false)
                    ?? httpContext.User.FindFirst("access-token")?.Value
                    ?? httpContext.User.FindFirst("access_token")?.Value;

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                }
            }
        }

        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }
}