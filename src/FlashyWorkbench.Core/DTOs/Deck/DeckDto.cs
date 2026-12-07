namespace FlashyWorkbench.Core.DTOs.Decks;

public sealed class DeckDto
{
    public Guid Id { get; init; }

    public string Name { get; init; }
        = string.Empty;

    public string? Description { get; init; }

    public bool IsArchived { get; init; }

    public int FlashcardCount { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }
}