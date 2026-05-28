using System.Net.Http.Json;
using System.Text.Json;

using AuditNow.CrossCutting.Identity.Models.ViewModels.Navigation;

namespace AuditNow.Web.Services;

public sealed class UserContextApiClient
{
    private static readonly JsonSerializerOptions sJsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient mHttpClient;
    public UserContextApiClient(HttpClient httpClient)
    {
        mHttpClient = httpClient;
    }

    public async Task<IReadOnlyList<MenuItemDto>> GetMenuTreeAsync(CancellationToken cancellationToken = default)
    {
        using var response = await mHttpClient.GetAsync("/api/usercontext", cancellationToken).ConfigureAwait(false);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
            response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            return [];
        }

        if (!response.IsSuccessStatusCode)
        {
            var detail = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            throw new HttpRequestException($"Failed to fetch user context ({(int)response.StatusCode}): {detail}");
        }

        var payload = await response.Content.ReadFromJsonAsync<UserContextDto>(sJsonOptions, cancellationToken).ConfigureAwait(false);
        return payload?.Menus ?? [];
    }
}
