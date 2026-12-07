using System.ComponentModel.DataAnnotations;

namespace FlashyWorkbench.Core.DTOs.Flashcards;

public sealed class FlashcardFormDto
{
    [Required(
        ErrorMessage = "Select a deck.")]
    public Guid? DeckId { get; set; }

    [Required(
        ErrorMessage = "Question is required.")]
    [StringLength(
        10000,
        ErrorMessage =
            "Question cannot exceed 10,000 characters.")]
    public string Question { get; set; }
        = string.Empty;

    [Required(
        ErrorMessage = "Answer is required.")]
    [StringLength(
        10000,
        ErrorMessage =
            "Answer cannot exceed 10,000 characters.")]
    public string Answer { get; set; }
        = string.Empty;

    [StringLength(
        20000,
        ErrorMessage =
            "Explanation cannot exceed 20,000 characters.")]
    public string? Explanation { get; set; }

    public long ExpectedContentVersion { get; set; }

    public List<Guid> TagIds { get; set; } = new();
}