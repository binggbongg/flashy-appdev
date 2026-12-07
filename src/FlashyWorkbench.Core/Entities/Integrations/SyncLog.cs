using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.Entities.Integrations;

public class SyncLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid SyncJobId { get; set; }

    public Guid? FlashcardId { get; set; }

    public SyncLogLevel Level { get; set; }
        = SyncLogLevel.Information;

    public string EventType { get; set; }
        = string.Empty;

    public string Message { get; set; }
        = string.Empty;

    public string? DetailsJson { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public SyncJob SyncJob { get; set; } = null!;
}