using FlashyWorkbench.Core.Entities.PracticeTests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class TestAttemptConfiguration
    : IEntityTypeConfiguration<TestAttempt>
{
    public void Configure(
        EntityTypeBuilder<TestAttempt> builder)
    {
        builder.ToTable("test_attempts", table =>
        {
            table.HasCheckConstraint(
                "CK_test_attempts_attempt_number",
                "\"AttemptNumber\" > 0");

            table.HasCheckConstraint(
                "CK_test_attempts_max_score",
                "\"MaxScore\" > 0");

            table.HasCheckConstraint(
                "CK_test_attempts_score",
                "\"Score\" IS NULL OR " +
                "(\"Score\" >= 0 AND " +
                "\"Score\" <= \"MaxScore\")");

            table.HasCheckConstraint(
                "CK_test_attempts_duration",
                "\"DurationSeconds\" IS NULL OR " +
                "\"DurationSeconds\" >= 0");

            table.HasCheckConstraint(
                "CK_test_attempts_expiration",
                "\"ExpiresAt\" IS NULL OR " +
                "\"ExpiresAt\" >= \"StartedAt\"");
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.PracticeTestId,
            x.Id
        });

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.Score)
            .HasPrecision(12, 2);

        builder.Property(x => x.MaxScore)
            .HasPrecision(12, 2);

        builder.HasIndex(x => new
        {
            x.PracticeTestId,
            x.AttemptNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.UserId,
            x.Status,
            x.StartedAt
        });

        builder.HasOne(x => x.PracticeTest)
            .WithMany(x => x.Attempts)
            .HasForeignKey(x => new
            {
                x.UserId,
                x.PracticeTestId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}