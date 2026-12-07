using FlashyWorkbench.Core.Entities.Flashcards;

namespace FlashyWorkbench.Core.Entities.Integrations;

public class GoogleSheetMapping
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid GoogleSheetConnectionId { get; set; }

    public Guid FlashcardId { get; set; }

    public int? LastKnownRowNumber { get; set; }

    public int? DeveloperMetadataId { get; set; }

    public long? LastSyncedContentVersion { get; set; }

    public string? LastSyncedContentJson { get; set; }

    public DateTime? LastSyncedAt { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public GoogleSheetConnection Connection { get; set; }
        = null!;

    public Flashcard Flashcard { get; set; } = null!;
}