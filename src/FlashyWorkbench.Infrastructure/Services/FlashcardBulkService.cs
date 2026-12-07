using System.Data;
using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.Core.Enums;
using FlashyWorkbench.Core.Interfaces;
using FlashyWorkbench.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlashyWorkbench.Infrastructure.Services;

public sealed class FlashcardBulkService
{
    private const int MaximumBatchSize = 100;
    private const int MaximumTagsPerCard = 100;

    private readonly IDbContextFactory<AppDbContext>
        _dbContextFactory;

    private readonly ICurrentUserService
        _currentUserService;

    public FlashcardBulkService(
        IDbContextFactory<AppDbContext> dbContextFactory,
        ICurrentUserService currentUserService)
    {
        _dbContextFactory = dbContextFactory;
        _currentUserService = currentUserService;
    }

    // ============================
    // Execute bulk operation
    // ============================

    public async Task<FlashcardBulkResultDto> ExecuteAsync(
        FlashcardBulkRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        ValidateRequest(request);

        var expectedVersions = request.Items
            .ToDictionary(
                x => x.FlashcardId,
                x => x.ExpectedContentVersion);

        var flashcardIds = expectedVersions.Keys.ToArray();

        var tagIds = request.TagIds
            .Distinct()
            .ToArray();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        // ============================
        // Retrieve selected flashcards
        // ============================

        var flashcards = await db.Flashcards
            .Include(x => x.Deck)
            .Include(x => x.FlashcardTags)
            .Where(x =>
                x.UserId == userId
                && flashcardIds.Contains(x.Id))
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);

        if (flashcards.Count != flashcardIds.Length)
        {
            throw new KeyNotFoundException(
                "One or more selected flashcards " +
                "are unavailable.");
        }

        // ============================
        // Validate versions and state
        // ============================

        foreach (var card in flashcards)
        {
            if (card.ContentVersion
                != expectedVersions[card.Id])
            {
                throw new DbUpdateConcurrencyException(
                    "One or more flashcards changed " +
                    "since they were selected.");
            }

            ValidateCardState(card, request.Action);
        }

        // ============================
        // Validate destination deck
        // ============================

        if (request.Action ==
            FlashcardBulkAction.MoveDeck)
        {
            var targetDeckId =
                request.TargetDeckId!.Value;

            var deckExists = await db.Decks
                .AnyAsync(x =>
                    x.UserId == userId
                    && x.Id == targetDeckId
                    && !x.IsArchived,
                    cancellationToken);

            if (!deckExists)
            {
                throw new ArgumentException(
                    "The destination deck is " +
                    "unavailable or archived.");
            }
        }

        // ============================
        // Validate tag ownership
        // ============================

        if (request.Action is
            FlashcardBulkAction.AddTags
            or FlashcardBulkAction.RemoveTags)
        {
            var validTagCount = await db.Tags
                .CountAsync(x =>
                    x.UserId == userId
                    && tagIds.Contains(x.Id),
                    cancellationToken);

            if (validTagCount != tagIds.Length)
            {
                throw new ArgumentException(
                    "One or more selected tags " +
                    "are unavailable.");
            }
        }

        // ============================
        // Validate resulting tag counts
        // ============================

        if (request.Action ==
            FlashcardBulkAction.AddTags)
        {
            foreach (var card in flashcards)
            {
                var resultingCount = card.FlashcardTags
                    .Select(x => x.TagId)
                    .Union(tagIds)
                    .Count();

                if (resultingCount > MaximumTagsPerCard)
                {
                    throw new ArgumentException(
                        "A selected flashcard would exceed " +
                        "the maximum of 100 tags.");
                }
            }
        }

        // ============================
        // Apply requested changes
        // ============================

        var now = DateTime.UtcNow;
        var modifiedCount = 0;

        foreach (var card in flashcards)
        {
            var changed = request.Action switch
            {
                FlashcardBulkAction.Archive =>
                    SetArchived(card, true),

                FlashcardBulkAction.Restore =>
                    SetArchived(card, false),

                FlashcardBulkAction.MoveDeck =>
                    MoveDeck(
                        card,
                        request.TargetDeckId!.Value),

                FlashcardBulkAction.AddTags =>
                    AddTags(
                        db,
                        card,
                        userId,
                        tagIds,
                        now),

                FlashcardBulkAction.RemoveTags =>
                    RemoveTags(
                        db,
                        card,
                        tagIds),

                _ => throw new ArgumentException(
                    "Unsupported bulk operation.")
            };

            if (!changed)
            {
                continue;
            }

            card.ContentVersion++;
            card.UpdatedAt = now;

            modifiedCount++;
        }

        // ============================
        // Commit all changes together
        // ============================

        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);

        return new FlashcardBulkResultDto
        {
            RequestedCount = flashcards.Count,

            ModifiedCount = modifiedCount,

            UnchangedCount =
                flashcards.Count - modifiedCount
        };
    }

    // ============================
    // Validate bulk request
    // ============================

    private static void ValidateRequest(
        FlashcardBulkRequestDto request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!Enum.IsDefined(request.Action))
        {
            throw new ArgumentException(
                "Invalid bulk operation.");
        }

        if (request.Items is null
            || request.Items.Count == 0)
        {
            throw new ArgumentException(
                "Select at least one flashcard.");
        }

        if (request.Items.Count > MaximumBatchSize)
        {
            throw new ArgumentException(
                "A maximum of 100 flashcards " +
                "can be processed at once.");
        }

        if (request.Items.Any(x =>
            x is null
            || x.FlashcardId == Guid.Empty
            || x.ExpectedContentVersion <= 0))
        {
            throw new ArgumentException(
                "Invalid flashcard selection.");
        }

        if (request.Items
            .Select(x => x.FlashcardId)
            .Distinct()
            .Count() != request.Items.Count)
        {
            throw new ArgumentException(
                "Duplicate flashcard selections " +
                "are not allowed.");
        }

        if (request.Action ==
            FlashcardBulkAction.MoveDeck)
        {
            if (request.TargetDeckId is not Guid deckId
                || deckId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Select a destination deck.");
            }
        }
        else if (request.TargetDeckId.HasValue)
        {
            throw new ArgumentException(
                "This operation does not require a deck.");
        }

        if (request.TagIds is null)
        {
            throw new ArgumentException(
                "Invalid tag selection.");
        }

        if (request.Action is
            FlashcardBulkAction.AddTags
            or FlashcardBulkAction.RemoveTags)
        {
            if (request.TagIds.Count == 0
                || request.TagIds.Count > MaximumTagsPerCard
                || request.TagIds.Contains(Guid.Empty))
            {
                throw new ArgumentException(
                    "Select between 1 and 100 valid tags.");
            }
        }
        else if (request.TagIds.Count > 0)
        {
            throw new ArgumentException(
                "This operation does not require tags.");
        }
    }

    // ============================
    // Validate flashcard state
    // ============================

    private static void ValidateCardState(
        Flashcard card,
        FlashcardBulkAction action)
    {
        if (card.Deck.IsArchived)
        {
            throw new ArgumentException(
                "Restore the parent deck before " +
                "modifying its flashcards.");
        }

        if (action == FlashcardBulkAction.Restore)
        {
            if (!card.IsArchived)
            {
                throw new ArgumentException(
                    "Only archived flashcards " +
                    "can be restored.");
            }
        }
        else if (card.IsArchived)
        {
            throw new ArgumentException(
                "This operation requires " +
                "active flashcards.");
        }
    }

    // ============================
    // Archive / restore
    // ============================

    private static bool SetArchived(
        Flashcard card,
        bool archived)
    {
        if (card.IsArchived == archived)
        {
            return false;
        }

        card.IsArchived = archived;

        return true;
    }

    // ============================
    // Move to another deck
    // ============================

    private static bool MoveDeck(
        Flashcard card,
        Guid targetDeckId)
    {
        if (card.DeckId == targetDeckId)
        {
            return false;
        }

        card.DeckId = targetDeckId;

        return true;
    }

    // ============================
    // Add tag assignments
    // ============================

    private static bool AddTags(
        AppDbContext db,
        Flashcard card,
        Guid userId,
        IEnumerable<Guid> tagIds,
        DateTime now)
    {
        var existingIds = card.FlashcardTags
            .Select(x => x.TagId)
            .ToHashSet();

        var tagsToAdd = tagIds
            .Except(existingIds)
            .ToList();

        foreach (var tagId in tagsToAdd)
        {
            db.FlashcardTags.Add(
                new FlashcardTag
                {
                    FlashcardId = card.Id,

                    TagId = tagId,

                    UserId = userId,

                    CreatedAt = now
                });
        }

        return tagsToAdd.Count > 0;
    }

    // ============================
    // Remove tag assignments
    // ============================

    private static bool RemoveTags(
        AppDbContext db,
        Flashcard card,
        IEnumerable<Guid> tagIds)
    {
        var selectedTagIds = tagIds.ToHashSet();

        var mappingsToRemove = card.FlashcardTags
            .Where(x =>
                selectedTagIds.Contains(x.TagId))
            .ToList();

        if (mappingsToRemove.Count == 0)
        {
            return false;
        }

        db.FlashcardTags.RemoveRange(
            mappingsToRemove);

        return true;
    }
}