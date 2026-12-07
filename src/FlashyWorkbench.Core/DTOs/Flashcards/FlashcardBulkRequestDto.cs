using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.DTOs.Flashcards;

public sealed class FlashcardBulkRequestDto
{
    public FlashcardBulkAction Action { get; init; }

    public IReadOnlyList<FlashcardBulkItemDto> Items
        { get; init; }
        = Array.Empty<FlashcardBulkItemDto>();

    public Guid? TargetDeckId { get; init; }

    public IReadOnlyList<Guid> TagIds { get; init; }
        = Array.Empty<Guid>();
}