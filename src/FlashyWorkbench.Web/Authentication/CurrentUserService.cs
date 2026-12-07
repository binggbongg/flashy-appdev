using System.Security.Claims;
using FlashyWorkbench.Core.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;

namespace FlashyWorkbench.Web.Authentication;

public sealed class CurrentUserService
    : ICurrentUserService
{
    private readonly AuthenticationStateProvider
        _authenticationStateProvider;

    public CurrentUserService(
        AuthenticationStateProvider authenticationStateProvider)
    {
        _authenticationStateProvider =
            authenticationStateProvider;
    }

    public async Task<Guid> GetRequiredUserIdAsync()
    {
        var authenticationState =
            await _authenticationStateProvider
                .GetAuthenticationStateAsync();

        var principal = authenticationState.User;

        if (principal.Identity?.IsAuthenticated != true)
        {
            throw new UnauthorizedAccessException(
                "Authentication is required.");
        }

        var userIdValue = principal.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdValue, out var userId)
            || userId == Guid.Empty)
        {
            throw new UnauthorizedAccessException(
                "Invalid authenticated user.");
        }

        var expiresAtValue = principal.FindFirst(
            SessionClaims.ExpiresAt)?.Value;

        if (!long.TryParse(
                expiresAtValue, out var expiresAt)
            || expiresAt <=
                DateTimeOffset.UtcNow.ToUnixTimeSeconds())
        {
            throw new UnauthorizedAccessException(
                "Your session has expired. Please sign in again.");
        }

        return userId;
    }
}