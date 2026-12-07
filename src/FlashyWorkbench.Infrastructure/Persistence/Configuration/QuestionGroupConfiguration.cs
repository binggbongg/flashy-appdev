using FlashyWorkbench.Core.Entities.PracticeTests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class QuestionGroupConfiguration
    : IEntityTypeConfiguration<QuestionGroup>
{
    public void Configure(
        EntityTypeBuilder<QuestionGroup> builder)
    {
        builder.ToTable("question_groups", table =>
        {
            table.HasCheckConstraint(
                "CK_question_groups_sort_order",
                "\"SortOrder\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.PracticeTestId,
            x.Id
        });

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Instructions)
            .HasColumnType("text");

        builder.HasIndex(x => new
        {
            x.PracticeTestId,
            x.SortOrder
        }).IsUnique();

        builder.HasOne(x => x.PracticeTest)
            .WithMany(x => x.QuestionGroups)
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