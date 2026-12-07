namespace FlashyWorkbench.Core.DTOs.Auth;

public sealed class AuthResult
{
    public bool Succeeded { get; init; }

    public Guid? UserId { get; init; }

    public string? Email { get; init; }

    public int ExpiresIn { get; init; }

    public bool RequiresEmailConfirmation { get; init; }

    public string? ErrorMessage { get; init; }
}