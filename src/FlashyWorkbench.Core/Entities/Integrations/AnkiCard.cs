namespace FlashyWorkbench.Core.Entities.Integrations;

public class AnkiCard
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid AnkiConnectionId { get; set; }

    public Guid AnkiNoteMappingId { get; set; }

    public long ExternalCardId { get; set; }

    public string DeckName { get; set; }
        = string.Empty;

    public int? CardOrdinal { get; set; }

    public int? CardType { get; set; }

    public int? Queue { get; set; }

    public long? DueValue { get; set; }

    public DateTime? NextReviewAt { get; set; }

    public int? IntervalDays { get; set; }

    public int? EaseFactor { get; set; }

    public int? Repetitions { get; set; }

    public int? Lapses { get; set; }

    public bool? IsDue { get; set; }

    public bool IsArchived { get; set; }

    public DateTime? LastImportedAt { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public AnkiConnection Connection { get; set; } = null!;

    public AnkiNoteMapping NoteMapping { get; set; } = null!;
}