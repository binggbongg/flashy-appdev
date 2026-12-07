using FlashyWorkbench.Core.Entities.Integrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class SyncJobConfiguration
    : IEntityTypeConfiguration<SyncJob>
{
    public void Configure(
        EntityTypeBuilder<SyncJob> builder)
    {
        builder.ToTable("sync_jobs");

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.Id
        });

        builder.Property(x => x.Source)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.Target)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.JobType)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.PayloadJson)
            .HasColumnType("jsonb");

        builder.Property(x => x.ErrorMessage)
            .HasColumnType("text");

        builder.Property(x => x.LeaseToken)
            .IsConcurrencyToken();

        builder.HasIndex(x => new
        {
            x.Status,
            x.NextRetryAt,
            x.CreatedAt
        });

        builder.HasIndex(x => new
        {
            x.UserId,
            x.CreatedAt
        });

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.GoogleSheetConnection)
            .WithMany()
            .HasForeignKey(x => new
            {
                x.UserId,
                x.GoogleSheetConnectionId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AnkiConnection)
            .WithMany()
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
    }
}