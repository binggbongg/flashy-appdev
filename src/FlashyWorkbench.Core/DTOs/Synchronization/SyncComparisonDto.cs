namespace FlashyWorkbench.Core.DTOs.Synchronization;

public sealed class SyncComparisonDto
{
    public FlashcardSnapshotDto? Local
        { get; init; }

    public FlashcardSnapshotDto? Baseline
        { get; init; }

    public FlashcardSnapshotDto? External
        { get; init; }

    public bool IdentityVerified
        { get; init; }

    public bool LocalIsArchived
        { get; init; }
}