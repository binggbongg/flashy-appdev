namespace FlashyWorkbench.Core.Enums;

public enum SyncDecisionType
{
    NoChanges = 0,

    ImportExternal = 1,

    ExportLocal = 2,

    UpdateBaseline = 3,

    Conflict = 4,

    RequiresReview = 5
}