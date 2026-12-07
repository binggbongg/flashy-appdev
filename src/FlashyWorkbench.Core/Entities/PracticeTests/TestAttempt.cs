using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.Entities.PracticeTests;

public class TestAttempt
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid PracticeTestId { get; set; }

    public TestAttemptStatus Status { get; set; }
        = TestAttemptStatus.InProgress;

    public int AttemptNumber { get; set; }

    public decimal? Score { get; set; }

    public decimal MaxScore { get; set; }

    public DateTime StartedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? ExpiresAt { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int? DurationSeconds { get; set; }

    public DateTime UpdatedAt { get; set; }
        = DateTime.UtcNow;

    // Navigation properties
    public PracticeTest PracticeTest { get; set; }
        = null!;

    public ICollection<TestAttemptAnswer> Answers
        { get; set; } = new List<TestAttemptAnswer>();
}