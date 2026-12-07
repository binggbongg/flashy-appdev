namespace FlashyWorkbench.Core.DTOs.Flashcards;

public sealed class FlashcardBulkItemDto
{
    public Guid FlashcardId { get; init; }

    public long ExpectedContentVersion { get; init; }
}