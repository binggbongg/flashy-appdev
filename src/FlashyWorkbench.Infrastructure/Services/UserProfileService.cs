using FlashyWorkbench.Core.DTOs.Users;
using FlashyWorkbench.Core.Interfaces;
using FlashyWorkbench.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlashyWorkbench.Infrastructure.Services;

public sealed class UserProfileService
{
    private readonly IDbContextFactory<AppDbContext>
        _dbContextFactory;

    private readonly ICurrentUserService
        _currentUserService;

    public UserProfileService(
        IDbContextFactory<AppDbContext> dbContextFactory,
        ICurrentUserService currentUserService)
    {
        _dbContextFactory = dbContextFactory;
        _currentUserService = currentUserService;
    }

    public async Task<UserProfileDto?> GetMyProfileAsync(
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        return await db.Users
            .AsNoTracking()
            .Where(x => x.Id == userId)
            .Select(x => new UserProfileDto
            {
                Id = x.Id,
                DisplayName = x.DisplayName,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<UserProfileDto> UpdateMyProfileAsync(
        string displayName,
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        displayName = displayName.Trim();

        if (string.IsNullOrWhiteSpace(displayName)
            || displayName.Length > 150)
        {
            throw new ArgumentException(
                "Display name must contain 1 to 150 characters.");
        }

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        var user = await db.Users
            .SingleOrDefaultAsync(
                x => x.Id == userId,
                cancellationToken);

        if (user is null)
        {
            throw new InvalidOperationException(
                "Application user profile was not found.");
        }

        user.DisplayName = displayName;
        user.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return new UserProfileDto
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}