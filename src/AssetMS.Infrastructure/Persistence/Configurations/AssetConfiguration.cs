using AssetMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetMS.Infrastructure.Persistence.Configurations;

public class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.ToTable("assets");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AssetNumber).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(300);
        builder.Property(a => a.Description).HasMaxLength(1000);
        builder.Property(a => a.SerialNumber).HasMaxLength(200);
        builder.Property(a => a.Manufacturer).HasMaxLength(200);
        builder.Property(a => a.Model).HasMaxLength(200);
        builder.Property(a => a.PurchaseCost).HasColumnType("decimal(18,2)");

        builder.HasIndex(a => a.AssetNumber).IsUnique();
        builder.HasIndex(a => a.SerialNumber);
        builder.HasIndex(a => a.Status);
        builder.HasIndex(a => a.CategoryId);
        builder.HasIndex(a => a.OrganizationUnitId);
        builder.HasIndex(a => a.IsArchived);

        builder.HasOne(a => a.Category)
            .WithMany(c => c.Assets)
            .HasForeignKey(a => a.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.OrganizationUnit)
            .WithMany(o => o.Assets)
            .HasForeignKey(a => a.OrganizationUnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
