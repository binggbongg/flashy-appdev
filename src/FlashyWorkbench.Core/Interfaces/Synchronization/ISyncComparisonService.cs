using FlashyWorkbench.Core.DTOs.Synchronization;

namespace FlashyWorkbench.Core.Interfaces.Synchronization;

public interface ISyncComparisonService
{
    SyncDecisionDto Compare(
        SyncComparisonDto comparison);
}