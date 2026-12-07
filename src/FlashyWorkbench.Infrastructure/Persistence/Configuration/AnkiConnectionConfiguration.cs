using FlashyWorkbench.Core.Entities.Integrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashyWorkbench.Infrastructure.Persistence.Configurations;

public class AnkiConnectionConfiguration
    : IEntityTypeConfiguration<AnkiConnection>
{
    public void Configure(
        EntityTypeBuilder<AnkiConnection> builder)
    {
        builder.ToTable("anki_connections");

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.UserId,
            x.Id
        });

        builder.Property(x => x.ConnectionName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.ProfileName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.CollectionKey
        }).IsUnique();

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}