using FlashyWorkbench.Core.Entities.Flashcards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class FlashcardConfiguration
    : IEntityTypeConfiguration<Flashcard>
{
    public void Configure(EntityTypeBuilder<Flashcard> builder)
    {
        builder.ToTable("flashcards");

        builder.HasKey(f => f.Id);

        builder.HasAlternateKey(f => new
        {
            f.UserId,
            f.Id
        });

        builder.Property(f => f.Question)
            .IsRequired();

        builder.Property(f => f.Answer)
            .IsRequired();

        builder.Property(f => f.Explanation)
            .HasColumnType("text");

        builder.Property(f => f.ContentVersion)
            .HasDefaultValue(1L)
            .IsConcurrencyToken();

        builder.Property(f => f.IsArchived)
            .HasDefaultValue(false);

        builder.Property(f => f.CreatedAt)
            .IsRequired();

        builder.Property(f => f.UpdatedAt)
            .IsRequired();

        builder.HasIndex(f => new
        {
            f.UserId,
            f.DeckId,
            f.IsArchived
        });

        builder.HasOne(f => f.Deck)
            .WithMany(d => d.Flashcards)
            .HasForeignKey(f => new
            {
                f.UserId,
                f.DeckId
            })
            .HasPrincipalKey(d => new
            {
                d.UserId,
                d.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}