using System.Text.Json;
using System.Text.Json.Serialization;
using FlashyWorkbench.Core.DTOs.Synchronization;

namespace FlashyWorkbench.Core.Services.Synchronization;

public sealed class ContentSnapshotService
{
    public const int CurrentSchemaVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            PropertyNamingPolicy =
                JsonNamingPolicy.CamelCase,

            PropertyNameCaseInsensitive = false,

            WriteIndented = false,

            UnmappedMemberHandling =
                JsonUnmappedMemberHandling.Disallow
        };

    // ============================
    // Normalize snapshot
    // ============================

    public FlashcardSnapshotDto Normalize(
        FlashcardSnapshotDto snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        if (snapshot.SchemaVersion !=
            CurrentSchemaVersion)
        {
            throw new ArgumentException(
                "Unsupported snapshot schema version.");
        }

        var question = NormalizeLineEndings(
            snapshot.Question ?? string.Empty);

        var answer = NormalizeLineEndings(
            snapshot.Answer ?? string.Empty);

        var explanation = snapshot.Explanation is null
            ? null
            : NormalizeLineEndings(snapshot.Explanation);

        var deckName =
            snapshot.DeckName?.Trim()
            ?? string.Empty;

        // Validate study content.

        if (string.IsNullOrWhiteSpace(question)
            || question.Length > 10000)
        {
            throw new ArgumentException(
                "Snapshot question is invalid.");
        }

        if (string.IsNullOrWhiteSpace(answer)
            || answer.Length > 10000)
        {
            throw new ArgumentException(
                "Snapshot answer is invalid.");
        }

        if (explanation is { Length: > 20000 })
        {
            throw new ArgumentException(
                "Snapshot explanation is too long.");
        }

        if (string.IsNullOrWhiteSpace(explanation))
        {
            explanation = null;
        }

        if (string.IsNullOrWhiteSpace(deckName)
            || deckName.Length > 150)
        {
            throw new ArgumentException(
                "Snapshot deck name is invalid.");
        }

        // Validate and normalize tags.

        if (snapshot.Tags is null)
        {
            throw new ArgumentException(
                "Snapshot tags are invalid.");
        }

        var normalizedTags = new HashSet<string>(
            StringComparer.Ordinal);

        foreach (var rawTag in snapshot.Tags)
        {
            var tag = rawTag?.Trim()
                ?? string.Empty;

            if (string.IsNullOrWhiteSpace(tag)
                || tag.Length > 100)
            {
                throw new ArgumentException(
                    "Snapshot contains an invalid tag.");
            }

            normalizedTags.Add(tag);

            if (normalizedTags.Count > 100)
            {
                throw new ArgumentException(
                    "Snapshot exceeds the maximum of 100 tags.");
            }
        }

        var orderedTags = normalizedTags
            .OrderBy(
                x => x,
                StringComparer.Ordinal)
            .ToArray();

        return new FlashcardSnapshotDto
        {
            SchemaVersion = CurrentSchemaVersion,

            Question = question,

            Answer = answer,

            Explanation = explanation,

            DeckName = deckName,

            Tags = orderedTags
        };
    }

    // ============================
    // Serialize snapshot
    // ============================

    public string Serialize(
        FlashcardSnapshotDto snapshot)
    {
        var normalized = Normalize(snapshot);

        return JsonSerializer.Serialize(
            normalized,
            JsonOptions);
    }

    // ============================
    // Deserialize snapshot
    // ============================

    public FlashcardSnapshotDto Deserialize(
        string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new ArgumentException(
                "Snapshot JSON is required.",
                nameof(json));
        }

        var snapshot =
            JsonSerializer.Deserialize<FlashcardSnapshotDto>(
                json,
                JsonOptions);

        if (snapshot is null)
        {
            throw new JsonException(
                "Snapshot JSON cannot be null.");
        }

        return Normalize(snapshot);
    }

    // ============================
    // Compare normalized content
    // ============================

    public bool ContentEquals(
        FlashcardSnapshotDto first,
        FlashcardSnapshotDto second)
    {
        var left = Normalize(first);
        var right = Normalize(second);

        return left.SchemaVersion ==
                   right.SchemaVersion

            && string.Equals(
                left.Question,
                right.Question,
                StringComparison.Ordinal)

            && string.Equals(
                left.Answer,
                right.Answer,
                StringComparison.Ordinal)

            && string.Equals(
                left.Explanation,
                right.Explanation,
                StringComparison.Ordinal)

            && string.Equals(
                left.DeckName,
                right.DeckName,
                StringComparison.Ordinal)

            && left.Tags.SequenceEqual(
                right.Tags,
                StringComparer.Ordinal);
    }

    private static string NormalizeLineEndings(
        string value)
    {
        return value
            .Replace("\r\n", "\n")
            .Replace("\r", "\n");
    }
}