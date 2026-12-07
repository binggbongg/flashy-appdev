using FlashyWorkbench.Core.Entities.PracticeTests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class TestQuestionOptionConfiguration
    : IEntityTypeConfiguration<TestQuestionOption>
{
    public void Configure(
        EntityTypeBuilder<TestQuestionOption> builder)
    {
        builder.ToTable("test_question_options", table =>
        {
            table.HasCheckConstraint(
                "CK_test_question_options_sort_order",
                "\"SortOrder\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.PracticeTestId,
            x.TestQuestionId,
            x.Id
        });

        builder.Property(x => x.OptionText)
            .IsRequired()
            .HasColumnType("text");

        builder.HasIndex(x => new
        {
            x.TestQuestionId,
            x.SortOrder
        }).IsUnique();

        builder.HasIndex(x => x.TestQuestionId)
            .IsUnique()
            .HasFilter("\"IsCorrect\" = TRUE");

        builder.HasOne(x => x.TestQuestion)
            .WithMany(x => x.Options)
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
    }
}