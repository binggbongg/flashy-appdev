using FlashyWorkbench.Core.Entities.Integrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class GoogleSheetMappingConfiguration
    : IEntityTypeConfiguration<GoogleSheetMapping>
{
    public void Configure(
        EntityTypeBuilder<GoogleSheetMapping> builder)
    {
        builder.ToTable("google_sheet_mappings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LastSyncedContentJson)
            .HasColumnType("jsonb");

        builder.HasIndex(x => new
        {
            x.GoogleSheetConnectionId,
            x.FlashcardId
        }).IsUnique();

        builder.HasOne(x => x.Connection)
            .WithMany(x => x.Mappings)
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

        builder.HasOne(x => x.Flashcard)
            .WithMany()
            .HasForeignKey(x => new
            {
                x.UserId,
                x.FlashcardId
            })
            .HasPrincipalKey(x => new
            {
                x.UserId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}