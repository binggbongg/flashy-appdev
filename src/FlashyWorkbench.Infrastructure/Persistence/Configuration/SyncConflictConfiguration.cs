using FlashyWorkbench.Core.Entities.Integrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class SyncConflictConfiguration
    : IEntityTypeConfiguration<SyncConflict>
{
    public void Configure(
        EntityTypeBuilder<SyncConflict> builder)
    {
        builder.ToTable("sync_conflicts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.IncomingSource)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.BaseContentJson)
            .HasColumnType("jsonb");

        builder.Property(x => x.LocalContentJson)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(x => x.IncomingContentJson)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(x => x.ResolvedContentJson)
            .HasColumnType("jsonb");

        builder.HasIndex(x => new
        {
            x.UserId,
            x.Status,
            x.CreatedAt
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
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SyncJob)
            .WithMany(x => x.Conflicts)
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
    }
}