using FlashyWorkbench.Core.DTOs.Dashboard;
using FlashyWorkbench.Core.Enums;
using FlashyWorkbench.Core.Interfaces;
using FlashyWorkbench.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlashyWorkbench.Infrastructure.Services;

public sealed class DashboardService
{
    private readonly IDbContextFactory<AppDbContext>
        _dbContextFactory;

    private readonly ICurrentUserService
        _currentUserService;

    public DashboardService(
        IDbContextFactory<AppDbContext> dbContextFactory,
        ICurrentUserService currentUserService)
    {
        _dbContextFactory = dbContextFactory;
        _currentUserService = currentUserService;
    }

    public async Task<DashboardStatsDto> GetDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        var userId = await _currentUserService
            .GetRequiredUserIdAsync();

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        // User profile ----

        var displayName = await db.Users
            .AsNoTracking()
            .Where(x => x.Id == userId)
            .Select(x => x.DisplayName)
            .SingleAsync(cancellationToken);

        // Flashcard statistics ----

        var totalFlashcards = await db.Flashcards
            .AsNoTracking()
            .CountAsync(
                x => x.UserId == userId
                     && !x.IsArchived
                     && !x.Deck.IsArchived,
                cancellationToken);

        var totalDecks = await db.Decks
            .AsNoTracking()
            .CountAsync(
                x => x.UserId == userId
                     && !x.IsArchived,
                cancellationToken);

        var totalTags = await db.Tags
            .AsNoTracking()
            .CountAsync(
                x => x.UserId == userId,
                cancellationToken);

        // Anki card statistics ----

        var importedCards = db.AnkiCards
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId
                && !x.IsArchived);

        var totalImportedAnkiCards =
            await importedCards.CountAsync(
                cancellationToken);

        var cardsWithKnownDueStatus =
            await importedCards.CountAsync(
                x => x.IsDue.HasValue,
                cancellationToken);

        int? dueAnkiCards = null;

        if (cardsWithKnownDueStatus > 0)
        {
            dueAnkiCards = await importedCards
                .CountAsync(
                    x => x.IsDue == true,
                    cancellationToken);
        }

        // Review statistics ----

        var reviews = db.ReviewHistories
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId
                && (
                    x.Rating == ReviewRating.Again
                    || x.Rating == ReviewRating.Hard
                    || x.Rating == ReviewRating.Good
                    || x.Rating == ReviewRating.Easy
                ));

        var totalReviews = await reviews
            .CountAsync(cancellationToken);

        var successfulReviews = await reviews
            .CountAsync(
                x => x.Rating == ReviewRating.Hard
                     || x.Rating == ReviewRating.Good
                     || x.Rating == ReviewRating.Easy,
                cancellationToken);

        // Syllabus statistics ----

        var totalSyllabuses = await db.Syllabuses
            .AsNoTracking()
            .CountAsync(
                x => x.UserId == userId
                     && !x.IsArchived,
                cancellationToken);

        var activeTopics = db.SyllabusTopics
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId
                && !x.IsArchived
                && !x.Syllabus.IsArchived);

        var totalTopics = await activeTopics
            .CountAsync(cancellationToken);

        var topicsWithFlashcards = await activeTopics
            .CountAsync(
                x => x.FlashcardTopics.Any(mapping =>
                    mapping.UserId == userId
                    && !mapping.Flashcard.IsArchived
                    && !mapping.Flashcard.Deck.IsArchived),
                cancellationToken);

        // Practice test statistics ----

        var totalPracticeTests = await db.PracticeTests
            .AsNoTracking()
            .CountAsync(
                x => x.UserId == userId
                     && !x.IsArchived,
                cancellationToken);

        var completedAttempts = await db.TestAttempts
            .AsNoTracking()
            .CountAsync(
                x => x.UserId == userId
                     && x.Status ==
                         TestAttemptStatus.Completed,
                cancellationToken);

        // Google Sheets connections ----

        var googleSheets = db.GoogleSheetConnections
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        var googleSheetConnections = await googleSheets
            .CountAsync(cancellationToken);

        var connectedGoogleSheets = await googleSheets
            .CountAsync(
                x => x.Status ==
                    IntegrationStatus.Connected,
                cancellationToken);

        var lastGoogleSheetsSync = await googleSheets
            .MaxAsync(
                x => x.LastSyncedAt,
                cancellationToken);

        // Anki connections ----

        var ankiConnectionsQuery = db.AnkiConnections
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        var ankiConnections = await ankiConnectionsQuery
            .CountAsync(cancellationToken);

        var connectedAnkiCollections =
            await ankiConnectionsQuery.CountAsync(
                x => x.Status ==
                    IntegrationStatus.Connected,
                cancellationToken);

        var lastAnkiSync = await ankiConnectionsQuery
            .MaxAsync(
                x => x.LastSyncedAt,
                cancellationToken);

        // Recent activity ----

        var recentActivity = await GetRecentActivityAsync(
            db,
            userId,
            cancellationToken);

        // Return dashboard data ----

        return new DashboardStatsDto
        {
            DisplayName = displayName,

            TotalFlashcards = totalFlashcards,
            TotalDecks = totalDecks,
            TotalTags = totalTags,

            DueAnkiCards = dueAnkiCards,
            TotalImportedAnkiCards =
                totalImportedAnkiCards,

            TotalReviews = totalReviews,
            SuccessfulReviews = successfulReviews,

            TotalSyllabuses = totalSyllabuses,
            TotalTopics = totalTopics,
            TopicsWithFlashcards = topicsWithFlashcards,

            TotalPracticeTests = totalPracticeTests,
            CompletedAttempts = completedAttempts,

            GoogleSheetConnections =
                googleSheetConnections,

            ConnectedGoogleSheets =
                connectedGoogleSheets,

            AnkiConnections = ankiConnections,

            ConnectedAnkiCollections =
                connectedAnkiCollections,

            LastGoogleSheetsSync = lastGoogleSheetsSync,
            LastAnkiSync = lastAnkiSync,

            RecentActivity = recentActivity
        };
    }

    private static async Task<
        IReadOnlyList<DashboardActivityDto>>
        GetRecentActivityAsync(
            AppDbContext db,
            Guid userId,
            CancellationToken cancellationToken)
    {
        const int activityLimit = 10;

        var flashcards = await db.Flashcards
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.UpdatedAt)
            .Take(activityLimit)
            .Select(x => new
            {
                x.Question,
                x.UpdatedAt,
                x.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var attempts = await db.TestAttempts
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId
                && x.Status == TestAttemptStatus.Completed
                && x.CompletedAt.HasValue)
            .OrderByDescending(x => x.CompletedAt)
            .Take(activityLimit)
            .Select(x => new
            {
                x.PracticeTest.Title,
                x.Score,
                x.MaxScore,
                x.CompletedAt
            })
            .ToListAsync(cancellationToken);

        var syncJobs = await db.SyncJobs
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(activityLimit)
            .Select(x => new
            {
                x.Source,
                x.Target,
                x.Status,
                x.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var activity =
            new List<DashboardActivityDto>();

        activity.AddRange(
            flashcards.Select(x =>
                new DashboardActivityDto
                {
                    ActivityType = "Flashcard",

                    Title = x.CreatedAt == x.UpdatedAt
                        ? "Flashcard created"
                        : "Flashcard changed",

                    Description = x.Question,

                    OccurredAt = x.UpdatedAt
                }));

        activity.AddRange(
            attempts.Select(x =>
                new DashboardActivityDto
                {
                    ActivityType = "Practice Test",

                    Title = "Practice test completed",

                    Description =
                        $"{x.Title} — {x.Score}/{x.MaxScore}",

                    OccurredAt = x.CompletedAt!.Value
                }));

        activity.AddRange(
            syncJobs.Select(x =>
                new DashboardActivityDto
                {
                    ActivityType = "Synchronization",

                    Title =
                        $"{x.Source} to {x.Target}",

                    Description =
                        $"Status: {x.Status}",

                    OccurredAt = x.CreatedAt
                }));

        return activity
            .OrderByDescending(x => x.OccurredAt)
            .Take(activityLimit)
            .ToList();
    }
}