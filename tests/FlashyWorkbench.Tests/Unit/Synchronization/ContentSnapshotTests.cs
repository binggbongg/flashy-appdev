using System.Text.Json;
using FlashyWorkbench.Core.DTOs.Synchronization;
using FlashyWorkbench.Core.Services.Synchronization;
using Xunit;

namespace FlashyWorkbench.Tests.Unit.Synchronization;

public sealed class ContentSnapshotTests
{
    private readonly ContentSnapshotService _service =
        new();

    private static FlashcardSnapshotDto CreateSnapshot(
        string question = "What is CRUD?",
        string answer = "Create, Read, Update, Delete",
        string? explanation = null,
        string deckName = "Programming",
        string[]? tags = null,
        int schemaVersion = 1)
    {
        return new FlashcardSnapshotDto
        {
            SchemaVersion = schemaVersion,
            Question = question,
            Answer = answer,
            Explanation = explanation,
            DeckName = deckName,

            Tags = tags ?? Array.Empty<string>()
        };
    }

    [Fact]
    public void Normalize_SortsAndDeduplicatesTags()
    {
        var snapshot = CreateSnapshot(
            tags: new[]
            {
                "SQL",
                "Programming",
                " SQL ",
                "Algorithms"
            });

        var normalized =
            _service.Normalize(snapshot);

        Assert.Equal(
            new[]
            {
                "Algorithms",
                "Programming",
                "SQL"
            },
            normalized.Tags);
    }

    [Fact]
    public void DifferentTagOrder_HasEquivalentContent()
    {
        var first = CreateSnapshot(
            tags: new[] { "SQL", "Programming" });

        var second = CreateSnapshot(
            tags: new[] { "Programming", "SQL" });

        Assert.True(
            _service.ContentEquals(first, second));
    }

    [Fact]
    public void DifferentLineEndings_AreEquivalent()
    {
        var first = CreateSnapshot(
            answer: "Line 1\r\nLine 2");

        var second = CreateSnapshot(
            answer: "Line 1\nLine 2");

        Assert.True(
            _service.ContentEquals(first, second));
    }

    [Fact]
    public void EmptyExplanation_IsNormalizedToNull()
    {
        var snapshot = CreateSnapshot(
            explanation: "   ");

        var normalized =
            _service.Normalize(snapshot);

        Assert.Null(normalized.Explanation);
    }

    [Fact]
    public void QuestionAndAnswerWhitespace_IsPreserved()
    {
        var snapshot = CreateSnapshot(
            question: "  Example question  ",
            answer: "    return true;");

        var normalized =
            _service.Normalize(snapshot);

        Assert.Equal(
            "  Example question  ",
            normalized.Question);

        Assert.Equal(
            "    return true;",
            normalized.Answer);
    }

    [Fact]
    public void CapitalizationDifferences_AreDetected()
    {
        var first = CreateSnapshot(
            answer: "Hello");

        var second = CreateSnapshot(
            answer: "hello");

        Assert.False(
            _service.ContentEquals(first, second));
    }

    [Fact]
    public void SerializeDeserialize_PreservesContent()
    {
        var original = CreateSnapshot(
            explanation: "Database operations",
            tags: new[] { "SQL", "Programming" });

        var json = _service.Serialize(original);

        var restored = _service.Deserialize(json);

        Assert.True(
            _service.ContentEquals(
                original,
                restored));

        Assert.Equal(
            json,
            _service.Serialize(restored));
    }

    [Fact]
    public void Deserialize_MissingRequiredFields_IsRejected()
    {
        var json = "{}";

        Assert.Throws<JsonException>(
            () => _service.Deserialize(json));
    }

    [Fact]
    public void UnsupportedSchemaVersion_IsRejected()
    {
        var snapshot = CreateSnapshot(
            schemaVersion: 99);

        Assert.Throws<ArgumentException>(
            () => _service.Normalize(snapshot));
    }

    [Fact]
    public void EmptyQuestion_IsRejected()
    {
        var snapshot = CreateSnapshot(
            question: "   ");

        Assert.Throws<ArgumentException>(
            () => _service.Normalize(snapshot));
    }
}