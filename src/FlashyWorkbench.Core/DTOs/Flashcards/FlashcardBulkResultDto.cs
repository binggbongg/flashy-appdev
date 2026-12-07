namespace FlashyWorkbench.Core.DTOs.Flashcards;

public sealed class FlashcardBulkResultDto
{
    public int RequestedCount { get; init; }

    public int ModifiedCount { get; init; }

    public int UnchangedCount { get; init; }
}