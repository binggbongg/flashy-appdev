using FlashyWorkbench.Core.Entities.PracticeTests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class PracticeTestConfiguration
    : IEntityTypeConfiguration<PracticeTest>
{
    public void Configure(
        EntityTypeBuilder<PracticeTest> builder)
    {
        builder.ToTable("practice_tests", table =>
        {
            table.HasCheckConstraint(
                "CK_practice_tests_question_count",
                "\"RequestedQuestionCount\" > 0");

            table.HasCheckConstraint(
                "CK_practice_tests_time_limit",
                "\"TimeLimitMinutes\" IS NULL OR " +
                "\"TimeLimitMinutes\" > 0");
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.Id
        });

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasColumnType("text");

        builder.Property(x => x.GenerationMode)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.GenerationSettingsJson)
            .HasColumnType("jsonb");

        builder.Property(x => x.IsArchived)
            .HasDefaultValue(false);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.IsArchived,
            x.CreatedAt
        });

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Syllabus)
            .WithMany()
            .HasForeignKey(x => new
            {
                x.UserId,
                x.SyllabusId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}