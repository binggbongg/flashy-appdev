using FlashyWorkbench.Core.Entities.Identity;
using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.Core.Entities.Integrations;
using FlashyWorkbench.Core.Entities.Analytics;
using FlashyWorkbench.Core.Entities.Syllabus;
using FlashyWorkbench.Core.Entities.PracticeTests;
using Microsoft.EntityFrameworkCore;

namespace FlashyWorkbench.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Core entities

    public DbSet<User> Users => Set<User>();

    public DbSet<Deck> Decks => Set<Deck>();

    public DbSet<Flashcard> Flashcards
        => Set<Flashcard>();

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<FlashcardTag> FlashcardTags
        => Set<FlashcardTag>();

    // Google Sheets integration

    public DbSet<GoogleSheetConnection> GoogleSheetConnections
        => Set<GoogleSheetConnection>();

    public DbSet<GoogleSheetMapping> GoogleSheetMappings
        => Set<GoogleSheetMapping>();

    // Anki integration

    public DbSet<AnkiConnection> AnkiConnections
        => Set<AnkiConnection>();

    public DbSet<AnkiNoteMapping> AnkiNoteMappings
        => Set<AnkiNoteMapping>();

    public DbSet<AnkiCard> AnkiCards
        => Set<AnkiCard>();

    // Synchronization

    public DbSet<SyncJob> SyncJobs
        => Set<SyncJob>();

    public DbSet<SyncLog> SyncLogs
        => Set<SyncLog>();

    public DbSet<SyncConflict> SyncConflicts
        => Set<SyncConflict>();

    // Study analytics

    public DbSet<ReviewHistory> ReviewHistories
        => Set<ReviewHistory>();

    // Syllabus

    public DbSet<Syllabus> Syllabuses
        => Set<Syllabus>();

    public DbSet<SyllabusTopic> SyllabusTopics
        => Set<SyllabusTopic>();

    public DbSet<FlashcardTopic> FlashcardTopics
        => Set<FlashcardTopic>();

    // Practice tests

    public DbSet<PracticeTest> PracticeTests
        => Set<PracticeTest>();

    public DbSet<QuestionGroup> QuestionGroups
        => Set<QuestionGroup>();

    public DbSet<TestQuestion> TestQuestions
        => Set<TestQuestion>();

    public DbSet<TestQuestionOption> TestQuestionOptions
        => Set<TestQuestionOption>();

    public DbSet<TestAttempt> TestAttempts
        => Set<TestAttempt>();

    public DbSet<TestAttemptAnswer> TestAttemptAnswers
        => Set<TestAttemptAnswer>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("flashy");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}