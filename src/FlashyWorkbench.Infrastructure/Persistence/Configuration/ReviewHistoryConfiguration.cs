using FlashyWorkbench.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class ReviewHistoryConfiguration
    : IEntityTypeConfiguration<ReviewHistory>
{
    public void Configure(
        EntityTypeBuilder<ReviewHistory> builder)
    {
        builder.ToTable("review_history");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ExternalReviewId)
            .IsRequired();

        builder.Property(x => x.ReviewedAt)
            .IsRequired();

        builder.Property(x => x.Rating)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.ImportedAt)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.AnkiCardId,
            x.ExternalReviewId
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.UserId,
            x.ReviewedAt
        });

        builder.HasIndex(x => new
        {
            x.AnkiCardId,
            x.ReviewedAt
        });

        builder.HasOne(x => x.AnkiCard)
            .WithMany()
            .HasForeignKey(x => new
            {
                x.UserId,
                x.AnkiCardId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}