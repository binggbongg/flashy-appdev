using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using FlashyWorkbench.Core.DTOs.Auth;
using FlashyWorkbench.Infrastructure.Integrations.Supabase;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Antiforgery;

namespace FlashyWorkbench.Web.Authentication;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(
        this WebApplication app)
    {
        app.MapPost("/auth/login", LoginAsync)
            .AllowAnonymous();

        app.MapPost("/auth/register", RegisterAsync)
            .AllowAnonymous();

        app.MapPost("/auth/logout", LogoutAsync)
            .RequireAuthorization();
    }

    private static async Task<IResult> LoginAsync(
        HttpContext context,
        SupabaseAuthService authService,
        IAntiforgery antiforgery)
    {
        if (!await antiforgery.IsRequestValidAsync(context))
        {
            return Results.BadRequest(
                "Invalid request.");
        }

        var form = await context.Request.ReadFormAsync();

        var email = form["email"].ToString().Trim();
        var password = form["password"].ToString();

        if (!IsValidEmail(email)
            || string.IsNullOrEmpty(password)
            || password.Length > 1024)
        {
            return Results.LocalRedirect(
                "/login?error=invalid");
        }

        var result = await authService.SignInAsync(
            email,
            password,
            context.RequestAborted);

        if (!result.Succeeded)
        {
            return Results.LocalRedirect(
                "/login?error=failed");
        }

        if (!await CreateSessionAsync(context, result))
        {
            return Results.LocalRedirect(
                "/login?error=failed");
        }

        return Results.LocalRedirect("/");
    }

    private static async Task<IResult> RegisterAsync(
        HttpContext context,
        SupabaseAuthService authService,
        IAntiforgery antiforgery)
    {
        if (!await antiforgery.IsRequestValidAsync(context))
        {
            return Results.BadRequest(
                "Invalid request.");
        }

        var form = await context.Request.ReadFormAsync();

        var email = form["email"].ToString().Trim();
        var password = form["password"].ToString();
        var confirmation =
            form["confirmPassword"].ToString();

        if (!IsValidEmail(email)
            || password.Length < 8
            || password.Length > 1024)
        {
            return Results.LocalRedirect(
                "/register?error=invalid");
        }

        if (password != confirmation)
        {
            return Results.LocalRedirect(
                "/register?error=password");
        }

        var result = await authService.RegisterAsync(
            email,
            password,
            context.RequestAborted);

        if (!result.Succeeded)
        {
            return Results.LocalRedirect(
                "/register?error=failed");
        }

        if (result.RequiresEmailConfirmation)
        {
            return Results.LocalRedirect(
                "/login?registered=confirm");
        }

        return Results.LocalRedirect(
            "/login?registered=true");
    }

    private static async Task<IResult> LogoutAsync(
        HttpContext context,
        IAntiforgery antiforgery)
    {
        if (!await antiforgery.IsRequestValidAsync(context))
        {
            return Results.BadRequest(
                "Invalid request.");
        }

        await context.SignOutAsync(
            CookieAuthenticationDefaults
                .AuthenticationScheme);

        return Results.LocalRedirect("/login");
    }

    private static async Task<bool> CreateSessionAsync(
        HttpContext context,
        AuthResult result)
    {
        if (result.UserId is not Guid userId
            || userId == Guid.Empty
            || string.IsNullOrWhiteSpace(result.Email)
            || result.ExpiresIn <= 0)
        {
            return false;
        }

        var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                userId.ToString()),

            new(
                ClaimTypes.Email,
                result.Email),

            new(
                ClaimTypes.Name,
                result.Email)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults
                .AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        var expiresAt = DateTimeOffset.UtcNow.AddSeconds(
            Math.Min(result.ExpiresIn, 3600));

        await context.SignInAsync(
            CookieAuthenticationDefaults
                .AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = false,
                AllowRefresh = false,
                ExpiresUtc = expiresAt
            });

        return true;
    }

    private static bool IsValidEmail(string email)
    {
        return !string.IsNullOrWhiteSpace(email)
            && email.Length <= 254
            && new EmailAddressAttribute()
                .IsValid(email);
    }
}