namespace FlashyWorkbench.Core.DTOs.Users;

public sealed class UserProfileDto
{
    public Guid Id { get; init; }

    public string DisplayName { get; init; }
        = string.Empty;

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }
}