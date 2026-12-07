using FlashyWorkbench.Core.Entities.Identity;

namespace FlashyWorkbench.Core.Entities.Syllabus;

public class Syllabus
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Subject { get; set; }

    public string? Description { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? TargetDate { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; }
        = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;

    public ICollection<SyllabusTopic> Topics { get; set; }
        = new List<SyllabusTopic>();
}