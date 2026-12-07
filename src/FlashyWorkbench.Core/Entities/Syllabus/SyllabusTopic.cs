namespace FlashyWorkbench.Core.Entities.Syllabus;

public class SyllabusTopic
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid SyllabusId { get; set; }

    public Guid? ParentTopicId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int SortOrder { get; set; }

    public int TargetCardCount { get; set; }

    public decimal Weight { get; set; } = 1.0m;

    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; }
        = DateTime.UtcNow;

    // Navigation properties
    public Syllabus Syllabus { get; set; } = null!;

    public SyllabusTopic? ParentTopic { get; set; }

    public ICollection<SyllabusTopic> ChildTopics
        { get; set; } = new List<SyllabusTopic>();

    public ICollection<FlashcardTopic> FlashcardTopics
        { get; set; } = new List<FlashcardTopic>();
}