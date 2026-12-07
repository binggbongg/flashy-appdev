using System.Data;
using FlashyWorkbench.Core.DTOs.Tags;
using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.Core.Interfaces;
using FlashyWorkbench.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FlashyWorkbench.Infrastructure.Services;

public sealed class TagService
{
    private readonly IDbContextFactory<AppDbContext>
        _dbContextFactory;

    private readonly ICurrentUserService
        _currentUserService;

    public TagService(
        IDbContextFactory<AppDbContext> dbContextFactory,
        ICurrentUserService currentUserService)
    {
        _dbContextFactory = dbContextFactory;
        _currentUserService = currentUserService;
    }

    // ============================
    // Retrieve tags
    // ============================

    public async Task<IReadOnlyList<TagDto>> GetTagsAsync(
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        return await db.Tags
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Name)
            .Select(x => new TagDto
            {
                Id = x.Id,
                Name = x.Name,

                FlashcardCount = x.FlashcardTags.Count(
                    ft => ft.UserId == userId),

                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    // ============================
    // Create tag
    // ============================

    public async Task<Guid> CreateTagAsync(
        TagFormDto form,
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        var name = ValidateName(form);

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        await EnsureUniqueNameAsync(
            db,
            userId,
            name,
            null,
            cancellationToken);

        var tag = new Tag
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name,
            CreatedAt = DateTime.UtcNow
        };

        db.Tags.Add(tag);

        await SaveChangesAsync(
            db,
            cancellationToken);

        return tag.Id;
    }

    // ============================
    // Rename tag
    // ============================

    public async Task RenameTagAsync(
        Guid tagId,
        TagFormDto form,
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        var name = ValidateName(form);

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var tag = await db.Tags
            .SingleOrDefaultAsync(
                x => x.Id == tagId
                     && x.UserId == userId,
                cancellationToken);

        if (tag is null)
        {
            throw new KeyNotFoundException(
                "Tag was not found.");
        }

        if (tag.Name == name)
        {
            return;
        }

        await EnsureUniqueNameAsync(
            db,
            userId,
            name,
            tagId,
            cancellationToken);

        tag.Name = name;

        await IncrementAffectedCardVersionsAsync(
            db,
            userId,
            tagId,
            cancellationToken);

        await SaveChangesAsync(
            db,
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);
    }

    // ============================
    // Delete tag
    // ============================

    public async Task DeleteTagAsync(
        Guid tagId,
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var tag = await db.Tags
            .SingleOrDefaultAsync(
                x => x.Id == tagId
                     && x.UserId == userId,
                cancellationToken);

        if (tag is null)
        {
            throw new KeyNotFoundException(
                "Tag was not found.");
        }

        await IncrementAffectedCardVersionsAsync(
            db,
            userId,
            tagId,
            cancellationToken);

        // Existing cascade configuration removes
        // junction records, not flashcards.

        db.Tags.Remove(tag);

        await SaveChangesAsync(
            db,
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);
    }

    // ============================
    // Update affected card versions
    // ============================

    private static async Task
        IncrementAffectedCardVersionsAsync(
            AppDbContext db,
            Guid userId,
            Guid tagId,
            CancellationToken cancellationToken)
    {
        var cards = await db.Flashcards
            .Where(x =>
                x.UserId == userId
                && x.FlashcardTags.Any(ft =>
                    ft.UserId == userId
                    && ft.TagId == tagId))
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;

        foreach (var card in cards)
        {
            card.ContentVersion++;
            card.UpdatedAt = now;
        }
    }

    // ============================
    // Validate name
    // ============================

    private static string ValidateName(TagFormDto form)
    {
        ArgumentNullException.ThrowIfNull(form);

        var name = form.Name?.Trim()
            ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name)
            || name.Length > 100)
        {
            throw new ArgumentException(
                "Tag name must contain 1 to 100 characters.");
        }

        return name;
    }

    // ============================
    // Prevent duplicate names
    // ============================

    private static async Task EnsureUniqueNameAsync(
        AppDbContext db,
        Guid userId,
        string name,
        Guid? excludedTagId,
        CancellationToken cancellationToken)
    {
        var query = db.Tags
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId
                && x.Name == name);

        if (excludedTagId.HasValue)
        {
            query = query.Where(
                x => x.Id != excludedTagId.Value);
        }

        if (await query.AnyAsync(cancellationToken))
        {
            throw new InvalidOperationException(
                "A tag with this name already exists.");
        }
    }

    private static async Task SaveChangesAsync(
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(
                cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg
                  && pg.SqlState ==
                      PostgresErrorCodes.UniqueViolation)
        {
            throw new InvalidOperationException(
                "A tag with this name already exists.",
                ex);
        }
    }
}