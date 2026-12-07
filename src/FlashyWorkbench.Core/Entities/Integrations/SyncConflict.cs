using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.Entities.Integrations;

public class SyncConflict
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid FlashcardId { get; set; }

    public Guid? SyncJobId { get; set; }

    public SyncSource IncomingSource { get; set; }

    public long LocalContentVersion { get; set; }

    public long? BaseContentVersion { get; set; }

    public string? BaseContentJson { get; set; }

    public string LocalContentJson { get; set; }
        = "{}";

    public string IncomingContentJson { get; set; }
        = "{}";

    public string? ResolvedContentJson { get; set; }

    public SyncConflictStatus Status { get; set; }
        = SyncConflictStatus.Unresolved;

    public DateTime? ResolvedAt { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public Flashcard Flashcard { get; set; } = null!;

    public SyncJob? SyncJob { get; set; }
}