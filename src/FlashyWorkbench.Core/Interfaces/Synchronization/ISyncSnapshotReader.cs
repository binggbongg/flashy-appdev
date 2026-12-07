using FlashyWorkbench.Core.DTOs.Synchronization;
using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.Interfaces.Synchronization;

public interface ISyncSnapshotReader
{
    Task<LocalFlashcardSnapshotDto>
        GetLocalSnapshotAsync(
            Guid flashcardId,
            CancellationToken cancellationToken = default);

    Task<SyncMappingSnapshotDto>
        GetMappingAsync(
            SyncSource source,
            Guid mappingId,
            CancellationToken cancellationToken = default);

    Task<SyncEvaluationDto>
        EvaluateMappedContentAsync(
            SyncSource source,
            Guid mappingId,
            FlashcardSnapshotDto? external,
            bool identityVerified,
            CancellationToken cancellationToken = default);
}