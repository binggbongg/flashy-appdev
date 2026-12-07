using FlashyWorkbench.Core.Entities.Flashcards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class DeckConfiguration
    : IEntityTypeConfiguration<Deck>
{
    public void Configure(EntityTypeBuilder<Deck> builder)
    {
        builder.ToTable("decks");

        builder.HasKey(d => d.Id);

        builder.HasAlternateKey(d => new
        {
            d.UserId,
            d.Id
        });

        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(d => d.Description)
            .HasMaxLength(2000);

        builder.Property(d => d.IsArchived)
            .HasDefaultValue(false);

        builder.HasIndex(d => new
        {
            d.UserId,
            d.Name
        }).IsUnique();

        builder.HasOne(d => d.User)
            .WithMany(u => u.Decks)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}