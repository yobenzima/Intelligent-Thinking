using System;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AuditNow.Web;

/// <summary>
/// JavaScript Functionality Wrapped in a .NET Class<br />
/// Register this Class as Scoped DI Service and then Inject into Blazor Pages/Components
/// </summary>
public class JSInterOp
{
    public JSInterOp(IJSRuntime jsRuntime)
    {
        JSRuntime = jsRuntime;
        JSInProcessRuntime = jsRuntime as IJSInProcessRuntime;
    }

    public IJSRuntime JSRuntime { get; }
    public IJSInProcessRuntime? JSInProcessRuntime { get; }

    public async ValueTask SetTitle(string? title)
    {
        await JSRuntime.InvokeVoidAsync("setTitle", title ?? String.Empty);
    }

    public async ValueTask Alert(string message)
    {
        await JSRuntime.InvokeVoidAsync("jsAlert", message);
    }

    public async ValueTask<string?> Prompt(string message, string? defaultValue)
    {
        if(defaultValue is not null)
            return await JSRuntime.InvokeAsync<string?>("jsPromptWithDefaultValue", message, defaultValue);
        else
            return await JSRuntime.InvokeAsync<string?>("jsPrompt", message);
    }

    public async ValueTask PrintElement(string rootElementId)
    {
        await JSRuntime.InvokeVoidAsync("printElementById", rootElementId);
    }
    public async ValueTask PrintElement(ElementReference rootElement)
    {
        await JSRuntime.InvokeVoidAsync("printElement", rootElement);
    }

    public async ValueTask ShowModal(ElementReference modalElement)
    {
        await JSRuntime.InvokeVoidAsync("showModal", modalElement);
    }
    public async ValueTask HideModal(ElementReference modalElement)
    {
        await JSRuntime.InvokeVoidAsync("hideModal", modalElement);
    }

    public async ValueTask ShowCollapse(ElementReference collapseElement)
    {
        await JSRuntime.InvokeVoidAsync("showCollapse", collapseElement);
    }
    public async ValueTask HideCollapse(ElementReference collapseElement)
    {
        await JSRuntime.InvokeVoidAsync("hideCollapse", collapseElement);
    }
    public async ValueTask ToggleCollapse(ElementReference collapseElement)
    {
        await JSRuntime.InvokeVoidAsync("toggleCollapse", collapseElement);
    }

    public async ValueTask ShowCollapse(string collapseElementId)
    {
        await JSRuntime.InvokeVoidAsync("showCollapseById", collapseElementId);
    }
    public async ValueTask HideCollapse(string collapseElementId)
    {
        await JSRuntime.InvokeVoidAsync("hideCollapseById", collapseElementId);
    }
    public async ValueTask ToggleCollapse(string collapseElementId)
    {
        await JSRuntime.InvokeVoidAsync("toggleCollapseById", collapseElementId);
    }

    public async ValueTask InitializePendingTooltips()
    {
        await JSRuntime.InvokeVoidAsync("initializePendingTooltips");
    }

    public async ValueTask InitializeTooltip(ElementReference tooltipElement)
    {
        await JSRuntime.InvokeVoidAsync("initializeTooltip", tooltipElement);
    }

    public async ValueTask InitializeTooltip(string tooltipElementId)
    {
        await JSRuntime.InvokeVoidAsync("initializeTooltipById", tooltipElementId);
    }

    public async ValueTask ShowPopover(ElementReference popoverElement)
    {
        await JSRuntime.InvokeVoidAsync("showPopover", popoverElement);
    }
    public async ValueTask HidePopover(ElementReference popoverElement)
    {
        await JSRuntime.InvokeVoidAsync("hidePopover", popoverElement);
    }
    public async ValueTask TogglePopover(ElementReference popoverElement)
    {
        await JSRuntime.InvokeVoidAsync("togglePopover", popoverElement);
    }

    public async ValueTask ShowPopover(string popoverElementId)
    {
        await JSRuntime.InvokeVoidAsync("showPopoverById", popoverElementId);
    }
    public async ValueTask HidePopover(string popoverElementId)
    {
        await JSRuntime.InvokeVoidAsync("hidePopoverById", popoverElementId);
    }
    public async ValueTask TogglePopover(string popoverElementId)
    {
        await JSRuntime.InvokeVoidAsync("togglePopoverById", popoverElementId);
    }

    public async ValueTask MakeMasonry()
    {
        await JSRuntime.InvokeVoidAsync("makeMasonry");
    }

    #region Local Storage

    public async ValueTask<string?> GetLocalStorage(string key)
    {
        return await JSRuntime.InvokeAsync<string?>("getLocalStorage", key);
    }

    public async ValueTask SetLocalStorage(string key, string value)
    {
        await JSRuntime.InvokeVoidAsync("setLocalStorage", key, value);
    }

    public async ValueTask RemoveLocalStorage(string key)
    {
        await JSRuntime.InvokeVoidAsync("removeLocalStorage", key);
    }

    public async ValueTask ClearLocalStorage()
    {
        await JSRuntime.InvokeVoidAsync("clearLocalStorage");
    }

    #endregion

    #region Session Storage

    public async ValueTask<string?> GetSessionStorage(string key)
    {
        return await JSRuntime.InvokeAsync<string?>("getSessionStorage", key);
    }

    public async ValueTask SetSessionStorage(string key, string value)
    {
        await JSRuntime.InvokeVoidAsync("setSessionStorage", key, value);
    }

    public async ValueTask RemoveSessionStorage(string key)
    {
        await JSRuntime.InvokeVoidAsync("removeSessionStorage", key);
    }

    public async ValueTask ClearSessionStorage()
    {
        await JSRuntime.InvokeVoidAsync("clearSessionStorage");
    }

    #endregion

    #region Cookies

    public async ValueTask<string> SetCookie(string key, string value, bool onlyHTTPS = true, SameSiteOption sameSiteOption = SameSiteOption.Strict, DateTime? expiryTS = null, string? domain = null)
    {
        if(!Enum.IsDefined(sameSiteOption))
            throw new ArgumentException("Invalid sameSite Option!", nameof(sameSiteOption));

        double? tExpires = null;
        if(expiryTS.HasValue)
        {
            DateTime tExpiryTS = expiryTS.Value;
            DateTime tUtcNow = DateTime.UtcNow;
            TimeSpan tUtcSpan = tExpiryTS.Subtract(tUtcNow);
            tExpires = tUtcSpan.TotalDays;
        }

        return await JSRuntime.InvokeAsync<string>("Cookies.set", key, value, new { secure = onlyHTTPS, sameSite = sameSiteOption.ToString(), expires = tExpires, path = "/", domain = domain });
    }

    public async ValueTask<string> GetCookie(string key)
    {
        return await JSRuntime.InvokeAsync<string>("Cookies.get", key);
    }

    #endregion

    public enum SameSiteOption
    {
        None,
        Lax,
        Strict,
    }
}
