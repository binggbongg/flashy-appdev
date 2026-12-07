using FlashyWorkbench.Core.DTOs.Synchronization;
using FlashyWorkbench.Core.Enums;
using FlashyWorkbench.Core.Services.Synchronization;
using Xunit;

namespace FlashyWorkbench.Tests.Unit.Synchronization;

public sealed class SyncComparisonTests
{
    private readonly SyncComparisonService _service =
        new(new ContentSnapshotService());

    private static FlashcardSnapshotDto Snapshot(
        string answer = "Original Answer",
        string deckName = "Programming")
    {
        return new FlashcardSnapshotDto
        {
            Question = "Test Question",

            Answer = answer,

            DeckName = deckName,

            Tags = new[] { "Fundamentals" }
        };
    }

    // ============================
    // Standard three-way decisions
    // ============================

    [Theory]
    [InlineData(
        "Original Answer",
        "Original Answer",
        SyncDecisionType.NoChanges,
        false,
        false)]

    [InlineData(
        "Local Update",
        "Original Answer",
        SyncDecisionType.ExportLocal,
        true,
        false)]

    [InlineData(
        "Original Answer",
        "External Update",
        SyncDecisionType.ImportExternal,
        false,
        true)]

    [InlineData(
        "Same Update",
        "Same Update",
        SyncDecisionType.UpdateBaseline,
        true,
        true)]

    [InlineData(
        "Local Update",
        "External Update",
        SyncDecisionType.Conflict,
        true,
        true)]

    public void ThreeWayComparison_ReturnsCorrectDecision(
        string localAnswer,
        string externalAnswer,
        SyncDecisionType expectedDecision,
        bool expectedLocalChanged,
        bool expectedExternalChanged)
    {
        var result = _service.Compare(
            new SyncComparisonDto
            {
                Local = Snapshot(localAnswer),

                Baseline = Snapshot(),

                External = Snapshot(externalAnswer),

                IdentityVerified = true
            });

        Assert.Equal(
            expectedDecision,
            result.Decision);

        Assert.Equal<bool?>(
            expectedLocalChanged,
            result.LocalChanged);

        Assert.Equal<bool?>(
            expectedExternalChanged,
            result.ExternalChanged);
    }

    // ============================
    // First-time synchronization
    // ============================

    [Fact]
    public void MissingBaseline_MatchingContent_CanEstablishBaseline()
    {
        var result = _service.Compare(
            new SyncComparisonDto
            {
                Local = Snapshot(),

                Baseline = null,

                External = Snapshot(),

                IdentityVerified = true
            });

        Assert.Equal(
            SyncDecisionType.UpdateBaseline,
            result.Decision);

        Assert.Null(result.LocalChanged);
        Assert.Null(result.ExternalChanged);
    }

    [Fact]
    public void MissingBaseline_DifferentContent_RequiresReview()
    {
        var result = _service.Compare(
            new SyncComparisonDto
            {
                Local = Snapshot("Local Answer"),

                Baseline = null,

                External = Snapshot("External Answer"),

                IdentityVerified = true
            });

        Assert.Equal(
            SyncDecisionType.RequiresReview,
            result.Decision);

        Assert.Null(result.LocalChanged);
        Assert.Null(result.ExternalChanged);
    }

    // ============================
    // Missing record protection
    // ============================

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void MissingRecords_RequireReview(
        bool localMissing,
        bool externalMissing)
    {
        var result = _service.Compare(
            new SyncComparisonDto
            {
                Local = localMissing
                    ? null
                    : Snapshot(),

                Baseline = Snapshot(),

                External = externalMissing
                    ? null
                    : Snapshot(),

                IdentityVerified = true
            });

        Assert.Equal(
            SyncDecisionType.RequiresReview,
            result.Decision);
    }

    // ============================
    // Identity protection
    // ============================

    [Fact]
    public void UnverifiedIdentity_RequiresReview()
    {
        var result = _service.Compare(
            new SyncComparisonDto
            {
                Local = Snapshot(),

                Baseline = Snapshot(),

                External = Snapshot(),

                IdentityVerified = false
            });

        Assert.Equal(
            SyncDecisionType.RequiresReview,
            result.Decision);
    }

    // ============================
    // Archive protection
    // ============================

    [Fact]
    public void ArchivedLocalRecord_RequiresReview()
    {
        var result = _service.Compare(
            new SyncComparisonDto
            {
                Local = Snapshot("Modified Answer"),

                Baseline = Snapshot(),

                External = Snapshot(),

                IdentityVerified = true,

                LocalIsArchived = true
            });

        Assert.Equal(
            SyncDecisionType.RequiresReview,
            result.Decision);
    }

    // ============================
    // Organizational changes
    // ============================

    [Fact]
    public void RenamedLocalDeck_IsDetected()
    {
        var result = _service.Compare(
            new SyncComparisonDto
            {
                Local = Snapshot(
                    deckName: "Software Development"),

                Baseline = Snapshot(
                    deckName: "Programming"),

                External = Snapshot(
                    deckName: "Programming"),

                IdentityVerified = true
            });

        Assert.Equal(
            SyncDecisionType.ExportLocal,
            result.Decision);

        Assert.Equal<bool?>(
            true,
            result.LocalChanged);
    }

    // ============================
    // Invalid content protection
    // ============================

    [Fact]
    public void InvalidExternalContent_IsRejected()
    {
        var result = new SyncComparisonDto
        {
            Local = Snapshot(),

            Baseline = Snapshot(),

            External = Snapshot(answer: ""),

            IdentityVerified = true
        };

        Assert.Throws<ArgumentException>(
            () => _service.Compare(result));
    }
}