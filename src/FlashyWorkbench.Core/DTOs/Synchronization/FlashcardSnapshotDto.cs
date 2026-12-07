using System.Text.Json.Serialization;

namespace FlashyWorkbench.Core.DTOs.Synchronization;

public sealed class FlashcardSnapshotDto
{
    [JsonRequired]
    public int SchemaVersion { get; init; } = 1;

    [JsonRequired]
    public string Question { get; init; }
        = string.Empty;

    [JsonRequired]
    public string Answer { get; init; }
        = string.Empty;

    [JsonRequired]
    public string? Explanation { get; init; }

    [JsonRequired]
    public string DeckName { get; init; }
        = string.Empty;

    [JsonRequired]
    public IReadOnlyList<string> Tags { get; init; }
        = Array.Empty<string>();
}