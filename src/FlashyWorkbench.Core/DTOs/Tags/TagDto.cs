namespace FlashyWorkbench.Core.DTOs.Tags;

public sealed class TagDto
{
    public Guid Id { get; init; }

    public string Name { get; init; }
        = string.Empty;

    public int FlashcardCount { get; init; }

    public DateTime CreatedAt { get; init; }
}