using FlashyWorkbench.Core.Entities.Identity;

namespace FlashyWorkbench.Core.Entities.Flashcards;

public class Tag
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;

    public ICollection<FlashcardTag> FlashcardTags { get; set; }
        = new List<FlashcardTag>();
}