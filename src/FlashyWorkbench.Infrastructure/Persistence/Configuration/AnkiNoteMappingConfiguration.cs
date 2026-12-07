using FlashyWorkbench.Core.Entities.Integrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class AnkiNoteMappingConfiguration
    : IEntityTypeConfiguration<AnkiNoteMapping>
{
    public void Configure(
        EntityTypeBuilder<AnkiNoteMapping> builder)
    {
        builder.ToTable("anki_note_mappings");

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.AnkiConnectionId,
            x.Id
        });

        builder.Property(x => x.NoteTypeName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.QuestionFieldName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.AnswerFieldName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.LastSyncedContentJson)
            .HasColumnType("jsonb");

        builder.HasIndex(x => new
        {
            x.AnkiConnectionId,
            x.AnkiNoteId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.AnkiConnectionId,
            x.FlashcardId
        }).IsUnique();

        builder.HasOne(x => x.Connection)
            .WithMany(x => x.NoteMappings)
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

        builder.HasOne(x => x.Flashcard)
            .WithMany()
            .HasForeignKey(x => new
            {
                x.UserId,
                x.FlashcardId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}