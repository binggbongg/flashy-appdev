using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.IntegrationTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FlashyWorkbench.IntegrationTests.Services;

[Collection("PostgreSQL Integration")]
public sealed class FlashcardServiceTests
{
    private readonly PostgreSqlFixture _database;

    public FlashcardServiceTests(DatabaseFixture fixture)
    {
        _database = fixture.Database;
    }

    [Fact]
    public async Task CreateFlashcard_StartsAtVersionOne()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var cardId = await data.CreateFlashcardAsync(
            deckId);

        var card = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Equal(cardId, card.Id);
        Assert.Equal(deckId, card.DeckId);
        Assert.Equal(1L, card.ContentVersion);
    }

    [Fact]
    public async Task UpdateFlashcard_IncrementsVersion()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(deckId);

        await data.Flashcards.UpdateFlashcardAsync(
            cardId,
            new FlashcardFormDto
            {
                DeckId = deckId,

                Question = "Updated Question",

                Answer = "Updated Answer",

                ExpectedContentVersion = 1
            });

        var card = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Equal(2L, card.ContentVersion);

        Assert.Equal(
            "Updated Question",
            card.Question);

        Assert.Equal(
            "Updated Answer",
            card.Answer);
    }

    [Fact]
    public async Task UnchangedFlashcard_RetainsVersion()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(deckId);

        var original = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        await data.Flashcards.UpdateFlashcardAsync(
            cardId,
            new FlashcardFormDto
            {
                DeckId = deckId,

                Question = "Test Question",

                Answer = "Test Answer",

                ExpectedContentVersion = 1
            });

        var card = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Equal(1L, card.ContentVersion);

        Assert.Equal(
            original.UpdatedAt,
            card.UpdatedAt);
    }

    [Fact]
    public async Task StaleUpdate_IsRejected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(deckId);

        await data.Flashcards.UpdateFlashcardAsync(
            cardId,
            new FlashcardFormDto
            {
                DeckId = deckId,

                Question = "First Update",

                Answer = "Saved Answer",

                ExpectedContentVersion = 1
            });

        await Assert.ThrowsAsync<
            DbUpdateConcurrencyException>(
                () => data.Flashcards.UpdateFlashcardAsync(
                    cardId,
                    new FlashcardFormDto
                    {
                        DeckId = deckId,

                        Question = "Stale Update",

                        Answer = "Stale Answer",

                        ExpectedContentVersion = 1
                    }));

        var card = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Equal("First Update", card.Question);
        Assert.Equal("Saved Answer", card.Answer);
        Assert.Equal(2L, card.ContentVersion);
    }

    [Fact]
    public async Task CrossUserDeckAssignment_IsRejected()
    {
        var userA =
            await WorkbenchTestData.CreateAsync(_database);

        var userB =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await userA.CreateDeckAsync();

        await Assert.ThrowsAsync<ArgumentException>(
            () => userB.CreateFlashcardAsync(deckId));

        Assert.Empty(
            await userB.Flashcards.GetFlashcardsAsync());
    }

    [Fact]
    public async Task CrossUserFlashcardUpdate_IsRejected()
    {
        var userA =
            await WorkbenchTestData.CreateAsync(_database);

        var userB =
            await WorkbenchTestData.CreateAsync(_database);

        var deckA = await userA.CreateDeckAsync();

        var deckB = await userB.CreateDeckAsync();

        var cardId =
            await userA.CreateFlashcardAsync(deckA);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => userB.Flashcards.UpdateFlashcardAsync(
                cardId,
                new FlashcardFormDto
                {
                    DeckId = deckB,

                    Question = "Unauthorized Question",

                    Answer = "Unauthorized Answer",

                    ExpectedContentVersion = 1
                }));

        Assert.Empty(
            await userB.Flashcards.GetFlashcardsAsync());

        var original = Assert.Single(
            await userA.Flashcards.GetFlashcardsAsync());

        Assert.Equal(
            "Test Question",
            original.Question);

        Assert.Equal(1L, original.ContentVersion);
    }

    [Fact]
    public async Task ArchivedDeck_HidesActiveCards()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(deckId);

        await data.Decks.ArchiveDeckAsync(deckId);

        Assert.Empty(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Empty(
            await data.Flashcards.GetFlashcardsAsync(true));

        await data.Decks.RestoreDeckAsync(deckId);

        var restored = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Equal(cardId, restored.Id);

        Assert.Equal(1L, restored.ContentVersion);
    }

    [Fact]
    public async Task RestoreCard_InArchivedDeck_IsRejected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(deckId);

        await data.Flashcards.ArchiveFlashcardAsync(
            cardId, 1);

        await data.Decks.ArchiveDeckAsync(deckId);

        await Assert.ThrowsAsync<ArgumentException>(
            () => data.Flashcards.RestoreFlashcardAsync(
                cardId, 2));

        var archived = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync(true));

        Assert.True(archived.IsArchived);
        Assert.Equal(2L, archived.ContentVersion);
    }
}