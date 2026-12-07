using FlashyWorkbench.Core.Entities.Flashcards;

namespace FlashyWorkbench.Core.Entities.Integrations;

public class AnkiNoteMapping
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid AnkiConnectionId { get; set; }

    public Guid FlashcardId { get; set; }

    public long AnkiNoteId { get; set; }

    public string NoteTypeName { get; set; }
        = string.Empty;

    public string QuestionFieldName { get; set; }
        = "Front";

    public string AnswerFieldName { get; set; }
        = "Back";

    public long? LastSyncedContentVersion { get; set; }

    public string? LastSyncedContentJson { get; set; }

    public DateTime? LastSyncedAt { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public AnkiConnection Connection { get; set; } = null!;

    public Flashcard Flashcard { get; set; } = null!;

    public ICollection<AnkiCard> Cards { get; set; }
        = new List<AnkiCard>();
}