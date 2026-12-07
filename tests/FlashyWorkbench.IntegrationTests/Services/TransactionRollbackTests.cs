using FlashyWorkbench.Infrastructure.Persistence;
using FlashyWorkbench.IntegrationTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FlashyWorkbench.IntegrationTests.Services;

[Collection("PostgreSQL Integration")]
public sealed class TransactionRollbackTests
{
    private readonly PostgreSqlFixture _database;

    public TransactionRollbackTests(
        DatabaseFixture fixture)
    {
        _database = fixture.Database;
    }

    [Fact]
    public async Task FailedSecondSave_RollsBackFirstSave()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckA =
            await data.CreateDeckAsync("Deck A");

        var deckB =
            await data.CreateDeckAsync("Deck B");

        var cardId =
            await data.CreateFlashcardAsync(deckA);

        await using (var db =
            _database.Factory.CreateDbContext())
        {
            await using var transaction =
                await WorkbenchWriteLock.BeginAsync(
                    db,
                    data.UserId);

            var flashcard =
                await db.Flashcards.SingleAsync(
                    x => x.Id == cardId
                         && x.UserId == data.UserId);

            // First database write succeeds.

            flashcard.Question = "Uncommitted Question";

            flashcard.ContentVersion++;

            flashcard.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();

            var savedVersion =
                await db.Flashcards
                    .AsNoTracking()
                    .Where(x => x.Id == cardId)
                    .Select(x => x.ContentVersion)
                    .SingleAsync();

            Assert.Equal(2L, savedVersion);

            // Second database write fails.
            // Deck names must be unique per user.

            var secondDeck =
                await db.Decks.SingleAsync(
                    x => x.Id == deckB
                         && x.UserId == data.UserId);

            secondDeck.Name = "Deck A";

            await Assert.ThrowsAsync<DbUpdateException>(
                async () =>
                {
                    await db.SaveChangesAsync();
                });

            // Intentionally do not commit.
            // Disposal rolls back the entire transaction.
        }

        // Verify through a fresh database context.

        await using var verificationDb =
            _database.Factory.CreateDbContext();

        var originalCard =
            await verificationDb.Flashcards
                .AsNoTracking()
                .SingleAsync(
                    x => x.Id == cardId
                         && x.UserId == data.UserId);

        var originalDeck =
            await verificationDb.Decks
                .AsNoTracking()
                .SingleAsync(
                    x => x.Id == deckB
                         && x.UserId == data.UserId);

        Assert.Equal(
            "Test Question",
            originalCard.Question);

        Assert.Equal(
            1L,
            originalCard.ContentVersion);

        Assert.Equal(
            "Deck B",
            originalDeck.Name);
    }

    [Fact]
    public async Task Rollback_ReleasesWorkbenchLock()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        await using (var db =
            _database.Factory.CreateDbContext())
        {
            await using var transaction =
                await WorkbenchWriteLock.BeginAsync(
                    db,
                    data.UserId);

            await transaction.RollbackAsync();
        }

        using var cts =
            new CancellationTokenSource(
                TimeSpan.FromSeconds(10));

        await data.Decks.CreateDeckAsync(
            new FlashyWorkbench.Core.DTOs.Decks
                .DeckFormDto
            {
                Name = "After Rollback"
            },
            cts.Token);

        Assert.Single(
            await data.Decks.GetDecksAsync());
    }
}