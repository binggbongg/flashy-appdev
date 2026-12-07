using FlashyWorkbench.Core.Interfaces;

namespace FlashyWorkbench.IntegrationTests.Fixtures;

public sealed class TestCurrentUserService
    : ICurrentUserService
{
    private readonly Guid? _userId;

    public TestCurrentUserService(Guid? userId)
    {
        _userId = userId;
    }

    public Task<Guid> GetRequiredUserIdAsync()
    {
        if (!_userId.HasValue
            || _userId.Value == Guid.Empty)
        {
            throw new UnauthorizedAccessException(
                "An authenticated user is required.");
        }

        return Task.FromResult(_userId.Value);
    }
}