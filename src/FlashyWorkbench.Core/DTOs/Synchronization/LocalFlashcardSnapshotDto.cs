namespace FlashyWorkbench.Core.DTOs.Synchronization;

public sealed class LocalFlashcardSnapshotDto
{
    public Guid FlashcardId { get; init; }

    public Guid DeckId { get; init; }

    public long ContentVersion { get; init; }

    public bool IsArchived { get; init; }

    public bool IsDeckArchived { get; init; }

    public bool IsEffectivelyArchived =>
        IsArchived || IsDeckArchived;

    public DateTime UpdatedAt { get; init; }

    public FlashcardSnapshotDto Content { get; init; }
        = new();
}