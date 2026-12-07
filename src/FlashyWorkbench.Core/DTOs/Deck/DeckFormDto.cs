using System.ComponentModel.DataAnnotations;

namespace FlashyWorkbench.Core.DTOs.Decks;

public sealed class DeckFormDto
{
    [Required(
        ErrorMessage = "Deck name is required.")]
    [StringLength(
        150,
        ErrorMessage =
            "Deck name cannot exceed 150 characters.")]
    public string Name { get; set; }
        = string.Empty;

    [StringLength(
        2000,
        ErrorMessage =
            "Description cannot exceed 2000 characters.")]
    public string? Description { get; set; }
}