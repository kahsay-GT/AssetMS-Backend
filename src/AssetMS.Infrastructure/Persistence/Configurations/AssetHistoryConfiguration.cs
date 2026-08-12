using AssetMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetMS.Infrastructure.Persistence.Configurations;

public class AssetHistoryConfiguration : IEntityTypeConfiguration<AssetHistory>
{
    public void Configure(EntityTypeBuilder<AssetHistory> builder)
    {
        builder.ToTable("asset_history");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.PreviousValue).HasMaxLength(1000);
        builder.Property(h => h.NewValue).HasMaxLength(1000);
        builder.Property(h => h.Notes).HasMaxLength(500);

        builder.HasIndex(h => h.AssetId);
        builder.HasIndex(h => h.Timestamp);

        builder.HasOne(h => h.Asset)
            .WithMany(a => a.History)
            .HasForeignKey(h => h.AssetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(h => h.PerformedBy)
            .WithMany()
            .HasForeignKey(h => h.PerformedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
