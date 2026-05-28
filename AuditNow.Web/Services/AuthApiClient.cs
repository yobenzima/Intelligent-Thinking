using System.Net.Http.Json;
using System.Text.Json;

using AuditNow.CrossCutting.Identity.Models;
using AuditNow.CrossCutting.Identity.Models.ViewModels;

namespace AuditNow.Web.Services;

public sealed class AuthApiClient
{
    private static readonly JsonSerializerOptions sJsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient mHttpClient;

    public AuthApiClient(HttpClient httpClient)
    {
        mHttpClient = httpClient;
    }

    public async Task<ApiAuthResponse> LoginAsync(LoginViewModel loginModel, CancellationToken cancellationToken = default)
    {
        using var response = await mHttpClient.PostAsJsonAsync("/api/useraccount/login", loginModel, sJsonOptions, cancellationToken)
            .ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw await CreateApiExceptionAsync(response, "Login", cancellationToken).ConfigureAwait(false);
        }

        var payload = await response.Content.ReadFromJsonAsync<ApiAuthResponse>(sJsonOptions, cancellationToken).ConfigureAwait(false);

        if (string.IsNullOrWhiteSpace(payload?.AccessToken))
        {
            throw new InvalidOperationException("Login succeeded but no access token was returned.");
        }

        return payload;
    }

    public async Task RegisterAsync(RegisterViewModel model, CancellationToken cancellationToken = default)
    {
        using var response = await mHttpClient.PostAsJsonAsync("/api/useraccount/register", model, sJsonOptions, cancellationToken)
            .ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw await CreateApiExceptionAsync(response, "Registration", cancellationToken).ConfigureAwait(false);
        }
    }

    public async Task ReregisterAsync(ReregisterViewModel model, CancellationToken cancellationToken = default)
    {
        using var response = await mHttpClient.PostAsJsonAsync("/api/useraccount/reregistration", model, sJsonOptions, cancellationToken)
            .ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw await CreateApiExceptionAsync(response, "Re-registration", cancellationToken).ConfigureAwait(false);
        }
    }

    public async Task ConfirmRegistrationAsync(ConfirmRegistrationViewModel model, CancellationToken cancellationToken = default)
    {
        using var response = await mHttpClient.PostAsJsonAsync("/api/useraccount/confirmregistration", model, sJsonOptions, cancellationToken)
            .ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw await CreateApiExceptionAsync(response, "Confirmation", cancellationToken).ConfigureAwait(false);
        }
    }

    public async Task ResendConfirmationEmailAsync(ResendConfirmationEmailViewModel model, CancellationToken cancellationToken = default)
    {
        using var response = await mHttpClient.PostAsJsonAsync("/api/useraccount/resendconfirmationemail", model, sJsonOptions, cancellationToken)
            .ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw await CreateApiExceptionAsync(response, "Resend confirmation", cancellationToken).ConfigureAwait(false);
        }
    }

    private static async Task<Exception> CreateApiExceptionAsync(HttpResponseMessage response, string operation, CancellationToken cancellationToken)
    {
        var detail = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var message = TryExtractValidationMessage(detail) ?? detail;
        return new InvalidOperationException($"{operation} failed ({(int)response.StatusCode}): {message}");
    }

    private static string? TryExtractValidationMessage(string? detail)
    {
        if (string.IsNullOrWhiteSpace(detail))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(detail);
            if (document.RootElement.TryGetProperty("errors", out var errorsElement) &&
                errorsElement.ValueKind == JsonValueKind.Object &&
                errorsElement.TryGetProperty("Messages", out var messagesElement) &&
                messagesElement.ValueKind == JsonValueKind.Array)
            {
                var messages = messagesElement
                    .EnumerateArray()
                    .Select(static element => element.GetString())
                    .Where(static message => !string.IsNullOrWhiteSpace(message));

                var combined = string.Join(" ", messages!);
                if (!string.IsNullOrWhiteSpace(combined))
                {
                    return combined;
                }
            }

            if (document.RootElement.TryGetProperty("message", out var messageElement))
            {
                return messageElement.GetString();
            }
        }
        catch (JsonException)
        {
        }

        return detail;
    }
}
