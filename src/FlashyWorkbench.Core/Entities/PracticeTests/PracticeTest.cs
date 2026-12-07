using FlashyWorkbench.Core.Entities.Identity;
using FlashyWorkbench.Core.Enums;
using SyllabusEntity =
    FlashyWorkbench.Core.Entities.Syllabus.Syllabus;

namespace FlashyWorkbench.Core.Entities.PracticeTests;

public class PracticeTest
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid? SyllabusId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TestGenerationMode GenerationMode { get; set; }
        = TestGenerationMode.Balanced;

    public string? GenerationSettingsJson { get; set; }

    public int RequestedQuestionCount { get; set; }

    public int? TimeLimitMinutes { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; }
        = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;

    public SyllabusEntity? Syllabus { get; set; }

    public ICollection<QuestionGroup> QuestionGroups
        { get; set; } = new List<QuestionGroup>();

    public ICollection<TestAttempt> Attempts
        { get; set; } = new List<TestAttempt>();
}