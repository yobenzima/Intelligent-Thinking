using AuditNow.Core;
using AuditNow.Core.Domain.Models.Branches;
using AuditNow.Core.GuardClauses;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web.Framework;
/// <summary>
/// Represents a web helper
/// </summary>
public partial class WebHelper : IWebHelper
{
    #region Fields
    protected readonly IActionContextAccessor mActionContextAccessor;
    protected readonly IHostApplicationLifetime mHostApplicationLifetime;
    protected readonly IHttpContextAccessor mHttpContextAccessor;
    protected readonly IUrlHelperFactory mUrlHelperFactory;
    protected readonly Lazy<IBranchContext> mBranchContext;
    #endregion

    #region Ctor
    public WebHelper(
        IActionContextAccessor actionContextAccessor,
        IHostApplicationLifetime hostApplicationLifetime,
        IHttpContextAccessor httpContextAccessor,
        IUrlHelperFactory urlHelperFactory,        
        Lazy<IBranchContext> branchContext)
    {
        mActionContextAccessor = actionContextAccessor;
        mHostApplicationLifetime = hostApplicationLifetime;
        mHttpContextAccessor = httpContextAccessor;
        mUrlHelperFactory = urlHelperFactory;
        mBranchContext = branchContext;
    }
    #endregion

    #region Utilities
    /// <summary>
    /// Check whether current HTTP request is available
    /// </summary>
    /// <returns>True if available; otherwise false</returns>
    protected virtual bool IsRequestAvailable()
    {
        if(mHttpContextAccessor?.HttpContext == null)
            return false;

        try
        {
            if(mHttpContextAccessor.HttpContext?.Request == null)
                return false;
        }
        catch
        {
            return false;
        }

        return true;
    }
    /// <summary>
    /// Is IP address specified
    /// </summary>
    /// <param name="address">IP address</param>
    /// <returns>Result</returns>
    protected virtual bool IsIpAddressSet(IPAddress address)
    {
        var tResult = address != null && address.ToString() != IPAddress.IPv6Loopback.ToString();
        return tResult;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets a value that indicates whether the client is being redirected to a new location
    /// </summary>
    public bool IsRequestBeingRedirected
    {
        get
        {
            // Get the response object from the current HTTP context
            var tResponse = mHttpContextAccessor.HttpContext.Response;
            //ASP.NET 4 style - return response.IsRequestBeingRedirected;
            int[] tRedirectStatusCodes = new int[] { StatusCodes.Status301MovedPermanently, StatusCodes.Status302Found };

            // True if the response contains 301 or 302 status code
            return tRedirectStatusCodes.Contains(tResponse.StatusCode);
        }
    }
    /// <summary>
    /// Gets or sets a value that indicates whether the client is being redirected to a new location using POST
    /// </summary>
    public bool IsPostBeingDone { get; set; }
    #endregion

    #region Methods
    /// <summary>
    /// Gets branch host location
    /// </summary>
    /// <param name="useSsl">Whether to get SSL secured URL</param>
    /// <returns>Branch host location</returns>
    public virtual string GetBranchHost(bool useSsl)
    {
        if(!IsRequestAvailable())
            return string.Empty;
        // Try to get the host header from the request HttpContext HOST header
        var tHostHeader = mHttpContextAccessor.HttpContext?.Request.Headers[HeaderNames.Host];

        if(string.IsNullOrEmpty(tHostHeader))
            return string.Empty;

        // Add the scheme to the URL
        var tBranchHost = $"{(useSsl ? Uri.UriSchemeHttps : Uri.UriSchemeHttp)}{Uri.SchemeDelimiter}{tHostHeader?.FirstOrDefault()}";

        // Ensure the URL ends with a slash
        tBranchHost = $"{tBranchHost.TrimEnd('/')}/";

        return tBranchHost;
    }
    /// <summary>
    /// Gets branch location
    /// </summary>
    /// <param name="useSsl">Whether to get SSL secured URL; pass null to determine automatically</param>
    /// <returns>Branch location</returns>
    public virtual string GetBranchLocation(bool? useSsl = null)
    {
        var tBranchLocation = string.Empty;

        // Get the branch host
        var tBranchHost = GetBranchHost(useSsl ?? IsCurrentConnectionSecured());
        if(!string.IsNullOrEmpty(tBranchHost))
            tBranchLocation = IsRequestAvailable() ? $"{tBranchHost.TrimEnd('/')}{mHttpContextAccessor.HttpContext?.Request.PathBase}" : tBranchHost;

        //If host is empty (it is possible only when HttpContext is not available), use URL of a branch entity configured in admin area
        if(string.IsNullOrEmpty(tBranchHost))
            tBranchLocation = mBranchContext.Value.GetCurrentBranch()?.Url ?? throw new Exception("Current branch cannot be loaded!");

        // Ensure the URL ends with a slash
        tBranchLocation = $"{tBranchLocation.TrimEnd('/')}/";

        return tBranchLocation;
    }
    /// <summary>
    /// Get IP address from HTTP context
    /// </summary>
    /// <returns>String of IP address</returns>
    public virtual string GetCurrentIpAddress()
    {
        if(!IsRequestAvailable() || mHttpContextAccessor.HttpContext!.Connection.RemoteIpAddress is not { } tRemoteIp)
            return string.Empty; 
        
        return tRemoteIp.Equals(IPAddress.IPv6Loopback) ? IPAddress.Loopback.ToString() : tRemoteIp.ToString();
    }
    /// <summary>
    /// Get the protocol for the current request
    /// </summary>
    /// <returns>Https or Http</returns>
    public virtual string GetCurrentRequestProtocol()
    {
        if(!IsRequestAvailable())
            return string.Empty;

        return mHttpContextAccessor.HttpContext.Request.IsHttps ? Uri.UriSchemeHttps : Uri.UriSchemeHttp;
    }
    /// <summary>
    /// Get the raw path and full query of request
    /// </summary>
    /// <param name="request">HTTP request</param>
    /// <returns>Raw URL</returns>
    public virtual string GetRawUrl(HttpRequest request)
    {
        //First try to get the raw target from request feature
        //Note: value has not been UrlDecoded
        var tRawUrl = request.HttpContext.Features.Get<IHttpRequestFeature>()?.RawTarget;

        //If not possible,compose the raw URL manually
        if(string.IsNullOrEmpty(tRawUrl))
            tRawUrl = $"{request.PathBase}{request.Path}{request.QueryString}";

        return tRawUrl;
    }
    /// <summary>
    /// Gets this page URL
    /// </summary>
    /// <param name="includeQueryString">Value indicating whether to include query strings</param>
    /// <param name="useSsl">Value indicating whether to get SSL secured page URL. Pass null to determine automatically</param>
    /// <returns>Page URL</returns>
    public virtual string GetThisPageUrl(bool includeQueryString, bool? useSsl)
    {
        return GetThisPageUrl(includeQueryString, useSsl, false);
    }
    /// <summary>
    /// Gets this page URL
    /// </summary>
    /// <param name="includeQueryString">Value indicating whether to include query strings</param>
    /// <param name="useSsl">Value indicating whether to get SSL secured page URL. Pass null to determine automatically</param>
    /// <param name="lowercaseUrl">Value indicating whether to lowercase URL</param>
    /// <returns>Page URL</returns>
    public string GetThisPageUrl(bool includeQueryString, bool? useSsl = null, bool lowercaseUrl = false)
    {
        if(!IsRequestAvailable())
            return string.Empty;

        // Get the branch location
        var tBranchLocation = GetBranchLocation(useSsl ?? IsCurrentConnectionSecured());

        // Get the URL of the current page
        var tPageUrl = $"{tBranchLocation.TrimEnd('/')}{mHttpContextAccessor?.HttpContext?.Request.Path}";

        // Add query string if needed
        if(includeQueryString)
            tPageUrl = $"{tPageUrl}{mHttpContextAccessor?.HttpContext?.Request.QueryString}";

        // Change to lowercase if needed
        if(lowercaseUrl)
            tPageUrl = tPageUrl.ToLowerInvariant();

        return tPageUrl;
    }
    /// <summary>
    /// Get URL referrer if exists
    /// </summary>
    /// <returns>URL referrer</returns>
    public virtual string GetUrlReferrer()
    {
        if(!IsRequestAvailable())
            return string.Empty;

        //URL referrer is null in some case (for example, in IE 8)
        return mHttpContextAccessor.HttpContext.Request.Headers[HeaderNames.Referer];
    }
    /// <summary>
    /// Gets whether the request is made with AJAX 
    /// </summary>
    /// <param name="request">HTTP request</param>
    /// <returns>Result</returns>
    public virtual bool IsAjaxRequest(HttpRequest request)
    {
        Guard.Against.Null(request, nameof(request), "Request cannot be null!");

        if(request.Headers is null)
            return false;

        return request.Headers.XRequestedWith == "XMLHttpRequest";
    }
    /// <summary>
    /// Gets a value indicating whether current connection is secured
    /// </summary>
    /// <returns>True if it's secured, otherwise false</returns>
    public virtual bool IsCurrentConnectionSecured()
    {
        if(!IsRequestAvailable())
            return false;

        // Is secure connection if the request is made with HTTPS
        return mHttpContextAccessor.HttpContext.Request.IsHttps;
    }
    /// <summary>
    /// Check whether the request is local or not
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public virtual bool IsLocalRequest(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        // Check if the request is local or not by comparing the local and remote IP addresses
        return request.HttpContext.Connection.LocalIpAddress != null || request.HttpContext.Connection.RemoteIpAddress.Equals(request.HttpContext.Connection.LocalIpAddress); ;
    }
    /// <summary>
    /// Returns true if the requested resource is one of the typical resources that needn't be processed by the cms engine.
    /// </summary>
    /// <returns>True if the request targets a static resource file.</returns>
    public virtual bool IsStaticResource()
    {
        if(!IsRequestAvailable())
            return false;

        // Get the request path
        var tPath = mHttpContextAccessor.HttpContext.Request.Path;

        // A little workaround. FileExtensionContentTypeProvider contains most of static file extensions. So we can use it
        // Source: https://github.com/dotnet/aspnetcore/blob/main/src/Middleware/StaticFiles/src/FileExtensionContentTypeProvider.cs
        // (Original source (archived): https://github.com/aspnet/StaticFiles/blob/dev/src/Microsoft.AspNetCore.StaticFiles/FileExtensionContentTypeProvider.cs

        var tContentTypeProvider = new FileExtensionContentTypeProvider();

        // If it can return content type, then it's a static file. Discard the result.
        return tContentTypeProvider.TryGetContentType(tPath, out var _);
    }
    /// <summary>
    /// Modify query string of the URL
    /// </summary>
    /// <param name="url">Url to modify</param>
    /// <param name="key">Query parameter key to add</param>
    /// <param name="values">Query parameter values to add</param>
    /// <returns>New URL with passed query parameter</returns>
    public virtual string ModifyQueryString(string url, string key, params string[] values)
    {
        if(string.IsNullOrEmpty(url))
            return string.Empty;

        if(string.IsNullOrEmpty(key))
            return url;

        var tUrlHelper = mUrlHelperFactory.GetUrlHelper(mActionContextAccessor.ActionContext);
        var tIsLocalUrl = tUrlHelper.IsLocalUrl(url);
        var tUriStr = url;
        if(tIsLocalUrl)
        {
            var tPathBase = mHttpContextAccessor.HttpContext.Request.PathBase;
            tUriStr = $"{GetBranchLocation().TrimEnd('/')}{(url.StartsWith(tPathBase) ? url.Replace(tPathBase, "") : url)}";
        }

        var tUri = new Uri(tUriStr, UriKind.Absolute);
        var tQueryParameters = QueryHelpers.ParseQuery(tUri.Query);
        // Add the new query parameter
        tQueryParameters[key] = string.Join(", ", values);

        // Add the first value of each query parameter
        var tQueryBuilder = new QueryBuilder(tQueryParameters
                       .ToDictionary(parameter => parameter.Key, parameter => parameter.Value.FirstOrDefault()?.ToString() ?? string.Empty));

        // Create the new URL with passed query parameter
        url = $"{(tIsLocalUrl ? tUri.LocalPath : tUri.GetLeftPart(UriPartial.Path))}{tQueryBuilder.ToQueryString()}{tUri.Fragment}";
        return url;
    }
    /// <summary>
    /// Gets query string value by name
    /// </summary>
    /// <typeparam name="T">Returned value type</typeparam>
    /// <param name="name">Query parameter name</param>
    /// <returns>Query string value</returns>
    public virtual T QueryString<T>(string name)
    {
        if(!IsRequestAvailable())
            return default;

        if(StringValues.IsNullOrEmpty(mHttpContextAccessor.HttpContext.Request.Query[name]))
            return default;

        return CommonHelper.To<T>(mHttpContextAccessor.HttpContext.Request.Query[name].ToString());
    }
    /// <summary>
    /// Remove query parameter from the URL
    /// </summary>
    /// <param name="url">Url to modify</param>
    /// <param name="key">Query parameter key to remove</param>
    /// <param name="value">Query parameter value to remove; pass null to remove all query parameters with the specified key</param>
    /// <returns>New URL without passed query parameter</returns>
    public virtual string RemoveQueryString(string url, string key, string value = null)
    {
        if(string.IsNullOrEmpty(url))
            return string.Empty;

        if(string.IsNullOrEmpty(key))
            return url;

        // Use the URL helper to help build the URL
        var tUrlHelper = mUrlHelperFactory.GetUrlHelper(mActionContextAccessor.ActionContext);
        var tIsLocalUrl = tUrlHelper.IsLocalUrl(url);
        var tUri = new Uri(tIsLocalUrl ? $"{GetBranchLocation().TrimEnd('/')}{url}" : url, UriKind.Absolute);

        // Parse the query parameters
        var tQueryParameters = QueryHelpers.ParseQuery(tUri.Query)
            .SelectMany(parameter => parameter.Value, (parameter, queryValue) => new KeyValuePair<string, string>(parameter.Key, parameter.Value))
            .ToList();

        if(!string.IsNullOrEmpty(value))
            // Remove the query parameter with the specified key and value
            tQueryParameters.RemoveAll(parameter => parameter.Key.Equals(key, StringComparison.InvariantCultureIgnoreCase) && parameter.Value.Equals(value, StringComparison.InvariantCultureIgnoreCase));
        else
            // Remove all query parameters with the specified key
            tQueryParameters.RemoveAll(parameter => parameter.Key.Equals(key, StringComparison.InvariantCultureIgnoreCase));

        // Create the new URL without the passed query parameter
        var tQueryBuilder = new QueryBuilder(tQueryParameters);
        url = $"{(tIsLocalUrl ? tUri.LocalPath : tUri.GetLeftPart(UriPartial.Path))}{tQueryBuilder.ToQueryString()}{tUri.Fragment}";

        return url;
    }
    /// <summary>
    /// Restart application domain
    /// </summary>
    public virtual void RestartAppDomain()
    {
        mHostApplicationLifetime.StopApplication();
    }
    #endregion
}
