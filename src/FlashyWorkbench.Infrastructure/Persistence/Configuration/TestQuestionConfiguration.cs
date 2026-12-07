using FlashyWorkbench.Core.Entities.PracticeTests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class TestQuestionConfiguration
    : IEntityTypeConfiguration<TestQuestion>
{
    public void Configure(
        EntityTypeBuilder<TestQuestion> builder)
    {
        builder.ToTable("test_questions", table =>
        {
            table.HasCheckConstraint(
                "CK_test_questions_points",
                "\"Points\" > 0");

            table.HasCheckConstraint(
                "CK_test_questions_sort_order",
                "\"SortOrder\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.PracticeTestId,
            x.Id
        });

        builder.Property(x => x.QuestionType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.QuestionText)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(x => x.CorrectAnswer)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(x => x.Explanation)
            .HasColumnType("text");

        builder.Property(x => x.AcceptedAnswersJson)
            .HasColumnType("jsonb");

        builder.Property(x => x.TopicNameSnapshot)
            .HasMaxLength(200);

        builder.Property(x => x.Points)
            .HasPrecision(10, 2)
            .HasDefaultValue(1.0m);

        builder.HasIndex(x => new
        {
            x.QuestionGroupId,
            x.SortOrder
        }).IsUnique();

        builder.HasOne(x => x.QuestionGroup)
            .WithMany(x => x.Questions)
            .HasForeignKey(x => new
            {
                x.UserId,
                x.PracticeTestId,
                x.QuestionGroupId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.PracticeTestId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SourceFlashcard)
            .WithMany()
            .HasForeignKey(x => new
            {
                x.UserId,
                x.SourceFlashcardId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SyllabusTopic)
            .WithMany()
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
            .OnDelete(DeleteBehavior.Restrict);
    }
}