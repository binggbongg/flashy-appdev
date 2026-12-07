using FlashyWorkbench.Core.Entities.Integrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class GoogleSheetConnectionConfiguration
    : IEntityTypeConfiguration<GoogleSheetConnection>
{
    public void Configure(
        EntityTypeBuilder<GoogleSheetConnection> builder)
    {
        builder.ToTable("google_sheet_connections");

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.Id
        });

        builder.Property(x => x.SpreadsheetId)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.SheetName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.SpreadsheetName)
            .HasMaxLength(255);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.SpreadsheetId,
            x.SheetId
        }).IsUnique();

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}