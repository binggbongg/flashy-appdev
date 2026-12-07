using FlashyWorkbench.Core.DTOs.Decks;
using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.Core.Interfaces;
using FlashyWorkbench.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FlashyWorkbench.Infrastructure.Services;

public sealed class DeckService
{
    private readonly IDbContextFactory<AppDbContext>
        _dbContextFactory;

    private readonly ICurrentUserService
        _currentUserService;

    public DeckService(
        IDbContextFactory<AppDbContext> dbContextFactory,
        ICurrentUserService currentUserService)
    {
        _dbContextFactory = dbContextFactory;
        _currentUserService = currentUserService;
    }

    // ============================
    // Retrieve decks
    // ============================

    public async Task<IReadOnlyList<DeckDto>> GetDecksAsync(
        bool archived = false,
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        return await db.Decks
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId
                && x.IsArchived == archived)
            .OrderBy(x => x.Name)
            .Select(x => new DeckDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                IsArchived = x.IsArchived,

                FlashcardCount = x.Flashcards.Count(f =>
                    f.UserId == userId
                    && !f.IsArchived),

                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync(cancellationToken);
    }

    // ============================
    // Create deck
    // ============================

    public async Task<Guid> CreateDeckAsync(
        DeckFormDto form,
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        var (name, description) = ValidateForm(form);

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);
        
        await using var transaction =
            await WorkbenchWriteLock.BeginAsync(
                db,
                userId,
                cancellationToken);

        await EnsureUniqueNameAsync(
            db,
            userId,
            name,
            null,
            cancellationToken);

        var now = DateTime.UtcNow;

        var deck = new Deck
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name,
            Description = description,
            IsArchived = false,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Decks.Add(deck);

        await SaveDeckChangesAsync(
            db,
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);

        return deck.Id;
    }

    // ============================
    // Update deck
    // ============================

    public async Task UpdateDeckAsync(
        Guid deckId,
        DeckFormDto form,
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        var (name, description) = ValidateForm(form);

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        await using var transaction =
            await WorkbenchWriteLock.BeginAsync(
                db,
                userId,
                cancellationToken);

        var deck = await db.Decks
            .SingleOrDefaultAsync(
                x => x.Id == deckId
                     && x.UserId == userId
                     && !x.IsArchived,
                cancellationToken);

        if (deck is null)
        {
            throw new KeyNotFoundException(
                "Active deck was not found.");
        }

        await EnsureUniqueNameAsync(
            db,
            userId,
            name,
            deckId,
            cancellationToken);

        deck.Name = name;
        deck.Description = description;
        deck.UpdatedAt = DateTime.UtcNow;

        await SaveDeckChangesAsync(
            db,
            cancellationToken);
        
        await transaction.CommitAsync(
            cancellationToken);
    }

    // ============================
    // Archive deck
    // ============================

    public Task ArchiveDeckAsync(
        Guid deckId,
        CancellationToken cancellationToken = default)
    {
        return SetArchiveStatusAsync(
            deckId,
            true,
            cancellationToken);
    }

    // ============================
    // Restore deck
    // ============================

    public Task RestoreDeckAsync(
        Guid deckId,
        CancellationToken cancellationToken = default)
    {
        return SetArchiveStatusAsync(
            deckId,
            false,
            cancellationToken);
    }

    // ============================
    // Shared archive operation
    // ============================

    private async Task SetArchiveStatusAsync(
        Guid deckId,
        bool archived,
        CancellationToken cancellationToken)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        await using var transaction =
            await WorkbenchWriteLock.BeginAsync(
                db,
                userId,
                cancellationToken);

        var deck = await db.Decks
            .SingleOrDefaultAsync(
                x => x.Id == deckId
                    && x.UserId == userId,
                cancellationToken);

        if (deck is null)
        {
            throw new KeyNotFoundException(
                "Deck was not found.");
        }

        if (deck.IsArchived == archived)
        {
            return;
        }

        deck.IsArchived = archived;
        deck.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);
    }

    // ============================
    // Validate form input
    // ============================

    private static (string Name, string? Description)
        ValidateForm(DeckFormDto form)
    {
        ArgumentNullException.ThrowIfNull(form);

        var name = form.Name?.Trim()
            ?? string.Empty;

        var description = form.Description?.Trim();

        if (string.IsNullOrWhiteSpace(name)
            || name.Length > 150)
        {
            throw new ArgumentException(
                "Deck name must contain 1 to 150 characters.");
        }

        if (description is not null
            && description.Length > 2000)
        {
            throw new ArgumentException(
                "Description cannot exceed 2000 characters.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            description = null;
        }

        return (name, description);
    }

    // ============================
    // Prevent duplicate deck names
    // ============================

    private static async Task EnsureUniqueNameAsync(
        AppDbContext db,
        Guid userId,
        string name,
        Guid? excludedDeckId,
        CancellationToken cancellationToken)
    {
        var query = db.Decks
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId
                && x.Name == name);

        if (excludedDeckId.HasValue)
        {
            query = query.Where(
                x => x.Id != excludedDeckId.Value);
        }

        if (await query.AnyAsync(cancellationToken))
        {
            throw new InvalidOperationException(
                "A deck with this name already exists. " +
                "Check your active and archived decks.");
        }
    }

    // ============================
    // Save with duplicate protection
    // ============================

    private static async Task SaveDeckChangesAsync(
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
                "The deck could not be saved because " +
                "a unique value is already in use.",
                ex);
        }
    }
}