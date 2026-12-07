using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.DTOs.Synchronization;

public sealed class SyncDecisionDto
{
    public SyncDecisionType Decision
        { get; init; }

    public bool? LocalChanged
        { get; init; }

    public bool? ExternalChanged
        { get; init; }

    public string Reason
        { get; init; }
        = string.Empty;
}