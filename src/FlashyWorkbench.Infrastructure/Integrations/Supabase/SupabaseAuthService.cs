using System.Net.Http.Json;
using System.Text.Json;
using FlashyWorkbench.Core.DTOs.Auth;

namespace FlashyWorkbench.Infrastructure.Integrations.Supabase;

public sealed class SupabaseAuthService
{
    private readonly HttpClient _httpClient;

    public SupabaseAuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AuthResult> SignInAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        return await SendAuthRequestAsync(
            "auth/v1/token?grant_type=password",
            email,
            password,
            false,
            cancellationToken);
    }

    public async Task<AuthResult> RegisterAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        return await SendAuthRequestAsync(
            "auth/v1/signup",
            email,
            password,
            true,
            cancellationToken);
    }

    private async Task<AuthResult> SendAuthRequestAsync(
        string endpoint,
        string email,
        string password,
        bool isRegistration,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response =
                await _httpClient.PostAsJsonAsync(
                    endpoint,
                    new
                    {
                        email,
                        password
                    },
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return new AuthResult
                {
                    Succeeded = false,
                    ErrorMessage = isRegistration
                        ? "Registration could not be completed."
                        : "Unable to sign in. Check your credentials and email confirmation."
                };
            }

            using var document = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync(
                    cancellationToken));

            var root = document.RootElement;

            var hasAccessToken =
                root.TryGetProperty(
                    "access_token", out var accessToken)
                && accessToken.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(
                    accessToken.GetString());

            if (isRegistration && !hasAccessToken)
            {
                return new AuthResult
                {
                    Succeeded = true,
                    RequiresEmailConfirmation = true
                };
            }

            if (!hasAccessToken
                || !root.TryGetProperty("user", out var user)
                || !user.TryGetProperty("id", out var id)
                || !Guid.TryParse(id.GetString(), out var userId)
                || !root.TryGetProperty(
                    "expires_in", out var expiry)
                || !expiry.TryGetInt32(out var expiresIn)
                || expiresIn <= 0)
            {
                return new AuthResult
                {
                    Succeeded = false,
                    ErrorMessage = "Invalid authentication response."
                };
            }

            var authenticatedEmail =
                user.TryGetProperty("email", out var emailValue)
                    ? emailValue.GetString()
                    : null;

            return new AuthResult
            {
                Succeeded = true,
                UserId = userId,
                Email = authenticatedEmail,
                ExpiresIn = expiresIn
            };
        }
        catch (HttpRequestException)
        {
            return Unavailable();
        }
        catch (JsonException)
        {
            return Unavailable();
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            return Unavailable();
        }
    }

    private static AuthResult Unavailable()
    {
        return new AuthResult
        {
            Succeeded = false,
            ErrorMessage =
                "The authentication service is currently unavailable."
        };
    }
}