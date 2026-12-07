using FlashyWorkbench.Core.DTOs.Synchronization;
using FlashyWorkbench.Core.Enums;
using FlashyWorkbench.Core.Interfaces.Synchronization;

namespace FlashyWorkbench.Core.Services.Synchronization;

public sealed class SyncComparisonService
    : ISyncComparisonService
{
    private readonly ContentSnapshotService
        _snapshotService;

    public SyncComparisonService(
        ContentSnapshotService snapshotService)
    {
        _snapshotService = snapshotService;
    }

    public SyncDecisionDto Compare(
        SyncComparisonDto comparison)
    {
        ArgumentNullException.ThrowIfNull(comparison);

        // ============================
        // Verify record identity
        // ============================

        if (!comparison.IdentityVerified)
        {
            return CreateDecision(
                SyncDecisionType.RequiresReview,
                "The relationship between the local " +
                "and external records is not verified.");
        }

        // ============================
        // Protect archived records
        // ============================

        if (comparison.LocalIsArchived)
        {
            return CreateDecision(
                SyncDecisionType.RequiresReview,
                "Archived flashcards require a " +
                "separate synchronization decision.");
        }

        // ============================
        // Protect missing records
        // ============================

        if (comparison.Local is null
            || comparison.External is null)
        {
            return CreateDecision(
                SyncDecisionType.RequiresReview,
                "A local or external record is missing. " +
                "Automatic deletion or recreation " +
                "is not permitted.");
        }

        var local = _snapshotService.Normalize(
            comparison.Local);

        var external = _snapshotService.Normalize(
            comparison.External);

        // ============================
        // First-time synchronization
        // ============================

        if (comparison.Baseline is null)
        {
            var matches =
                _snapshotService.ContentEquals(
                    local,
                    external);

            if (matches)
            {
                return CreateDecision(
                    SyncDecisionType.UpdateBaseline,
                    "Verified local and external content " +
                    "match. An initial baseline may " +
                    "be established.");
            }

            return CreateDecision(
                SyncDecisionType.RequiresReview,
                "Local and external content differ, " +
                "but no previous synchronization " +
                "baseline exists.");
        }

        // ============================
        // Three-way comparison
        // ============================

        var baseline = _snapshotService.Normalize(
            comparison.Baseline);

        var localChanged =
            !_snapshotService.ContentEquals(
                local,
                baseline);

        var externalChanged =
            !_snapshotService.ContentEquals(
                external,
                baseline);

        var sourcesMatch =
            _snapshotService.ContentEquals(
                local,
                external);

        // Neither side changed.

        if (!localChanged && !externalChanged)
        {
            return CreateDecision(
                SyncDecisionType.NoChanges,
                "Both sources match the baseline.",
                localChanged,
                externalChanged);
        }

        // Both sides now agree on new content.

        if (sourcesMatch)
        {
            return CreateDecision(
                SyncDecisionType.UpdateBaseline,
                "Both sources contain identical " +
                "updated content.",
                localChanged,
                externalChanged);
        }

        // Only the local source changed.

        if (localChanged && !externalChanged)
        {
            return CreateDecision(
                SyncDecisionType.ExportLocal,
                "Only local content changed.",
                localChanged,
                externalChanged);
        }

        // Only the external source changed.

        if (!localChanged && externalChanged)
        {
            return CreateDecision(
                SyncDecisionType.ImportExternal,
                "Only external content changed.",
                localChanged,
                externalChanged);
        }

        // Both sides changed differently.

        return CreateDecision(
            SyncDecisionType.Conflict,
            "Both sources changed to different " +
            "content since the last synchronization.",
            localChanged,
            externalChanged);
    }

    private static SyncDecisionDto CreateDecision(
        SyncDecisionType decision,
        string reason,
        bool? localChanged = null,
        bool? externalChanged = null)
    {
        return new SyncDecisionDto
        {
            Decision = decision,

            Reason = reason,

            LocalChanged = localChanged,

            ExternalChanged = externalChanged
        };
    }
}