using FlashyWorkbench.Core.Entities.Flashcards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class FlashcardTagConfiguration
    : IEntityTypeConfiguration<FlashcardTag>
{
    public void Configure(
        EntityTypeBuilder<FlashcardTag> builder)
    {
        builder.ToTable("flashcard_tags");

        builder.HasKey(ft => new
        {
            ft.FlashcardId,
            ft.TagId
        });

        builder.HasOne(ft => ft.Flashcard)
            .WithMany(f => f.FlashcardTags)
            .HasForeignKey(ft => new
            {
                ft.UserId,
                ft.FlashcardId
            })
            .HasPrincipalKey(f => new
            {
                f.UserId,
                f.Id
            })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ft => ft.Tag)
            .WithMany(t => t.FlashcardTags)
            .HasForeignKey(ft => new
            {
                ft.UserId,
                ft.TagId
            })
            .HasPrincipalKey(t => new
            {
                t.UserId,
                t.Id
            })
            .OnDelete(DeleteBehavior.Cascade);
    }
}