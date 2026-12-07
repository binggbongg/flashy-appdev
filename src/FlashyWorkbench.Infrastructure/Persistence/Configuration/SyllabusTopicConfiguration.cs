using FlashyWorkbench.Core.Entities.Syllabus;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class SyllabusTopicConfiguration
    : IEntityTypeConfiguration<SyllabusTopic>
{
    public void Configure(
        EntityTypeBuilder<SyllabusTopic> builder)
    {
        builder.ToTable("syllabus_topics", table =>
        {
            table.HasCheckConstraint(
                "CK_syllabus_topics_weight",
                "\"Weight\" > 0");

            table.HasCheckConstraint(
                "CK_syllabus_topics_target_card_count",
                "\"TargetCardCount\" >= 0");

            table.HasCheckConstraint(
                "CK_syllabus_topics_parent",
                "\"ParentTopicId\" IS NULL OR " +
                "\"ParentTopicId\" <> \"Id\"");
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.Id
        });

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.SyllabusId,
            x.Id
        });

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasColumnType("text");

        builder.Property(x => x.Weight)
            .HasPrecision(10, 4)
            .HasDefaultValue(1.0m);

        builder.Property(x => x.TargetCardCount)
            .HasDefaultValue(0);

        builder.Property(x => x.IsArchived)
            .HasDefaultValue(false);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.SyllabusId,
            x.ParentTopicId,
            x.SortOrder
        });

        builder.HasOne(x => x.Syllabus)
            .WithMany(x => x.Topics)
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

        builder.HasOne(x => x.ParentTopic)
            .WithMany(x => x.ChildTopics)
            .HasForeignKey(x => new
            {
                x.UserId,
                x.SyllabusId,
                x.ParentTopicId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.SyllabusId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}