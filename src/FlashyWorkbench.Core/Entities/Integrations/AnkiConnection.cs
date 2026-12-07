using FlashyWorkbench.Core.Entities.Identity;
using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.Entities.Integrations;

public class AnkiConnection
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid CollectionKey { get; set; }

    public string ConnectionName { get; set; }
        = string.Empty;

    public string ProfileName { get; set; }
        = string.Empty;

    public IntegrationStatus Status { get; set; }
        = IntegrationStatus.Pending;

    public bool IsAutoSyncEnabled { get; set; }

    public DateTime? LastSeenAt { get; set; }

    public DateTime? LastSyncedAt { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; }
        = DateTime.UtcNow;

    public User User { get; set; } = null!;

    public ICollection<AnkiNoteMapping> NoteMappings
        { get; set; } = new List<AnkiNoteMapping>();

    public ICollection<AnkiCard> Cards
        { get; set; } = new List<AnkiCard>();
}