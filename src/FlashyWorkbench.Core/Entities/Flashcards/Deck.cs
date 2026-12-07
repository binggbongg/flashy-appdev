using FlashyWorkbench.Core.Entities.Identity;

namespace FlashyWorkbench.Core.Entities.Flashcards;

public class Deck
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;

    public ICollection<Flashcard> Flashcards { get; set; }
        = new List<Flashcard>();
}