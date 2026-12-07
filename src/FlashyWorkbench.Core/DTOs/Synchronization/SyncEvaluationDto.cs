namespace FlashyWorkbench.Core.DTOs.Synchronization;

public sealed class SyncEvaluationDto
{
    public SyncMappingSnapshotDto Mapping
        { get; init; }
        = new();

    public LocalFlashcardSnapshotDto Local
        { get; init; }
        = new();

    public FlashcardSnapshotDto? External
        { get; init; }

    public SyncDecisionDto Result
        { get; init; }
        = new();
}