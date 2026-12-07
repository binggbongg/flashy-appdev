namespace FlashyWorkbench.Core.Entities.Flashcards;

public class FlashcardTag
{
    public Guid FlashcardId { get; set; }

    public Guid TagId { get; set; }

    public Guid UserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Flashcard Flashcard { get; set; } = null!;

    public Tag Tag { get; set; } = null!;
}