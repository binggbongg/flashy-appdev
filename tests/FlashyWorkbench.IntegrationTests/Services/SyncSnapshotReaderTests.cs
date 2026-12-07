using FlashyWorkbench.Core.DTOs.Decks;
using FlashyWorkbench.Core.Enums;
using FlashyWorkbench.Core.Services.Synchronization;
using FlashyWorkbench.Infrastructure.Integrations.Common;
using FlashyWorkbench.IntegrationTests.Fixtures;
using Xunit;

namespace FlashyWorkbench.IntegrationTests.Services;

[Collection("PostgreSQL Integration")]
public sealed class SyncSnapshotReaderTests
{
    private readonly PostgreSqlFixture _database;

    public SyncSnapshotReaderTests(
        DatabaseFixture fixture)
    {
        _database = fixture.Database;
    }

    private SyncSnapshotReader CreateReader(
        Guid? userId)
    {
        var snapshots =
            new ContentSnapshotService();

        var comparison =
            new SyncComparisonService(snapshots);

        return new SyncSnapshotReader(
            _database.Factory,
            new TestCurrentUserService(userId),
            snapshots,
            comparison);
    }

    [Fact]
    public async Task LocalSnapshot_ContainsFlashcardContent()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId =
            await data.CreateDeckAsync("Programming");

        var cardId =
            await data.CreateFlashcardAsync(
                deckId,
                "What is CRUD?",
                "Create, Read, Update, Delete");

        var reader = CreateReader(data.UserId);

        var snapshot =
            await reader.GetLocalSnapshotAsync(cardId);

        Assert.Equal(cardId, snapshot.FlashcardId);

        Assert.Equal(deckId, snapshot.DeckId);

        Assert.Equal(1L, snapshot.ContentVersion);

        Assert.Equal(
            "What is CRUD?",
            snapshot.Content.Question);

        Assert.Equal(
            "Create, Read, Update, Delete",
            snapshot.Content.Answer);

        Assert.Equal(
            "Programming",
            snapshot.Content.DeckName);

        Assert.False(snapshot.IsEffectivelyArchived);
    }

    [Fact]
    public async Task LocalSnapshot_ContainsSortedTags()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var tagA =
            await data.CreateTagAsync("Programming");

        var tagB =
            await data.CreateTagAsync("Algorithms");

        var cardId =
            await data.CreateFlashcardAsync(
                deckId,
                tagIds: new[] { tagA, tagB });

        var reader = CreateReader(data.UserId);

        var snapshot =
            await reader.GetLocalSnapshotAsync(cardId);

        Assert.Equal(
            new[] { "Algorithms", "Programming" },
            snapshot.Content.Tags);
    }

    [Fact]
    public async Task ArchivedFlashcard_IsIdentified()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(deckId);

        await data.Flashcards.ArchiveFlashcardAsync(
            cardId,
            1);

        var reader = CreateReader(data.UserId);

        var snapshot =
            await reader.GetLocalSnapshotAsync(cardId);

        Assert.True(snapshot.IsArchived);

        Assert.True(snapshot.IsEffectivelyArchived);

        Assert.Equal(2L, snapshot.ContentVersion);
    }

    [Fact]
    public async Task ArchivedParentDeck_IsIdentified()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(deckId);

        await data.Decks.ArchiveDeckAsync(deckId);

        var reader = CreateReader(data.UserId);

        var snapshot =
            await reader.GetLocalSnapshotAsync(cardId);

        Assert.False(snapshot.IsArchived);

        Assert.True(snapshot.IsDeckArchived);

        Assert.True(snapshot.IsEffectivelyArchived);

        Assert.Equal(1L, snapshot.ContentVersion);
    }

    [Fact]
    public async Task RenamedDeck_AppearsInCurrentSnapshot()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId =
            await data.CreateDeckAsync("Old Name");

        var cardId =
            await data.CreateFlashcardAsync(deckId);

        var reader = CreateReader(data.UserId);

        var before =
            await reader.GetLocalSnapshotAsync(cardId);

        await data.Decks.UpdateDeckAsync(
            deckId,
            new DeckFormDto
            {
                Name = "New Name"
            });

        var after =
            await reader.GetLocalSnapshotAsync(cardId);

        Assert.Equal(
            "Old Name",
            before.Content.DeckName);

        Assert.Equal(
            "New Name",
            after.Content.DeckName);

        Assert.Equal(
            before.ContentVersion,
            after.ContentVersion);
    }

    [Fact]
    public async Task ForeignFlashcard_CannotBeRead()
    {
        var owner =
            await WorkbenchTestData.CreateAsync(
                _database);

        var other =
            await WorkbenchTestData.CreateAsync(
                _database);

        var deckId = await owner.CreateDeckAsync();

        var cardId =
            await owner.CreateFlashcardAsync(deckId);

        var reader = CreateReader(other.UserId);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => reader.GetLocalSnapshotAsync(cardId));
    }

    [Fact]
    public async Task MissingFlashcard_IsRejected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var reader = CreateReader(data.UserId);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => reader.GetLocalSnapshotAsync(
                Guid.NewGuid()));
    }

    [Fact]
    public async Task UnauthenticatedReader_IsRejected()
    {
        var reader = CreateReader(null);

        await Assert.ThrowsAsync<
            UnauthorizedAccessException>(
                () => reader.GetLocalSnapshotAsync(
                    Guid.NewGuid()));
    }

    [Fact]
    public async Task MissingGoogleSheetMapping_IsRejected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var reader = CreateReader(data.UserId);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => reader.GetMappingAsync(
                SyncSource.GoogleSheets,
                Guid.NewGuid()));
    }

    [Fact]
    public async Task MissingAnkiMapping_IsRejected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var reader = CreateReader(data.UserId);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => reader.GetMappingAsync(
                SyncSource.Anki,
                Guid.NewGuid()));
    }

    [Fact]
    public async Task UnsupportedSource_IsRejected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(
                _database);

        var reader = CreateReader(data.UserId);

        await Assert.ThrowsAsync<ArgumentException>(
            () => reader.GetMappingAsync(
                SyncSource.Workbench,
                Guid.NewGuid()));
    }
}