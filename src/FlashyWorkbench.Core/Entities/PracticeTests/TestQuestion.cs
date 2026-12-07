using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.Core.Entities.Syllabus;
using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.Entities.PracticeTests;

public class TestQuestion
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid PracticeTestId { get; set; }

    public Guid QuestionGroupId { get; set; }

    public Guid? SourceFlashcardId { get; set; }

    public Guid? SyllabusTopicId { get; set; }

    public string? TopicNameSnapshot { get; set; }

    public QuestionType QuestionType { get; set; }

    public string QuestionText { get; set; }
        = string.Empty;

    public string CorrectAnswer { get; set; }
        = string.Empty;

    public string? Explanation { get; set; }

    public string? AcceptedAnswersJson { get; set; }

    public long? SourceContentVersion { get; set; }

    public decimal Points { get; set; } = 1.0m;

    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    // Navigation properties
    public QuestionGroup QuestionGroup { get; set; }
        = null!;

    public Flashcard? SourceFlashcard { get; set; }

    public SyllabusTopic? SyllabusTopic { get; set; }

    public ICollection<TestQuestionOption> Options
        { get; set; } = new List<TestQuestionOption>();
}