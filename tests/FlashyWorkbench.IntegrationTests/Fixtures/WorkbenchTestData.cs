using FlashyWorkbench.Core.DTOs.Decks;
using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.Core.DTOs.Tags;
using FlashyWorkbench.Infrastructure.Services;

namespace FlashyWorkbench.IntegrationTests.Fixtures;

public sealed class WorkbenchTestData
{
    public Guid UserId { get; }

    public DeckService Decks { get; }

    public FlashcardService Flashcards { get; }

    public TagService Tags { get; }

    public FlashcardBulkService Bulk { get; }

    private WorkbenchTestData(
        PostgreSqlFixture database,
        Guid userId)
    {
        UserId = userId;

        var currentUser =
            new TestCurrentUserService(userId);

        Decks = new DeckService(
            database.Factory,
            currentUser);

        Flashcards = new FlashcardService(
            database.Factory,
            currentUser);

        Tags = new TagService(
            database.Factory,
            currentUser);

        Bulk = new FlashcardBulkService(
            database.Factory,
            currentUser);
    }

    public static async Task<WorkbenchTestData>
        CreateAsync(PostgreSqlFixture database)
    {
        var userId =
            await database.CreateUserAsync();

        return new WorkbenchTestData(
            database,
            userId);
    }

    public Task<Guid> CreateDeckAsync(
        string name = "Test Deck")
    {
        return Decks.CreateDeckAsync(
            new DeckFormDto
            {
                Name = name
            });
    }

    public Task<Guid> CreateTagAsync(
        string name = "Test Tag")
    {
        return Tags.CreateTagAsync(
            new TagFormDto
            {
                Name = name
            });
    }

    public Task<Guid> CreateFlashcardAsync(
        Guid deckId,
        string question = "Test Question",
        string answer = "Test Answer",
        IEnumerable<Guid>? tagIds = null)
    {
        return Flashcards.CreateFlashcardAsync(
            new FlashcardFormDto
            {
                DeckId = deckId,

                Question = question,

                Answer = answer,

                TagIds = tagIds?.ToList()
                    ?? new List<Guid>()
            });
    }
}