namespace FlashyWorkbench.Core.Interfaces;

public interface ICurrentUserService
{
    Task<Guid> GetRequiredUserIdAsync();
}