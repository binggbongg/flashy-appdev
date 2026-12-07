using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.DTOs.Flashcards;

public sealed class FlashcardQueryDto
{
    public string? SearchTerm { get; set; }

    public Guid? DeckId { get; set; }

    public Guid? TagId { get; set; }

    public bool Archived { get; set; }

    public FlashcardSortOrder SortOrder { get; set; }
        = FlashcardSortOrder.UpdatedNewest;

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 25;
}