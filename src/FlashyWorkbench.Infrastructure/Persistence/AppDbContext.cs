using FlashyWorkbench.Core.Entities.Flashcards;
using Microsoft.EntityFrameworkCore;

namespace FlashyWorkbench.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Flashcard> Flashcards => Set<Flashcard>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("flashy");

        modelBuilder.Entity<Flashcard>(entity =>
        {
            entity.ToTable("flashcards");

            entity.HasKey(f => f.Id);

            entity.Property(f => f.Question)
                .IsRequired();

            entity.Property(f => f.Answer)
                .IsRequired();

            entity.Property(f => f.CreatedAt)
                .IsRequired();

            entity.Property(f => f.UpdatedAt)
                .IsRequired();
        });
    }
}