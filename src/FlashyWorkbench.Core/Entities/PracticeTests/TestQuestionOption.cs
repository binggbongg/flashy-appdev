namespace FlashyWorkbench.Core.Entities.PracticeTests;

public class TestQuestionOption
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid PracticeTestId { get; set; }

    public Guid TestQuestionId { get; set; }

    public string OptionText { get; set; }
        = string.Empty;

    public bool IsCorrect { get; set; }

    public int SortOrder { get; set; }

    // Navigation property
    public TestQuestion TestQuestion { get; set; }
        = null!;
}