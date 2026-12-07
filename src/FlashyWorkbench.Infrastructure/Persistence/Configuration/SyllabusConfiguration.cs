using FlashyWorkbench.Core.Entities.Syllabus;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class SyllabusConfiguration
    : IEntityTypeConfiguration<Syllabus>
{
    public void Configure(
        EntityTypeBuilder<Syllabus> builder)
    {
        builder.ToTable("syllabuses");

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.Id
        });

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Subject)
            .HasMaxLength(150);

        builder.Property(x => x.Description)
            .HasColumnType("text");

        builder.Property(x => x.IsArchived)
            .HasDefaultValue(false);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.Name
        }).IsUnique();

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}