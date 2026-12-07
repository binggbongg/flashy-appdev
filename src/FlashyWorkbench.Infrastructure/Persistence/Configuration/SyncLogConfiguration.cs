using FlashyWorkbench.Core.Entities.Flashcards;
using FlashyWorkbench.Core.Entities.Integrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class SyncLogConfiguration
    : IEntityTypeConfiguration<SyncLog>
{
    public void Configure(
        EntityTypeBuilder<SyncLog> builder)
    {
        builder.ToTable("sync_logs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Level)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.EventType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Message)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(x => x.DetailsJson)
            .HasColumnType("jsonb");

        builder.HasIndex(x => new
        {
            x.SyncJobId,
            x.CreatedAt
        });

        builder.HasOne(x => x.SyncJob)
            .WithMany(x => x.Logs)
            .HasForeignKey(x => new
            {
                x.UserId,
                x.SyncJobId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Flashcard>()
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