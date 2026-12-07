using System.ComponentModel.DataAnnotations;

namespace FlashyWorkbench.Core.DTOs.Tags;

public sealed class TagFormDto
{
    [Required(
        ErrorMessage = "Tag name is required.")]
    [StringLength(
        100,
        ErrorMessage =
            "Tag name cannot exceed 100 characters.")]
    public string Name { get; set; }
        = string.Empty;
}