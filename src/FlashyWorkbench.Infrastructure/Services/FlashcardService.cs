using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.Core.Interfaces;
using FlashyWorkbench.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlashyWorkbench.Infrastructure.Services;

public sealed class FlashcardService
{
    private readonly IDbContextFactory<AppDbContext>
        _dbContextFactory;

    private readonly ICurrentUserService
        _currentUserService;

    public FlashcardService(
        IDbContextFactory<AppDbContext> dbContextFactory,
        ICurrentUserService currentUserService)
    {
        _dbContextFactory = dbContextFactory;
        _currentUserService = currentUserService;
    }

    // ============================
    // Retrieve flashcards
    // ============================

    public async Task<IReadOnlyList<FlashcardDto>>
        GetFlashcardsAsync(
            bool archived = false,
            CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        var query = db.Flashcards
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId
                && x.IsArchived == archived);

        if (!archived)
        {
            query = query.Where(
                x => !x.Deck.IsArchived);
        }

        return await query
            .OrderByDescending(x => x.UpdatedAt)
            .ThenBy(x => x.Id)
            .Select(x => new FlashcardDto
            {
                Id = x.Id,
                DeckId = x.DeckId,
                DeckName = x.Deck.Name,
                IsDeckArchived = x.Deck.IsArchived,

                Question = x.Question,
                Answer = x.Answer,
                Explanation = x.Explanation,

                ContentVersion = x.ContentVersion,
                IsArchived = x.IsArchived,

                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync(cancellationToken);
    }

    // ============================
    // Create flashcard
    // ============================

    public async Task<Guid> CreateFlashcardAsync(
        FlashcardFormDto form,
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        var content = ValidateForm(form);

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        await EnsureActiveDeckAsync(
            db,
            userId,
            content.DeckId,
            cancellationToken);

        var now = DateTime.UtcNow;

        var flashcard = new Flashcard
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            DeckId = content.DeckId,

            Question = content.Question,
            Answer = content.Answer,
            Explanation = content.Explanation,

            ContentVersion = 1,
            IsArchived = false,

            CreatedAt = now,
            UpdatedAt = now
        };

        db.Flashcards.Add(flashcard);

        await db.SaveChangesAsync(cancellationToken);

        return flashcard.Id;
    }

    // ============================
    // Update flashcard
    // ============================

    public async Task UpdateFlashcardAsync(
        Guid flashcardId,
        FlashcardFormDto form,
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        var content = ValidateForm(form);

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        var flashcard = await db.Flashcards
            .SingleOrDefaultAsync(
                x => x.Id == flashcardId
                     && x.UserId == userId
                     && !x.IsArchived
                     && !x.Deck.IsArchived,
                cancellationToken);

        if (flashcard is null)
        {
            throw new KeyNotFoundException(
                "Active flashcard was not found.");
        }

        EnsureExpectedVersion(
            flashcard,
            form.ExpectedContentVersion);

        await EnsureActiveDeckAsync(
            db,
            userId,
            content.DeckId,
            cancellationToken);

        // Do not create a new version if nothing changed.

        var hasChanges =
            flashcard.DeckId != content.DeckId
            || flashcard.Question != content.Question
            || flashcard.Answer != content.Answer
            || flashcard.Explanation != content.Explanation;

        if (!hasChanges)
        {
            return;
        }

        flashcard.DeckId = content.DeckId;
        flashcard.Question = content.Question;
        flashcard.Answer = content.Answer;
        flashcard.Explanation = content.Explanation;

        flashcard.ContentVersion++;
        flashcard.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
    }

    // ============================
    // Archive flashcard
    // ============================

    public Task ArchiveFlashcardAsync(
        Guid flashcardId,
        long expectedContentVersion,
        CancellationToken cancellationToken = default)
    {
        return SetArchiveStatusAsync(
            flashcardId,
            expectedContentVersion,
            true,
            cancellationToken);
    }

    // ============================
    // Restore flashcard
    // ============================

    public Task RestoreFlashcardAsync(
        Guid flashcardId,
        long expectedContentVersion,
        CancellationToken cancellationToken = default)
    {
        return SetArchiveStatusAsync(
            flashcardId,
            expectedContentVersion,
            false,
            cancellationToken);
    }

    // ============================
    // Shared archive operation
    // ============================

    private async Task SetArchiveStatusAsync(
        Guid flashcardId,
        long expectedContentVersion,
        bool archived,
        CancellationToken cancellationToken)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        var flashcard = await db.Flashcards
            .SingleOrDefaultAsync(
                x => x.Id == flashcardId
                     && x.UserId == userId,
                cancellationToken);

        if (flashcard is null)
        {
            throw new KeyNotFoundException(
                "Flashcard was not found.");
        }

        EnsureExpectedVersion(
            flashcard,
            expectedContentVersion);

        if (flashcard.IsArchived == archived)
        {
            return;
        }

        await EnsureActiveDeckAsync(
            db,
            userId,
            flashcard.DeckId,
            cancellationToken);

        flashcard.IsArchived = archived;
        flashcard.ContentVersion++;
        flashcard.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
    }

    // ============================
    // Validate flashcard input
    // ============================

    private static (
        Guid DeckId,
        string Question,
        string Answer,
        string? Explanation)
        ValidateForm(FlashcardFormDto form)
    {
        ArgumentNullException.ThrowIfNull(form);

        if (form.DeckId is not Guid deckId
            || deckId == Guid.Empty)
        {
            throw new ArgumentException(
                "Select a valid deck.");
        }

        var question = form.Question ?? string.Empty;
        var answer = form.Answer ?? string.Empty;
        var explanation = form.Explanation;

        if (string.IsNullOrWhiteSpace(question)
            || question.Length > 10000)
        {
            throw new ArgumentException(
                "Question must contain 1 to 10,000 characters.");
        }

        if (string.IsNullOrWhiteSpace(answer)
            || answer.Length > 10000)
        {
            throw new ArgumentException(
                "Answer must contain 1 to 10,000 characters.");
        }

        if (explanation is not null
            && explanation.Length > 20000)
        {
            throw new ArgumentException(
                "Explanation cannot exceed 20,000 characters.");
        }

        if (string.IsNullOrWhiteSpace(explanation))
        {
            explanation = null;
        }

        return (
            deckId,
            question,
            answer,
            explanation);
    }

    // ============================
    // Validate deck ownership
    // ============================

    private static async Task EnsureActiveDeckAsync(
        AppDbContext db,
        Guid userId,
        Guid deckId,
        CancellationToken cancellationToken)
    {
        var exists = await db.Decks
            .AnyAsync(
                x => x.Id == deckId
                     && x.UserId == userId
                     && !x.IsArchived,
                cancellationToken);

        if (!exists)
        {
            throw new ArgumentException(
                "The selected deck is unavailable or archived.");
        }
    }

    // ============================
    // Validate content version
    // ============================

    private static void EnsureExpectedVersion(
        Flashcard flashcard,
        long expectedContentVersion)
    {
        if (expectedContentVersion <= 0
            || flashcard.ContentVersion
                != expectedContentVersion)
        {
            throw new DbUpdateConcurrencyException(
                "The flashcard has changed since it was loaded.");
        }
    }
}