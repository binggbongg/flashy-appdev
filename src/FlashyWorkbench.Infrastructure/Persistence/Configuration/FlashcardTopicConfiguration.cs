using FlashyWorkbench.Core.Entities.Syllabus;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class FlashcardTopicConfiguration
    : IEntityTypeConfiguration<FlashcardTopic>
{
    public void Configure(
        EntityTypeBuilder<FlashcardTopic> builder)
    {
        builder.ToTable("flashcard_topics");

        builder.HasKey(x => new
        {
            x.FlashcardId,
            x.SyllabusTopicId
        });

        builder.HasIndex(x => new
        {
            x.UserId,
            x.SyllabusTopicId
        });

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
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.SyllabusTopic)
            .WithMany(x => x.FlashcardTopics)
            .HasForeignKey(x => new
            {
                x.UserId,
                x.SyllabusTopicId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Cascade);
    }
}