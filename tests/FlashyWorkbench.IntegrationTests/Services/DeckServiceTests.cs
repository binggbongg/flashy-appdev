using FlashyWorkbench.Core.DTOs.Decks;
using FlashyWorkbench.Infrastructure.Services;
using FlashyWorkbench.IntegrationTests.Fixtures;
using Xunit;

namespace FlashyWorkbench.IntegrationTests.Services;

[Collection("PostgreSQL Integration")]
public sealed class DeckServiceTests
{
    private readonly PostgreSqlFixture _database;

    public DeckServiceTests(DatabaseFixture fixture)
    {
        _database = fixture.Database;
    }

    private DeckService CreateService(Guid? userId)
    {
        return new DeckService(
            _database.Factory,
            new TestCurrentUserService(userId));
    }

    [Fact]
    public async Task CreateDeck_PersistsRecord()
    {
        var userId =
            await _database.CreateUserAsync();

        var service = CreateService(userId);

        var deckId = await service.CreateDeckAsync(
            new DeckFormDto
            {
                Name = "Programming",
                Description = "Test deck"
            });

        var decks = await service.GetDecksAsync();

        var deck = Assert.Single(decks);

        Assert.Equal(deckId, deck.Id);
        Assert.Equal("Programming", deck.Name);
        Assert.Equal("Test deck", deck.Description);
        Assert.False(deck.IsArchived);
    }

    [Fact]
    public async Task DuplicateDeckName_IsRejected()
    {
        var userId =
            await _database.CreateUserAsync();

        var service = CreateService(userId);

        var form = new DeckFormDto
        {
            Name = "Programming"
        };

        await service.CreateDeckAsync(form);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateDeckAsync(form));

        Assert.Single(
            await service.GetDecksAsync());
    }

    [Fact]
    public async Task AnotherUsersDeck_CannotBeUpdated()
    {
        var userA =
            await _database.CreateUserAsync();

        var userB =
            await _database.CreateUserAsync();

        var serviceA = CreateService(userA);
        var serviceB = CreateService(userB);

        var deckId = await serviceA.CreateDeckAsync(
            new DeckFormDto
            {
                Name = "Private Deck"
            });

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => serviceB.UpdateDeckAsync(
                deckId,
                new DeckFormDto
                {
                    Name = "Unauthorized Change"
                }));

        var decks = await serviceA.GetDecksAsync();

        Assert.Equal(
            "Private Deck",
            Assert.Single(decks).Name);

        Assert.Empty(
            await serviceB.GetDecksAsync());
    }

    [Fact]
    public async Task ArchiveAndRestore_PreservesDeck()
    {
        var userId =
            await _database.CreateUserAsync();

        var service = CreateService(userId);

        var deckId = await service.CreateDeckAsync(
            new DeckFormDto
            {
                Name = "Archive Test"
            });

        await service.ArchiveDeckAsync(deckId);

        Assert.Empty(
            await service.GetDecksAsync());

        var archived = Assert.Single(
            await service.GetDecksAsync(true));

        Assert.Equal(deckId, archived.Id);
        Assert.True(archived.IsArchived);

        await service.RestoreDeckAsync(deckId);

        var restored = Assert.Single(
            await service.GetDecksAsync());

        Assert.Equal(deckId, restored.Id);
        Assert.False(restored.IsArchived);

        Assert.Empty(
            await service.GetDecksAsync(true));
    }

    [Fact]
    public async Task UnauthenticatedUser_IsRejected()
    {
        var service = CreateService(null);

        await Assert.ThrowsAsync<
            UnauthorizedAccessException>(
                () => service.GetDecksAsync());
    }
}