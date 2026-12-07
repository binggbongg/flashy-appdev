namespace FlashyWorkbench.Core.DTOs.Dashboard;

public sealed class DashboardStatsDto
{
    public string DisplayName { get; init; }
        = string.Empty;

    // Flashcard statistics

    public int TotalFlashcards { get; init; }

    public int TotalDecks { get; init; }

    public int TotalTags { get; init; }

    // Anki statistics

    public int? DueAnkiCards { get; init; }

    public int TotalImportedAnkiCards { get; init; }

    public int TotalReviews { get; init; }

    public int SuccessfulReviews { get; init; }

    public decimal? RecallRate =>
        TotalReviews == 0
            ? null
            : Math.Round(
                (decimal)SuccessfulReviews
                / TotalReviews * 100, 2);

    // Syllabus statistics

    public int TotalSyllabuses { get; init; }

    public int TotalTopics { get; init; }

    public int TopicsWithFlashcards { get; init; }

    public decimal? TopicCoverageRate =>
        TotalTopics == 0
            ? null
            : Math.Round(
                (decimal)TopicsWithFlashcards
                / TotalTopics * 100, 2);

    // Practice test statistics

    public int TotalPracticeTests { get; init; }

    public int CompletedAttempts { get; init; }

    // Integration statistics

    public int GoogleSheetConnections { get; init; }

    public int ConnectedGoogleSheets { get; init; }

    public int AnkiConnections { get; init; }

    public int ConnectedAnkiCollections { get; init; }

    public DateTime? LastGoogleSheetsSync { get; init; }

    public DateTime? LastAnkiSync { get; init; }

    // Recent application activity

    public IReadOnlyList<DashboardActivityDto> RecentActivity
        { get; init; } = Array.Empty<DashboardActivityDto>();
}