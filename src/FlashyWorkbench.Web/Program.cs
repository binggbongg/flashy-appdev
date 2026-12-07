using FlashyWorkbench.Web.Components;
using FlashyWorkbench.Web.Authentication;
using FlashyWorkbench.Infrastructure.Persistence;
using FlashyWorkbench.Infrastructure.Integrations.Supabase;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using FlashyWorkbench.Core.Interfaces;
using FlashyWorkbench.Infrastructure.Services;
using FlashyWorkbench.Core.Interfaces.Synchronization;
using FlashyWorkbench.Core.Services.Synchronization;
using FlashyWorkbench.Infrastructure.Integrations.Common;

var builder = WebApplication.CreateBuilder(args);

// Database configuration ----

var connectionString =
    builder.Configuration.GetConnectionString(
        "DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string is not configured.");
}

builder.Services.AddDbContextFactory<AppDbContext>(
    options =>
    {
        options.UseNpgsql(
            connectionString,
            npgsql =>
            {
                npgsql.MigrationsHistoryTable(
                    "__EFMigrationsHistory",
                    "flashy");
            });
    });

// Supabase Auth configuration ----

var supabaseUrl =
    builder.Configuration["Supabase:Url"];

var supabaseKey =
    builder.Configuration["Supabase:PublishableKey"];

if (!Uri.TryCreate(
        supabaseUrl,
        UriKind.Absolute,
        out var supabaseUri)
    || supabaseUri.Scheme != Uri.UriSchemeHttps
    || string.IsNullOrWhiteSpace(supabaseKey))
{
    throw new InvalidOperationException(
        "Supabase Auth configuration is missing or invalid.");
}

builder.Services.AddHttpClient<SupabaseAuthService>(
    client =>
    {
        client.BaseAddress = new Uri(
            supabaseUri.AbsoluteUri.TrimEnd('/') + "/");

        client.DefaultRequestHeaders.Add(
            "apikey", supabaseKey);

        client.Timeout = TimeSpan.FromSeconds(30);
    });

// Authentication ----

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";

        options.Cookie.Name =
            "__Host-FlashyWorkbench.Auth";

        options.Cookie.Path = "/";
        options.Cookie.HttpOnly = true;

        options.Cookie.SecurePolicy =
            CookieSecurePolicy.Always;

        options.Cookie.SameSite =
            SameSiteMode.Lax;

        options.ExpireTimeSpan =
            TimeSpan.FromHours(1);

        options.SlidingExpiration = false;
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Application user services ----

builder.Services.AddScoped<
    ICurrentUserService,
    CurrentUserService>();

builder.Services.AddScoped<UserProfileService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<DeckService>();
builder.Services.AddScoped<FlashcardService>();
builder.Services.AddScoped<TagService>();
builder.Services.AddScoped<FlashcardBulkService>();

// Synchronization services ----

builder.Services.AddSingleton<ContentSnapshotService>();

builder.Services.AddSingleton<
    ISyncComparisonService,
    SyncComparisonService>();

builder.Services.AddScoped<
    ISyncSnapshotReader,
    SyncSnapshotReader>();

builder.Services.AddScoped<SyncEvaluationService>();

// Blazor services ----

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Middleware ----

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error",
        createScopeForErrors: true);

    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// Authentication HTTP endpoints
app.MapAuthEndpoints();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapGet("/health", () =>
    Results.Ok(new
    {
        status = "healthy"
    }))
    .AllowAnonymous();

app.Run();