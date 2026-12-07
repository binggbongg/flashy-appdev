namespace FlashyWorkbench.Core.Entities.PracticeTests;

public class TestAttemptAnswer
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid PracticeTestId { get; set; }

    public Guid TestAttemptId { get; set; }

    public Guid TestQuestionId { get; set; }

    public Guid? SelectedOptionId { get; set; }

    public string? AnswerText { get; set; }

    public bool? IsCorrect { get; set; }

    public decimal? PointsAwarded { get; set; }

    public DateTime? AnsweredAt { get; set; }

    public DateTime? GradedAt { get; set; }

    // Navigation properties
    public TestAttempt TestAttempt { get; set; }
        = null!;

    public TestQuestion TestQuestion { get; set; }
        = null!;

    public TestQuestionOption? SelectedOption { get; set; }
}