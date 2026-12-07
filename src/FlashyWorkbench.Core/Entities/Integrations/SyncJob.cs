using FlashyWorkbench.Core.Entities.Identity;
using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.Entities.Integrations;

public class SyncJob
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid? GoogleSheetConnectionId { get; set; }

    public Guid? AnkiConnectionId { get; set; }

    public SyncSource Source { get; set; }

    public SyncSource Target { get; set; }

    public SyncJobType JobType { get; set; }

    public SyncJobStatus Status { get; set; }
        = SyncJobStatus.Pending;

    public string? PayloadJson { get; set; }

    public int AttemptCount { get; set; }

    public int MaxAttempts { get; set; } = 3;

    public int ProcessedCount { get; set; }

    public int SuccessCount { get; set; }

    public int FailureCount { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime? NextRetryAt { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? LeaseExpiresAt { get; set; }

    public Guid? LeaseToken { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public User User { get; set; } = null!;

    public GoogleSheetConnection? GoogleSheetConnection
        { get; set; }

    public AnkiConnection? AnkiConnection
        { get; set; }

    public ICollection<SyncLog> Logs { get; set; }
        = new List<SyncLog>();

    public ICollection<SyncConflict> Conflicts
        { get; set; } = new List<SyncConflict>();
}