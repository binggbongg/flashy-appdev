namespace FlashyWorkbench.Core.Entities.PracticeTests;

public class QuestionGroup
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid PracticeTestId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Instructions { get; set; }

    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    // Navigation properties
    public PracticeTest PracticeTest { get; set; }
        = null!;

    public ICollection<TestQuestion> Questions
        { get; set; } = new List<TestQuestion>();
}