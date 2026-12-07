using FlashyWorkbench.Core.DTOs.Tags;
using FlashyWorkbench.IntegrationTests.Fixtures;
using Xunit;

namespace FlashyWorkbench.IntegrationTests.Services;

[Collection("PostgreSQL Integration")]
public sealed class TagServiceTests
{
    private readonly PostgreSqlFixture _database;

    public TagServiceTests(DatabaseFixture fixture)
    {
        _database = fixture.Database;
    }

    [Fact]
    public async Task DuplicateTagName_IsRejected()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        await data.CreateTagAsync("Programming");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => data.CreateTagAsync("Programming"));

        Assert.Single(
            await data.Tags.GetTagsAsync());
    }

    [Fact]
    public async Task CrossUserTagAssignment_IsRejected()
    {
        var userA =
            await WorkbenchTestData.CreateAsync(_database);

        var userB =
            await WorkbenchTestData.CreateAsync(_database);

        var foreignTag =
            await userA.CreateTagAsync();

        var deckId =
            await userB.CreateDeckAsync();

        await Assert.ThrowsAsync<ArgumentException>(
            () => userB.CreateFlashcardAsync(
                deckId,
                tagIds: new[] { foreignTag }));

        Assert.Empty(
            await userB.Flashcards.GetFlashcardsAsync());
    }

    [Fact]
    public async Task RenameTag_IncrementsAffectedVersions()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var tagId =
            await data.CreateTagAsync("SQL");

        await data.CreateFlashcardAsync(
            deckId,
            tagIds: new[] { tagId });

        await data.Tags.RenameTagAsync(
            tagId,
            new TagFormDto
            {
                Name = "Database Queries"
            });

        var card = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Equal(2L, card.ContentVersion);

        var tag = Assert.Single(card.Tags);

        Assert.Equal(
            "Database Queries",
            tag.Name);

        Assert.Equal(tagId, tag.Id);
    }

    [Fact]
    public async Task DeleteTag_PreservesFlashcards()
    {
        var data =
            await WorkbenchTestData.CreateAsync(_database);

        var deckId = await data.CreateDeckAsync();

        var tagId = await data.CreateTagAsync();

        var cardId = await data.CreateFlashcardAsync(
            deckId,
            tagIds: new[] { tagId });

        await data.Tags.DeleteTagAsync(tagId);

        Assert.Empty(
            await data.Tags.GetTagsAsync());

        var card = Assert.Single(
            await data.Flashcards.GetFlashcardsAsync());

        Assert.Equal(cardId, card.Id);
        Assert.Empty(card.Tags);
        Assert.Equal(2L, card.ContentVersion);
    }

    [Fact]
    public async Task AnotherUsersTag_CannotBeDeleted()
    {
        var userA =
            await WorkbenchTestData.CreateAsync(_database);

        var userB =
            await WorkbenchTestData.CreateAsync(_database);

        var tagId = await userA.CreateTagAsync();

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => userB.Tags.DeleteTagAsync(tagId));

        Assert.Single(
            await userA.Tags.GetTagsAsync());
    }
}