using FlashyWorkbench.Core.Entities.Flashcards;

namespace FlashyWorkbench.Core.Entities.Syllabus;

public class FlashcardTopic
{
    public Guid FlashcardId { get; set; }

    public Guid SyllabusTopicId { get; set; }

    public Guid UserId { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    // Navigation properties
    public Flashcard Flashcard { get; set; } = null!;

    public SyllabusTopic SyllabusTopic { get; set; }
        = null!;
}