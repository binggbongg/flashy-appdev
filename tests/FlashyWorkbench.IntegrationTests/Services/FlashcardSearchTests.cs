using System.Diagnostics;
using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.IntegrationTests.Fixtures;
using Xunit;

namespace FlashyWorkbench.IntegrationTests.Services;

[Collection("PostgreSQL Integration")]
public sealed class FlashcardSearchTests
{
    private readonly PostgreSqlFixture _database;

    public FlashcardSearchTests(DatabaseFixture fixture)
    {
        _database = fixture.Database;
    }

    [Fact]
    public async Task Search_IsCaseInsensitive()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        await data.CreateFlashcardAsync(
            deckId,
            "What is PostgreSQL?",
            "A relational database");

        var result =
            await data.Flashcards.SearchFlashcardsAsync(
                new FlashcardQueryDto
                {
                    SearchTerm = "postgresql"
                });

        Assert.Equal(1, result.TotalCount);

        Assert.Single(result.Items);
    }

    [Fact]
    public async Task Search_TreatsWildcardsLiterally()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        await data.CreateFlashcardAsync(
            deckId, "user_id");

        await data.CreateFlashcardAsync(
            deckId, "userXid");

        var result =
            await data.Flashcards.SearchFlashcardsAsync(
                new FlashcardQueryDto
                {
                    SearchTerm = "user_id"
                });

        var card = Assert.Single(result.Items);

        Assert.Equal("user_id", card.Question);
    }

    [Fact]
    public async Task Pagination_ReturnsCorrectPage()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        for (var i = 1; i <= 12; i++)
        {
            await data.CreateFlashcardAsync(
                deckId,
                $"Question {i}");
        }

        var result =
            await data.Flashcards.SearchFlashcardsAsync(
                new FlashcardQueryDto
                {
                    PageNumber = 2,
                    PageSize = 10
                });

        Assert.Equal(12, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(2, result.Items.Count);

        Assert.Equal(11, result.FirstItemNumber);
        Assert.Equal(12, result.LastItemNumber);

        Assert.False(result.HasNextPage);
        Assert.True(result.HasPreviousPage);
    }

    [Fact]
    public async Task InvalidPage_IsCorrected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        await data.CreateFlashcardAsync(deckId);

        var result =
            await data.Flashcards.SearchFlashcardsAsync(
                new FlashcardQueryDto
                {
                    PageNumber = 999,
                    PageSize = 10
                });

        Assert.Equal(1, result.PageNumber);

        Assert.Single(result.Items);
    }

    [Fact]
    public async Task Search_DoesNotExposeOtherUsersCards()
    {
        var userA =
            await WorkbenchTestData.CreateAsync(_database);

        var userB =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await userA.CreateDeckAsync();

        await userA.CreateFlashcardAsync(
            deckId,
            "ACCOUNT_A_PRIVATE_TEST");

        var result =
            await userB.Flashcards.SearchFlashcardsAsync(
                new FlashcardQueryDto
                {
                    SearchTerm = "ACCOUNT_A_PRIVATE_TEST"
                });

        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task Search_CombinesDeckAndTagFilters()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckA =
            await data.CreateDeckAsync("Deck A");

        var deckB =
            await data.CreateDeckAsync("Deck B");

        var tagId = await data.CreateTagAsync();

        await data.CreateFlashcardAsync(
            deckA,
            "Matching Card",
            tagIds: new[] { tagId });

        await data.CreateFlashcardAsync(
            deckA,
            "Wrong Tag");

        await data.CreateFlashcardAsync(
            deckB,
            "Wrong Deck",
            tagIds: new[] { tagId });

        var result =
            await data.Flashcards.SearchFlashcardsAsync(
                new FlashcardQueryDto
                {
                    DeckId = deckA,

                    TagId = tagId
                });

        Assert.Equal(1, result.TotalCount);

        Assert.Equal(
            "Matching Card",
            Assert.Single(result.Items).Question);
    }

    [Fact]
    public async Task LargeCollection_ReturnsBoundedPage()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        await using var db =
            _database.Factory.CreateDbContext();

        var now = DateTime.UtcNow;

        var cards = Enumerable
            .Range(1, 1000)
            .Select(i => new Flashcard
            {
                Id = Guid.NewGuid(),

                UserId = data.UserId,

                DeckId = deckId,

                Question = $"Performance Question {i}",

                Answer = $"Performance Answer {i}",

                ContentVersion = 1,

                IsArchived = false,

                CreatedAt = now,

                UpdatedAt = now
            });

        db.Flashcards.AddRange(cards);

        await db.SaveChangesAsync();

        var stopwatch = Stopwatch.StartNew();

        var result =
            await data.Flashcards.SearchFlashcardsAsync(
                new FlashcardQueryDto
                {
                    SearchTerm = "Performance",

                    PageNumber = 1,

                    PageSize = 25
                });

        stopwatch.Stop();

        Assert.Equal(1000, result.TotalCount);

        Assert.Equal(25, result.Items.Count);

        Assert.Equal(40, result.TotalPages);

        Console.WriteLine(
            $"Search completed in " +
            $"{stopwatch.ElapsedMilliseconds} ms");
    }
}