using FlashyWorkbench.Core.Entities.PracticeTests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class TestAttemptAnswerConfiguration
    : IEntityTypeConfiguration<TestAttemptAnswer>
{
    public void Configure(
        EntityTypeBuilder<TestAttemptAnswer> builder)
    {
        builder.ToTable("test_attempt_answers", table =>
        {
            table.HasCheckConstraint(
                "CK_test_attempt_answers_points",
                "\"PointsAwarded\" IS NULL OR " +
                "\"PointsAwarded\" >= 0");

            table.HasCheckConstraint(
                "CK_test_attempt_answers_input",
                "\"SelectedOptionId\" IS NULL OR " +
                "\"AnswerText\" IS NULL");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AnswerText)
            .HasColumnType("text");

        builder.Property(x => x.PointsAwarded)
            .HasPrecision(10, 2);

        builder.HasIndex(x => new
        {
            x.TestAttemptId,
            x.TestQuestionId
        }).IsUnique();

        builder.HasOne(x => x.TestAttempt)
            .WithMany(x => x.Answers)
            .HasForeignKey(x => new
            {
                x.UserId,
                x.PracticeTestId,
                x.TestAttemptId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.PracticeTestId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TestQuestion)
            .WithMany()
            .HasForeignKey(x => new
            {
                x.UserId,
                x.PracticeTestId,
                x.TestQuestionId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.PracticeTestId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SelectedOption)
            .WithMany()
            .HasForeignKey(x => new
            {
                x.UserId,
                x.PracticeTestId,
                x.TestQuestionId,
                x.SelectedOptionId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.PracticeTestId,
                x.TestQuestionId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}