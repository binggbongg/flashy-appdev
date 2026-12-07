using FlashyWorkbench.Core.Entities.Integrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class AnkiCardConfiguration
    : IEntityTypeConfiguration<AnkiCard>
{
    public void Configure(
        EntityTypeBuilder<AnkiCard> builder)
    {
        builder.ToTable("anki_cards");

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.Id
        });

        builder.Property(x => x.DeckName)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(x => new
        {
            x.AnkiConnectionId,
            x.ExternalCardId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.UserId,
            x.IsArchived,
            x.NextReviewAt
        });

        builder.HasOne(x => x.Connection)
            .WithMany(x => x.Cards)
            .HasForeignKey(x => new
            {
                x.UserId,
                x.AnkiConnectionId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.NoteMapping)
            .WithMany(x => x.Cards)
            .HasForeignKey(x => new
            {
                x.UserId,
                x.AnkiConnectionId,
                x.AnkiNoteMappingId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.AnkiConnectionId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}