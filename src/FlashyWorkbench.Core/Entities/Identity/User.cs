using FlashyWorkbench.Core.Entities.Flashcards;

namespace FlashyWorkbench.Core.Entities.Identity;

public class User
{
    public Guid Id { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Deck> Decks { get; set; }
        = new List<Deck>();

    public ICollection<Tag> Tags { get; set; }
        = new List<Tag>();
}