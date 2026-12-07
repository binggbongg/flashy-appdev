using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.Core.DTOs.Tags;
using FlashyWorkbench.Core.Enums;
using FlashyWorkbench.Infrastructure.Services;
using FlashyWorkbench.IntegrationTests.Fixtures;
using Xunit;

namespace FlashyWorkbench.IntegrationTests.Services;

[Collection("PostgreSQL Integration")]
public sealed class WorkbenchAuthorizationTests
{
    private readonly PostgreSqlFixture _database;

    public WorkbenchAuthorizationTests(
        DatabaseFixture fixture)
    {
        _database = fixture.Database;
    }

    [Fact]
    public async Task ForeignDeck_CannotBeArchived()
    {
        var owner =
            await WorkbenchTestData.CreateAsync(_database);

        var other =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await owner.CreateDeckAsync();

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => other.Decks.ArchiveDeckAsync(deckId));

        var deck = Assert.Single(
            await owner.Decks.GetDecksAsync());

        Assert.False(deck.IsArchived);
    }

    [Fact]
    public async Task ForeignFlashcard_CannotBeArchived()
    {
        var owner =
            await WorkbenchTestData.CreateAsync(_database);

        var other =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await owner.CreateDeckAsync();

        var cardId =
            await owner.CreateFlashcardAsync(deckId);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => other.Flashcards.ArchiveFlashcardAsync(
                cardId,
                1));

        var card = Assert.Single(
            await owner.Flashcards.GetFlashcardsAsync());

        Assert.False(card.IsArchived);

        Assert.Equal(1L, card.ContentVersion);
    }

    [Fact]
    public async Task ForeignTag_CannotBeRenamed()
    {
        var owner =
            await WorkbenchTestData.CreateAsync(_database);

        var other =
            await WorkbenchTestData.CreateAsync(_database);

        var tagId = await owner.CreateTagAsync();

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => other.Tags.RenameTagAsync(
                tagId,
                new TagFormDto
                {
                    Name = "Unauthorized Rename"
                }));

        var tag = Assert.Single(
            await owner.Tags.GetTagsAsync());

        Assert.Equal("Test Tag", tag.Name);
    }

    [Fact]
    public async Task BulkMove_ToForeignDeck_IsRejected()
    {
        var owner =
            await WorkbenchTestData.CreateAsync(_database);

        var other =
            await WorkbenchTestData.CreateAsync(_database);

        var source = await owner.CreateDeckAsync();

        var foreignDeck =
            await other.CreateDeckAsync();

        var cardId =
            await owner.CreateFlashcardAsync(source);

        await Assert.ThrowsAsync<ArgumentException>(
            () => owner.Bulk.ExecuteAsync(
                new FlashcardBulkRequestDto
                {
                    Action =
                        FlashcardBulkAction.MoveDeck,

                    TargetDeckId = foreignDeck,

                    Items = new[]
                    {
                        new FlashcardBulkItemDto
                        {
                            FlashcardId = cardId,

                            ExpectedContentVersion = 1
                        }
                    }
                }));

        var card = Assert.Single(
            await owner.Flashcards.GetFlashcardsAsync());

        Assert.Equal(source, card.DeckId);

        Assert.Equal(1L, card.ContentVersion);
    }

    [Fact]
    public async Task BulkAddForeignTag_IsRejected()
    {
        var owner =
            await WorkbenchTestData.CreateAsync(_database);

        var other =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await owner.CreateDeckAsync();

        var cardId =
            await owner.CreateFlashcardAsync(deckId);

        var foreignTag = await other.CreateTagAsync();

        await Assert.ThrowsAsync<ArgumentException>(
            () => owner.Bulk.ExecuteAsync(
                new FlashcardBulkRequestDto
                {
                    Action =
                        FlashcardBulkAction.AddTags,

                    TagIds = new[] { foreignTag },

                    Items = new[]
                    {
                        new FlashcardBulkItemDto
                        {
                            FlashcardId = cardId,

                            ExpectedContentVersion = 1
                        }
                    }
                }));

        var card = Assert.Single(
            await owner.Flashcards.GetFlashcardsAsync());

        Assert.Empty(card.Tags);

        Assert.Equal(1L, card.ContentVersion);
    }

    [Fact]
    public async Task UnauthenticatedBulkWrite_IsRejected()
    {
        var service = new FlashcardBulkService(
            _database.Factory,
            new TestCurrentUserService(null));

        await Assert.ThrowsAsync<
            UnauthorizedAccessException>(
                () => service.ExecuteAsync(
                    new FlashcardBulkRequestDto
                    {
                        Action =
                            FlashcardBulkAction.Archive,

                        Items = new[]
                        {
                            new FlashcardBulkItemDto
                            {
                                FlashcardId =
                                    Guid.NewGuid(),

                                ExpectedContentVersion = 1
                            }
                        }
                    }));
    }
}