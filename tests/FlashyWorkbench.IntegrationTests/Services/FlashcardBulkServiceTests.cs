using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.Core.Enums;
using FlashyWorkbench.IntegrationTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FlashyWorkbench.IntegrationTests.Services;

[Collection("PostgreSQL Integration")]
public sealed class FlashcardBulkServiceTests
{
    private readonly PostgreSqlFixture _database;

    public FlashcardBulkServiceTests(
        DatabaseFixture fixture)
    {
        _database = fixture.Database;
    }

    private static FlashcardBulkItemDto Select(
        Guid id,
        long version = 1)
    {
        return new FlashcardBulkItemDto
        {
            FlashcardId = id,

            ExpectedContentVersion = version
        };
    }

    [Fact]
    public async Task BulkArchive_UpdatesAllSelectedCards()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var cardA =
            await data.CreateFlashcardAsync(deckId);

        var cardB =
            await data.CreateFlashcardAsync(deckId);

        var result = await data.Bulk.ExecuteAsync(
            new FlashcardBulkRequestDto
            {
                Action = FlashcardBulkAction.Archive,

                Items = new[]
                {
                    Select(cardA),
                    Select(cardB)
                }
            });

        Assert.Equal(2, result.RequestedCount);
        Assert.Equal(2, result.ModifiedCount);
        Assert.Equal(0, result.UnchangedCount);

        Assert.Empty(
            await data.Flashcards.GetFlashcardsAsync());

        var archived =
            await data.Flashcards.GetFlashcardsAsync(true);

        Assert.Equal(2, archived.Count);

        Assert.All(archived, card =>
        {
            Assert.True(card.IsArchived);
            Assert.Equal(2L, card.ContentVersion);
        });
    }

    [Fact]
    public async Task StaleBulkRequest_RejectsEntireBatch()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var cardA =
            await data.CreateFlashcardAsync(deckId);

        var cardB =
            await data.CreateFlashcardAsync(deckId);

        await data.Flashcards.UpdateFlashcardAsync(
            cardB,
            new FlashcardFormDto
            {
                DeckId = deckId,

                Question = "Updated Question",

                Answer = "Updated Answer",

                ExpectedContentVersion = 1
            });

        await Assert.ThrowsAsync<
            DbUpdateConcurrencyException>(
                () => data.Bulk.ExecuteAsync(
                    new FlashcardBulkRequestDto
                    {
                        Action =
                            FlashcardBulkAction.Archive,

                        Items = new[]
                        {
                            Select(cardA, 1),
                            Select(cardB, 1)
                        }
                    }));

        var cards =
            await data.Flashcards.GetFlashcardsAsync();

        Assert.Equal(2, cards.Count);

        Assert.All(
            cards,
            card => Assert.False(card.IsArchived));

        Assert.Equal(
            1L,
            cards.Single(x => x.Id == cardA)
                .ContentVersion);

        Assert.Equal(
            2L,
            cards.Single(x => x.Id == cardB)
                .ContentVersion);

        Assert.Empty(
            await data.Flashcards.GetFlashcardsAsync(true));
    }

    [Fact]
    public async Task CrossUserBatch_RejectsEntireOperation()
    {
        var userA =
            await WorkbenchTestData.CreateAsync(_database);

        var userB =
            await WorkbenchTestData.CreateAsync(_database);

        var deckA = await userA.CreateDeckAsync();

        var deckB = await userB.CreateDeckAsync();

        var cardA =
            await userA.CreateFlashcardAsync(deckA);

        var cardB =
            await userB.CreateFlashcardAsync(deckB);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => userA.Bulk.ExecuteAsync(
                new FlashcardBulkRequestDto
                {
                    Action = FlashcardBulkAction.Archive,

                    Items = new[]
                    {
                        Select(cardA),
                        Select(cardB)
                    }
                }));

        var originalA = Assert.Single(
            await userA.Flashcards.GetFlashcardsAsync());

        var originalB = Assert.Single(
            await userB.Flashcards.GetFlashcardsAsync());

        Assert.Equal(1L, originalA.ContentVersion);
        Assert.Equal(1L, originalB.ContentVersion);

        Assert.False(originalA.IsArchived);
        Assert.False(originalB.IsArchived);
    }

    [Fact]
    public async Task AddExistingTag_DoesNotChangeVersion()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var tagId = await data.CreateTagAsync();

        var cardId = await data.CreateFlashcardAsync(
            deckId,
            tagIds: new[] { tagId });

        var original = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        var result = await data.Bulk.ExecuteAsync(
            new FlashcardBulkRequestDto
            {
                Action = FlashcardBulkAction.AddTags,

                Items = new[]
                {
                    Select(cardId)
                },

                TagIds = new[] { tagId }
            });

        Assert.Equal(1, result.RequestedCount);
        Assert.Equal(0, result.ModifiedCount);
        Assert.Equal(1, result.UnchangedCount);

        var card = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Equal(1L, card.ContentVersion);

        Assert.Equal(
            original.UpdatedAt,
            card.UpdatedAt);

        Assert.Single(card.Tags);
    }

    [Fact]
    public async Task ArchivedDestinationDeck_IsRejected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var source =
            await data.CreateDeckAsync("Source Deck");

        var destination =
            await data.CreateDeckAsync("Destination Deck");

        var cardId =
            await data.CreateFlashcardAsync(source);

        await data.Decks.ArchiveDeckAsync(destination);

        await Assert.ThrowsAsync<ArgumentException>(
            () => data.Bulk.ExecuteAsync(
                new FlashcardBulkRequestDto
                {
                    Action = FlashcardBulkAction.MoveDeck,

                    Items = new[]
                    {
                        Select(cardId)
                    },

                    TargetDeckId = destination
                }));

        var card = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Equal(source, card.DeckId);

        Assert.Equal(1L, card.ContentVersion);
    }

    [Fact]
    public async Task OversizedBatch_IsRejected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var items = Enumerable
            .Range(1, 101)
            .Select(_ => Select(Guid.NewGuid()))
            .ToArray();

        await Assert.ThrowsAsync<ArgumentException>(
            () => data.Bulk.ExecuteAsync(
                new FlashcardBulkRequestDto
                {
                    Action = FlashcardBulkAction.Archive,

                    Items = items
                }));
    }
}