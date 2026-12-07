using FlashyWorkbench.Core.Entities.Integrations;
using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.Entities.Analytics;

public class ReviewHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid AnkiCardId { get; set; }

    public long ExternalReviewId { get; set; }

    public DateTime ReviewedAt { get; set; }

    public ReviewRating Rating { get; set; }

    public int? ReviewType { get; set; }

    public int? PreviousIntervalRaw { get; set; }

    public int? NewIntervalRaw { get; set; }

    public int? EaseFactor { get; set; }

    public int? ReviewDurationMs { get; set; }

    public DateTime ImportedAt { get; set; }
        = DateTime.UtcNow;

    // Navigation property
    public AnkiCard AnkiCard { get; set; } = null!;
}