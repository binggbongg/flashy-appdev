using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.Core.DTOs.Synchronization;
using FlashyWorkbench.Core.Entities.Integrations;
using FlashyWorkbench.Core.Enums;
using FlashyWorkbench.Core.Services.Synchronization;
using FlashyWorkbench.Infrastructure.Integrations.Common;
using FlashyWorkbench.IntegrationTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FlashyWorkbench.IntegrationTests.Services;

[Collection("PostgreSQL Integration")]
public sealed class SyncEvaluationServiceTests
{
    private readonly PostgreSqlFixture _database;

    private readonly ContentSnapshotService _snapshots =
        new();

    public SyncEvaluationServiceTests(
        DatabaseFixture fixture)
    {
        _database = fixture.Database;
    }

    private SyncSnapshotReader CreateReader(Guid? userId)
    {
        return new SyncSnapshotReader(
            _database.Factory,
            new TestCurrentUserService(userId),
            _snapshots,
            new SyncComparisonService(_snapshots));
    }

    private static FlashcardSnapshotDto Snapshot(
        string answer = "Original Answer")
    {
        return new FlashcardSnapshotDto
        {
            Question = "Test Question",

            Answer = answer,

            DeckName = "Test Deck"
        };
    }

    // Create simulated Google Sheets mapping.

    private async Task<Guid> CreateGoogleMappingAsync(
        Guid userId,
        Guid flashcardId,
        FlashcardSnapshotDto? baseline)
    {
        await using var db =
            _database.Factory.CreateDbContext();

        var now = DateTime.UtcNow;

        var connection = new GoogleSheetConnection
        {
            Id = Guid.NewGuid(),

            UserId = userId,

            SpreadsheetId =
                $"test-sheet-{Guid.NewGuid():N}",

            SheetId = 0,

            SheetName = "Flashcards",

            SpreadsheetName = "Test Spreadsheet",

            Status = IntegrationStatus.Connected,

            CreatedAt = now,

            UpdatedAt = now
        };

        var mapping = new GoogleSheetMapping
        {
            Id = Guid.NewGuid(),

            UserId = userId,

            GoogleSheetConnectionId = connection.Id,

            FlashcardId = flashcardId,

            LastKnownRowNumber = 2,

            LastSyncedContentVersion =
                baseline is null ? null : 1L,

            LastSyncedContentJson =
                baseline is null
                    ? null
                    : _snapshots.Serialize(baseline),

            LastSyncedAt =
                baseline is null ? null : now,

            CreatedAt = now
        };

        db.GoogleSheetConnections.Add(connection);

        db.GoogleSheetMappings.Add(mapping);

        await db.SaveChangesAsync();

        return mapping.Id;
    }

    // Create simulated Anki mapping.

    private async Task<Guid> CreateAnkiMappingAsync(
        Guid userId,
        Guid flashcardId,
        FlashcardSnapshotDto baseline)
    {
        await using var db =
            _database.Factory.CreateDbContext();

        var now = DateTime.UtcNow;

        var connection = new AnkiConnection
        {
            Id = Guid.NewGuid(),

            UserId = userId,

            CollectionKey = Guid.NewGuid(),

            ConnectionName = "Test Anki",

            ProfileName = "Test Profile",

            Status = IntegrationStatus.Connected,

            CreatedAt = now,

            UpdatedAt = now
        };

        var mapping = new AnkiNoteMapping
        {
            Id = Guid.NewGuid(),

            UserId = userId,

            AnkiConnectionId = connection.Id,

            FlashcardId = flashcardId,

            AnkiNoteId = 123456789L,

            NoteTypeName = "Basic",

            QuestionFieldName = "Front",

            AnswerFieldName = "Back",

            LastSyncedContentVersion = 1,

            LastSyncedContentJson =
                _snapshots.Serialize(baseline),

            LastSyncedAt = now,

            CreatedAt = now
        };

        db.AnkiConnections.Add(connection);

        db.AnkiNoteMappings.Add(mapping);

        await db.SaveChangesAsync();

        return mapping.Id;
    }

    // ============================
    // Tests
    // ============================

    [Fact]
    public async Task GoogleMapping_ReturnsStoredBaseline()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(
                deckId,
                answer: "Original Answer");

        var mappingId =
            await CreateGoogleMappingAsync(
                data.UserId,
                cardId,
                Snapshot());

        var reader = CreateReader(data.UserId);

        var mapping = await reader.GetMappingAsync(
            SyncSource.GoogleSheets,
            mappingId);

        Assert.Equal(mappingId, mapping.MappingId);

        Assert.Equal(cardId, mapping.FlashcardId);

        Assert.Equal(
            SyncSource.GoogleSheets,
            mapping.Source);

        Assert.Equal<long?>(
            1L,
            mapping.LastSyncedContentVersion);

        Assert.NotNull(mapping.Baseline);

        Assert.True(_snapshots.ContentEquals(
            Snapshot(),
            mapping.Baseline));
    }

    [Fact]
    public async Task GoogleEvaluation_UnchangedContent_IsSkipped()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(
                deckId,
                answer: "Original Answer");

        var mappingId =
            await CreateGoogleMappingAsync(
                data.UserId,
                cardId,
                Snapshot());

        var service = new SyncEvaluationService(
            CreateReader(data.UserId));

        var result =
            await service.EvaluateGoogleSheetAsync(
                mappingId,
                Snapshot(),
                identityVerified: true);

        Assert.Equal(
            SyncDecisionType.NoChanges,
            result.Result.Decision);
    }

    [Fact]
    public async Task GoogleEvaluation_LocalChange_RequiresExport()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(
                deckId,
                answer: "Original Answer");

        var mappingId =
            await CreateGoogleMappingAsync(
                data.UserId,
                cardId,
                Snapshot());

        await data.Flashcards.UpdateFlashcardAsync(
            cardId,
            new FlashcardFormDto
            {
                DeckId = deckId,

                Question = "Test Question",

                Answer = "Local Update",

                ExpectedContentVersion = 1
            });

        var service = new SyncEvaluationService(
            CreateReader(data.UserId));

        var result =
            await service.EvaluateGoogleSheetAsync(
                mappingId,
                Snapshot(),
                identityVerified: true);

        Assert.Equal(
            SyncDecisionType.ExportLocal,
            result.Result.Decision);

        Assert.Equal(
            2L,
            result.Local.ContentVersion);
    }

    [Fact]
    public async Task GoogleEvaluation_ExternalChange_DoesNotWrite()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(
                deckId,
                answer: "Original Answer");

        var mappingId =
            await CreateGoogleMappingAsync(
                data.UserId,
                cardId,
                Snapshot());

        var reader = CreateReader(data.UserId);

        var service = new SyncEvaluationService(reader);

        var result =
            await service.EvaluateGoogleSheetAsync(
                mappingId,
                Snapshot("External Update"),
                identityVerified: true);

        Assert.Equal(
            SyncDecisionType.ImportExternal,
            result.Result.Decision);

        // Evaluation must not modify local content.

        var local =
            await reader.GetLocalSnapshotAsync(cardId);

        Assert.Equal(
            "Original Answer",
            local.Content.Answer);

        Assert.Equal(1L, local.ContentVersion);

        // Evaluation must not advance the baseline.

        var mapping = await reader.GetMappingAsync(
            SyncSource.GoogleSheets,
            mappingId);

        Assert.NotNull(mapping.Baseline);

        Assert.Equal(
            "Original Answer",
            mapping.Baseline.Answer);
    }

    [Fact]
    public async Task GoogleEvaluation_DivergentChanges_DetectConflict()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(
                deckId,
                answer: "Original Answer");

        var mappingId =
            await CreateGoogleMappingAsync(
                data.UserId,
                cardId,
                Snapshot());

        await data.Flashcards.UpdateFlashcardAsync(
            cardId,
            new FlashcardFormDto
            {
                DeckId = deckId,

                Question = "Test Question",

                Answer = "Local Update",

                ExpectedContentVersion = 1
            });

        var service = new SyncEvaluationService(
            CreateReader(data.UserId));

        var result =
            await service.EvaluateGoogleSheetAsync(
                mappingId,
                Snapshot("External Update"),
                identityVerified: true);

        Assert.Equal(
            SyncDecisionType.Conflict,
            result.Result.Decision);

        Assert.Equal(
            "Local Update",
            result.Local.Content.Answer);

        Assert.NotNull(result.External);

        Assert.Equal(
            "External Update",
            result.External.Answer);

        Assert.NotNull(result.Mapping.Baseline);

        Assert.Equal(
            "Original Answer",
            result.Mapping.Baseline.Answer);
    }

    [Fact]
    public async Task AnkiMapping_ReturnsNoteIdentityAndBaseline()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(
                deckId,
                answer: "Original Answer");

        var mappingId =
            await CreateAnkiMappingAsync(
                data.UserId,
                cardId,
                Snapshot());

        var service = new SyncEvaluationService(
            CreateReader(data.UserId));

        var result =
            await service.EvaluateAnkiAsync(
                mappingId,
                Snapshot(),
                identityVerified: true);

        Assert.Equal(
            SyncDecisionType.NoChanges,
            result.Result.Decision);

        Assert.Equal(
            SyncSource.Anki,
            result.Mapping.Source);

        Assert.Equal<long?>(
            123456789L,
            result.Mapping.AnkiNoteId);
    }

    [Fact]
    public async Task ForeignMapping_CannotBeEvaluated()
    {
        var owner =
            await WorkbenchTestData.CreateAsync(
                _database);

        var other =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await owner.CreateDeckAsync();

        var cardId =
            await owner.CreateFlashcardAsync(
                deckId,
                answer: "Original Answer");

        var mappingId =
            await CreateGoogleMappingAsync(
                owner.UserId,
                cardId,
                Snapshot());

        var service = new SyncEvaluationService(
            CreateReader(other.UserId));

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.EvaluateGoogleSheetAsync(
                mappingId,
                Snapshot(),
                identityVerified: true));
    }

    [Fact]
    public async Task ArchivedParentDeck_RequiresReview()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(
                deckId,
                answer: "Original Answer");

        var mappingId =
            await CreateGoogleMappingAsync(
                data.UserId,
                cardId,
                Snapshot());

        await data.Decks.ArchiveDeckAsync(deckId);

        var service = new SyncEvaluationService(
            CreateReader(data.UserId));

        var result =
            await service.EvaluateGoogleSheetAsync(
                mappingId,
                Snapshot(),
                identityVerified: true);

        Assert.Equal(
            SyncDecisionType.RequiresReview,
            result.Result.Decision);
    }

    [Fact]
    public async Task InitialMatchingMapping_CanEstablishBaseline()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(
                deckId,
                answer: "Original Answer");

        var mappingId =
            await CreateGoogleMappingAsync(
                data.UserId,
                cardId,
                baseline: null);

        var reader = CreateReader(data.UserId);

        var service = new SyncEvaluationService(reader);

        var result =
            await service.EvaluateGoogleSheetAsync(
                mappingId,
                Snapshot(),
                identityVerified: true);

        Assert.Equal(
            SyncDecisionType.UpdateBaseline,
            result.Result.Decision);

        // The evaluation itself must not save a baseline.

        var mapping = await reader.GetMappingAsync(
            SyncSource.GoogleSheets,
            mappingId);

        Assert.Null(mapping.Baseline);
    }

    [Fact]
    public async Task InvalidStoredBaseline_IsRejected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(deckId);

        var mappingId =
            await CreateGoogleMappingAsync(
                data.UserId,
                cardId,
                Snapshot());

        await using (var db =
            _database.Factory.CreateDbContext())
        {
            var mapping =
                await db.GoogleSheetMappings.SingleAsync(
                    x => x.Id == mappingId
                         && x.UserId == data.UserId);

            // Valid JSON, but not a valid content snapshot.

            mapping.LastSyncedContentJson = "{}";

            await db.SaveChangesAsync();
        }

        var reader = CreateReader(data.UserId);

        await Assert.ThrowsAsync<System.Text.Json.JsonException>(
            () => reader.GetMappingAsync(
                SyncSource.GoogleSheets,
                mappingId));
    }
}