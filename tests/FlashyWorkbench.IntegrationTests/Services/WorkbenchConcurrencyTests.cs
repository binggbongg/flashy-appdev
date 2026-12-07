using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.Infrastructure.Persistence;
using FlashyWorkbench.IntegrationTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FlashyWorkbench.IntegrationTests.Services;

[Collection("PostgreSQL Integration")]
public sealed class WorkbenchConcurrencyTests
{
    private readonly PostgreSqlFixture _database;

    public WorkbenchConcurrencyTests(
        DatabaseFixture fixture)
    {
        _database = fixture.Database;
    }

    [Fact]
    public async Task ConcurrentEdits_OnlyOneSucceeds()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var cardId =
            await data.CreateFlashcardAsync(deckId);

        async Task<bool> TryUpdateAsync(string question)
        {
            try
            {
                await data.Flashcards.UpdateFlashcardAsync(
                    cardId,
                    new FlashcardFormDto
                    {
                        DeckId = deckId,

                        Question = question,

                        Answer = "Updated Answer",

                        ExpectedContentVersion = 1
                    });

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        var results = await Task.WhenAll(
            TryUpdateAsync("Update A"),
            TryUpdateAsync("Update B"));

        Assert.Single(results, x => x);

        Assert.Single(results, x => !x);

        var card = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Equal(2L, card.ContentVersion);

        Assert.Contains(
            card.Question,
            new[] { "Update A", "Update B" });
    }

    [Fact]
    public async Task SameUserWrite_WaitsForExistingLock()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        await using var db =
            _database.Factory.CreateDbContext();

        await using var transaction =
            await WorkbenchWriteLock.BeginAsync(
                db,
                data.UserId);

        using var cts =
            new CancellationTokenSource(
                TimeSpan.FromSeconds(15));

        var pendingWrite =
            data.Decks.CreateDeckAsync(
                new FlashyWorkbench.Core.DTOs.Decks
                    .DeckFormDto
                {
                    Name = "Waiting Deck"
                },
                cts.Token);

        try
        {
            var completed = await Task.WhenAny(
                pendingWrite,
                Task.Delay(250));

            Assert.NotSame(
                pendingWrite,
                completed);
        }
        finally
        {
            await transaction.RollbackAsync();
        }

        await pendingWrite.WaitAsync(
            TimeSpan.FromSeconds(10));

        Assert.Single(
            await data.Decks.GetDecksAsync());
    }

    [Fact]
    public async Task DifferentUsers_CanWriteIndependently()
    {
        var userA =
            await WorkbenchTestData.CreateAsync(_database);

        var userB =
            await WorkbenchTestData.CreateAsync(_database);

        await using var db =
            _database.Factory.CreateDbContext();

        await using var transaction =
            await WorkbenchWriteLock.BeginAsync(
                db,
                userA.UserId);

        using var cts =
            new CancellationTokenSource(
                TimeSpan.FromSeconds(10));

        try
        {
            await userB.Decks.CreateDeckAsync(
                new FlashyWorkbench.Core.DTOs.Decks
                    .DeckFormDto
                {
                    Name = "Independent Deck"
                },
                cts.Token);

            Assert.Single(
                await userB.Decks.GetDecksAsync());
        }
        finally
        {
            await transaction.RollbackAsync();
        }
    }

    [Fact]
    public async Task WaitingFlashcardCreation_SeesArchivedDeck()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        await using var db =
            _database.Factory.CreateDbContext();

        await using var transaction =
            await WorkbenchWriteLock.BeginAsync(
                db,
                data.UserId);

        var deck = await db.Decks.SingleAsync(
            x => x.Id == deckId
                 && x.UserId == data.UserId);

        deck.IsArchived = true;
        deck.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        using var cts =
            new CancellationTokenSource(
                TimeSpan.FromSeconds(15));

        var pendingCreation =
            data.Flashcards.CreateFlashcardAsync(
                new FlashcardFormDto
                {
                    DeckId = deckId,

                    Question = "Concurrent Creation",

                    Answer = "Should be rejected"
                },
                cts.Token);

        try
        {
            var completed = await Task.WhenAny(
                pendingCreation,
                Task.Delay(250));

            Assert.NotSame(
                pendingCreation,
                completed);
        }
        finally
        {
            await transaction.CommitAsync();
        }

        await Assert.ThrowsAsync<ArgumentException>(
            async () =>
            {
                await pendingCreation.WaitAsync(
                    TimeSpan.FromSeconds(10));
            });

        await using var verificationDb =
            _database.Factory.CreateDbContext();

        var cardCount =
            await verificationDb.Flashcards.CountAsync(
                x => x.UserId == data.UserId);

        Assert.Equal(0, cardCount);
    }
}