using FlashyWorkbench.Core.Entities.Identity;
using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.Core.Entities.Integrations;
using Microsoft.EntityFrameworkCore;

namespace FlashyWorkbench.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // ============================
    // Core entities
    // ============================

    public DbSet<User> Users => Set<User>();

    public DbSet<Deck> Decks => Set<Deck>();

    public DbSet<Flashcard> Flashcards => Set<Flashcard>();

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<FlashcardTag> FlashcardTags
        => Set<FlashcardTag>();

    // ============================
    // Google Sheets integration
    // ============================

    public DbSet<GoogleSheetConnection> GoogleSheetConnections
        => Set<GoogleSheetConnection>();

    public DbSet<GoogleSheetMapping> GoogleSheetMappings
        => Set<GoogleSheetMapping>();

    // ============================
    // Anki integration
    // ============================

    public DbSet<AnkiConnection> AnkiConnections
        => Set<AnkiConnection>();

    public DbSet<AnkiNoteMapping> AnkiNoteMappings
        => Set<AnkiNoteMapping>();

    public DbSet<AnkiCard> AnkiCards
        => Set<AnkiCard>();

    // ============================
    // Synchronization
    // ============================

    public DbSet<SyncJob> SyncJobs
        => Set<SyncJob>();

    public DbSet<SyncLog> SyncLogs
        => Set<SyncLog>();

    public DbSet<SyncConflict> SyncConflicts
        => Set<SyncConflict>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("flashy");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}