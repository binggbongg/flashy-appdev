namespace FlashyWorkbench.Core.Entities.Flashcards;

public class Flashcard
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid DeckId { get; set; }

    public string Question { get; set; } = string.Empty;

    public string Answer { get; set; } = string.Empty;

    public string? Explanation { get; set; }

    public long ContentVersion { get; set; } = 1;

    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Deck Deck { get; set; } = null!;

    public ICollection<FlashcardTag> FlashcardTags { get; set; }
        = new List<FlashcardTag>();
}