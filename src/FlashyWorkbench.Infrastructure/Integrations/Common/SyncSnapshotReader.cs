using System.Data;
using FlashyWorkbench.Core.DTOs.Synchronization;
using FlashyWorkbench.Core.Enums;
using FlashyWorkbench.Core.Interfaces;
using FlashyWorkbench.Core.Interfaces.Synchronization;
using FlashyWorkbench.Core.Services.Synchronization;
using FlashyWorkbench.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlashyWorkbench.Infrastructure.Integrations.Common;

public sealed class SyncSnapshotReader
    : ISyncSnapshotReader
{
    private readonly IDbContextFactory<AppDbContext>
        _dbContextFactory;

    private readonly ICurrentUserService
        _currentUserService;

    private readonly ContentSnapshotService
        _snapshotService;

    private readonly ISyncComparisonService
        _comparisonService;

    public SyncSnapshotReader(
        IDbContextFactory<AppDbContext> dbContextFactory,
        ICurrentUserService currentUserService,
        ContentSnapshotService snapshotService,
        ISyncComparisonService comparisonService)
    {
        _dbContextFactory = dbContextFactory;
        _currentUserService = currentUserService;
        _snapshotService = snapshotService;
        _comparisonService = comparisonService;
    }

    // ============================
    // Retrieve local snapshot
    // ============================

    public async Task<LocalFlashcardSnapshotDto>
        GetLocalSnapshotAsync(
            Guid flashcardId,
            CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        return await ReadLocalSnapshotAsync(
            db,
            userId,
            flashcardId,
            cancellationToken);
    }

    // ============================
    // Retrieve mapping
    // ============================

    public async Task<SyncMappingSnapshotDto>
        GetMappingAsync(
            SyncSource source,
            Guid mappingId,
            CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        return await ReadMappingAsync(
            db,
            userId,
            source,
            mappingId,
            cancellationToken);
    }

    // ============================
    // Evaluate mapped content
    // ============================

    public async Task<SyncEvaluationDto>
        EvaluateMappedContentAsync(
            SyncSource source,
            Guid mappingId,
            FlashcardSnapshotDto? external,
            bool identityVerified,
            CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        // Read the mapping and local snapshot
        // from a consistent database snapshot.

        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.RepeatableRead,
                cancellationToken);

        var mapping = await ReadMappingAsync(
            db,
            userId,
            source,
            mappingId,
            cancellationToken);

        var local = await ReadLocalSnapshotAsync(
            db,
            userId,
            mapping.FlashcardId,
            cancellationToken);

        var normalizedExternal = external is null
            ? null
            : _snapshotService.Normalize(external);

        var result = _comparisonService.Compare(
            new SyncComparisonDto
            {
                Local = local.Content,

                Baseline = mapping.Baseline,

                External = normalizedExternal,

                IdentityVerified = identityVerified,

                LocalIsArchived =
                    local.IsEffectivelyArchived
            });

        await transaction.CommitAsync(
            cancellationToken);

        return new SyncEvaluationDto
        {
            Mapping = mapping,

            Local = local,

            External = normalizedExternal,

            Result = result
        };
    }

    // ============================
    // Read local database content
    // ============================

    private async Task<LocalFlashcardSnapshotDto>
        ReadLocalSnapshotAsync(
            AppDbContext db,
            Guid userId,
            Guid flashcardId,
            CancellationToken cancellationToken)
    {
        var card = await db.Flashcards
            .AsNoTracking()
            .Include(x => x.Deck)
            .Include(x => x.FlashcardTags)
                .ThenInclude(x => x.Tag)
            .AsSingleQuery()
            .SingleOrDefaultAsync(
                x => x.UserId == userId
                     && x.Id == flashcardId,
                cancellationToken);

        if (card is null)
        {
            throw new KeyNotFoundException(
                "Flashcard was not found.");
        }

        var content = _snapshotService.Normalize(
            new FlashcardSnapshotDto
            {
                Question = card.Question,

                Answer = card.Answer,

                Explanation = card.Explanation,

                DeckName = card.Deck.Name,

                Tags = card.FlashcardTags
                    .Where(x => x.UserId == userId)
                    .Select(x => x.Tag.Name)
                    .ToArray()
            });

        return new LocalFlashcardSnapshotDto
        {
            FlashcardId = card.Id,

            DeckId = card.DeckId,

            ContentVersion = card.ContentVersion,

            IsArchived = card.IsArchived,

            IsDeckArchived = card.Deck.IsArchived,

            UpdatedAt = card.UpdatedAt,

            Content = content
        };
    }

    // ============================
    // Select mapping provider
    // ============================

    private Task<SyncMappingSnapshotDto>
        ReadMappingAsync(
            AppDbContext db,
            Guid userId,
            SyncSource source,
            Guid mappingId,
            CancellationToken cancellationToken)
    {
        return source switch
        {
            SyncSource.GoogleSheets =>
                ReadGoogleSheetMappingAsync(
                    db,
                    userId,
                    mappingId,
                    cancellationToken),

            SyncSource.Anki =>
                ReadAnkiMappingAsync(
                    db,
                    userId,
                    mappingId,
                    cancellationToken),

            _ => throw new ArgumentException(
                "Unsupported synchronization source.")
        };
    }

    // ============================
    // Google Sheets mapping
    // ============================

    private async Task<SyncMappingSnapshotDto>
        ReadGoogleSheetMappingAsync(
            AppDbContext db,
            Guid userId,
            Guid mappingId,
            CancellationToken cancellationToken)
    {
        var mapping = await db.GoogleSheetMappings
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.UserId == userId
                     && x.Id == mappingId,
                cancellationToken);

        if (mapping is null)
        {
            throw new KeyNotFoundException(
                "Google Sheets mapping was not found.");
        }

        return new SyncMappingSnapshotDto
        {
            MappingId = mapping.Id,

            ConnectionId =
                mapping.GoogleSheetConnectionId,

            FlashcardId = mapping.FlashcardId,

            Source = SyncSource.GoogleSheets,

            LastSyncedContentVersion =
                mapping.LastSyncedContentVersion,

            Baseline = ReadBaseline(
                mapping.LastSyncedContentJson),

            LastSyncedAt = mapping.LastSyncedAt,

            LastKnownRowNumber =
                mapping.LastKnownRowNumber,

            DeveloperMetadataId =
                mapping.DeveloperMetadataId
        };
    }

    // ============================
    // Anki note mapping
    // ============================

    private async Task<SyncMappingSnapshotDto>
        ReadAnkiMappingAsync(
            AppDbContext db,
            Guid userId,
            Guid mappingId,
            CancellationToken cancellationToken)
    {
        var mapping = await db.AnkiNoteMappings
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.UserId == userId
                     && x.Id == mappingId,
                cancellationToken);

        if (mapping is null)
        {
            throw new KeyNotFoundException(
                "Anki note mapping was not found.");
        }

        return new SyncMappingSnapshotDto
        {
            MappingId = mapping.Id,

            ConnectionId =
                mapping.AnkiConnectionId,

            FlashcardId = mapping.FlashcardId,

            Source = SyncSource.Anki,

            LastSyncedContentVersion =
                mapping.LastSyncedContentVersion,

            Baseline = ReadBaseline(
                mapping.LastSyncedContentJson),

            LastSyncedAt = mapping.LastSyncedAt,

            AnkiNoteId = mapping.AnkiNoteId
        };
    }

    // ============================
    // Deserialize stored baseline
    // ============================

    private FlashcardSnapshotDto? ReadBaseline(
        string? json)
    {
        if (json is null)
        {
            return null;
        }

        return _snapshotService.Deserialize(json);
    }
}