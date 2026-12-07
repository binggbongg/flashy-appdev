using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.Core.Interfaces;
using FlashyWorkbench.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Data;
using FlashyWorkbench.Core.DTOs.Tags;
using FlashyWorkbench.Core.DTOs.Common;
using FlashyWorkbench.Core.Enums;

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
                UpdatedAt = x.UpdatedAt,

                Tags = x.FlashcardTags
                    .Where(ft => ft.UserId == userId)
                    .OrderBy(ft => ft.Tag.Name)
                    .Select(ft => new TagDto
                    {
                        Id = ft.Tag.Id,
                        Name = ft.Tag.Name,
                        CreatedAt = ft.Tag.CreatedAt
                    })
                    .ToList()
            })
            .ToListAsync(cancellationToken);
    }

    // ============================
    // Search and paginate flashcards
    // ============================

    public async Task<PagedResult<FlashcardDto>>
        SearchFlashcardsAsync(
            FlashcardQueryDto options,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);

        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        var searchTerm = options.SearchTerm?.Trim()
            ?? string.Empty;

        if (searchTerm.Length > 200)
        {
            throw new ArgumentException(
                "Search cannot exceed 200 characters.");
        }

        if (options.PageSize is not (10 or 25 or 50 or 100))
        {
            throw new ArgumentException(
                "Invalid page size.");
        }

        if (!Enum.IsDefined(options.SortOrder))
        {
            throw new ArgumentException(
                "Invalid sort order.");
        }

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        // Keep the count and page results consistent
        // during this database operation.

        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.RepeatableRead,
                cancellationToken);

        // ============================
        // User ownership and archive
        // ============================

        var query = db.Flashcards
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId
                && x.IsArchived == options.Archived);

        if (!options.Archived)
        {
            query = query.Where(
                x => !x.Deck.IsArchived);
        }

        // ============================
        // Text search
        // ============================

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var pattern =
                $"%{EscapeSearchTerm(searchTerm)}%";

            query = query.Where(x =>
                EF.Functions.ILike(
                    x.Question,
                    pattern,
                    "\\")
                ||
                EF.Functions.ILike(
                    x.Answer,
                    pattern,
                    "\\")
                ||
                (
                    x.Explanation != null
                    && EF.Functions.ILike(
                        x.Explanation,
                        pattern,
                        "\\")
                ));
        }

        // ============================
        // Deck filtering
        // ============================

        if (options.DeckId.HasValue)
        {
            var deckId = options.DeckId.Value;

            query = query.Where(
                x => x.DeckId == deckId);
        }

        // ============================
        // Tag filtering
        // ============================

        if (options.TagId.HasValue)
        {
            var tagId = options.TagId.Value;

            query = query.Where(x =>
                x.FlashcardTags.Any(ft =>
                    ft.UserId == userId
                    && ft.TagId == tagId));
        }

        // ============================
        // Count matching records
        // ============================

        var totalCount = await query
            .CountAsync(cancellationToken);

        var totalPages = Math.Max(
            1,
            (int)Math.Ceiling(
                (double)totalCount
                / options.PageSize));

        var pageNumber = Math.Clamp(
            options.PageNumber,
            1,
            totalPages);

        // ============================
        // Sorting
        // ============================

        var orderedQuery = options.SortOrder switch
        {
            FlashcardSortOrder.UpdatedOldest =>
                query.OrderBy(x => x.UpdatedAt),

            FlashcardSortOrder.CreatedNewest =>
                query.OrderByDescending(x => x.CreatedAt),

            FlashcardSortOrder.CreatedOldest =>
                query.OrderBy(x => x.CreatedAt),

            FlashcardSortOrder.QuestionAscending =>
                query.OrderBy(x => x.Question),

            FlashcardSortOrder.QuestionDescending =>
                query.OrderByDescending(x => x.Question),

            _ => query.OrderByDescending(
                x => x.UpdatedAt)
        };

        // ============================
        // Retrieve requested page
        // ============================

        var items = await orderedQuery
            .ThenBy(x => x.Id)
            .Skip((pageNumber - 1) * options.PageSize)
            .Take(options.PageSize)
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
                UpdatedAt = x.UpdatedAt,

                Tags = x.FlashcardTags
                    .Where(ft => ft.UserId == userId)
                    .OrderBy(ft => ft.Tag.Name)
                    .Select(ft => new TagDto
                    {
                        Id = ft.Tag.Id,
                        Name = ft.Tag.Name,
                        CreatedAt = ft.Tag.CreatedAt
                    })
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);

        return new PagedResult<FlashcardDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = options.PageSize
        };
    }

    private static string EscapeSearchTerm(
        string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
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

        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        await EnsureActiveDeckAsync(
            db,
            userId,
            content.DeckId,
            cancellationToken);

        var tagIds = await ValidateTagIdsAsync(
            db,
            userId,
            form.TagIds,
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

        foreach (var tagId in tagIds)
        {
            db.FlashcardTags.Add(new FlashcardTag
            {
                FlashcardId = flashcard.Id,
                TagId = tagId,
                UserId = userId,
                CreatedAt = now
            });
        }

        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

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

        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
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

        var selectedTagIds = await ValidateTagIdsAsync(
            db,
            userId,
            form.TagIds,
            cancellationToken);

        var existingMappings = await db.FlashcardTags
            .Where(x =>
                x.UserId == userId
                && x.FlashcardId == flashcardId)
            .ToListAsync(cancellationToken);

        var existingTagIds = existingMappings
            .Select(x => x.TagId)
            .ToHashSet();

        var hasTagChanges =
            !existingTagIds.SetEquals(selectedTagIds);

        var hasContentChanges =
            flashcard.DeckId != content.DeckId
            || flashcard.Question != content.Question
            || flashcard.Answer != content.Answer
            || flashcard.Explanation != content.Explanation;

        if (!hasContentChanges && !hasTagChanges)
        {
            return;
        }

        flashcard.DeckId = content.DeckId;
        flashcard.Question = content.Question;
        flashcard.Answer = content.Answer;
        flashcard.Explanation = content.Explanation;

        var now = DateTime.UtcNow;

        if (hasTagChanges)
        {
            var mappingsToRemove = existingMappings
                .Where(x =>
                    !selectedTagIds.Contains(x.TagId))
                .ToList();

            db.FlashcardTags.RemoveRange(
                mappingsToRemove);

            var tagsToAdd = selectedTagIds
                .Except(existingTagIds);

            foreach (var tagId in tagsToAdd)
            {
                db.FlashcardTags.Add(new FlashcardTag
                {
                    FlashcardId = flashcardId,
                    TagId = tagId,
                    UserId = userId,
                    CreatedAt = now
                });
            }
        }

        flashcard.ContentVersion++;
        flashcard.UpdatedAt = now;

        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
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

    // ============================
    // Validate tags
    // ============================

    private static async Task<HashSet<Guid>>
        ValidateTagIdsAsync(
            AppDbContext db,
            Guid userId,
            IEnumerable<Guid>? tagIds,
            CancellationToken cancellationToken)
    {
        var selectedIds = tagIds?
            .ToHashSet()
            ?? new HashSet<Guid>();

        if (selectedIds.Contains(Guid.Empty))
        {
            throw new ArgumentException(
                "An invalid tag was selected.");
        }

        if (selectedIds.Count > 100)
        {
            throw new ArgumentException(
                "A flashcard cannot have more than 100 tags.");
        }

        if (selectedIds.Count == 0)
        {
            return selectedIds;
        }

        var validCount = await db.Tags
            .CountAsync(
                x => x.UserId == userId
                    && selectedIds.Contains(x.Id),
                cancellationToken);

        if (validCount != selectedIds.Count)
        {
            throw new ArgumentException(
                "One or more selected tags are unavailable.");
        }

        return selectedIds;
    }
}