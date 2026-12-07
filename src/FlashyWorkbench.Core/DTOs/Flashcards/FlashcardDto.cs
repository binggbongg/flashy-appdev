namespace FlashyWorkbench.Core.DTOs.Flashcards;

public sealed class FlashcardDto
{
    public Guid Id { get; init; }

    public Guid DeckId { get; init; }

    public string DeckName { get; init; }
        = string.Empty;

    public bool IsDeckArchived { get; init; }

    public string Question { get; init; }
        = string.Empty;

    public string Answer { get; init; }
        = string.Empty;

    public string? Explanation { get; init; }

    public long ContentVersion { get; init; }

    public bool IsArchived { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }
}