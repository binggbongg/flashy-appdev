using FlashyWorkbench.Core.DTOs.Synchronization;
using FlashyWorkbench.Core.Enums;
using FlashyWorkbench.Core.Interfaces.Synchronization;

namespace FlashyWorkbench.Infrastructure.Integrations.Common;

public sealed class SyncEvaluationService
{
    private readonly ISyncSnapshotReader _reader;

    public SyncEvaluationService(
        ISyncSnapshotReader reader)
    {
        _reader = reader;
    }

    public Task<SyncEvaluationDto>
        EvaluateGoogleSheetAsync(
            Guid mappingId,
            FlashcardSnapshotDto? external,
            bool identityVerified,
            CancellationToken cancellationToken = default)
    {
        return _reader.EvaluateMappedContentAsync(
            SyncSource.GoogleSheets,
            mappingId,
            external,
            identityVerified,
            cancellationToken);
    }

    public Task<SyncEvaluationDto>
        EvaluateAnkiAsync(
            Guid mappingId,
            FlashcardSnapshotDto? external,
            bool identityVerified,
            CancellationToken cancellationToken = default)
    {
        return _reader.EvaluateMappedContentAsync(
            SyncSource.Anki,
            mappingId,
            external,
            identityVerified,
            cancellationToken);
    }
}