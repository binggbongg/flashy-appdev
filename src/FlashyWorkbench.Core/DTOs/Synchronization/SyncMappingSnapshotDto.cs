using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.DTOs.Synchronization;

public sealed class SyncMappingSnapshotDto
{
    public Guid MappingId { get; init; }

    public Guid ConnectionId { get; init; }

    public Guid FlashcardId { get; init; }

    public SyncSource Source { get; init; }

    public long? LastSyncedContentVersion
        { get; init; }

    public FlashcardSnapshotDto? Baseline
        { get; init; }

    public DateTime? LastSyncedAt
        { get; init; }

    public long? AnkiNoteId
        { get; init; }

    public int? LastKnownRowNumber
        { get; init; }

    public int? DeveloperMetadataId
        { get; init; }
}