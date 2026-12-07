namespace FlashyWorkbench.Core.DTOs.Dashboard;

public sealed class DashboardActivityDto
{
    public string ActivityType { get; init; }
        = string.Empty;

    public string Title { get; init; }
        = string.Empty;

    public string Description { get; init; }
        = string.Empty;

    public DateTime OccurredAt { get; init; }
}