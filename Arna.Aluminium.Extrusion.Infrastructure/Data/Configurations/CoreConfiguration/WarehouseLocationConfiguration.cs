using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class WarehouseLocationConfiguration : IEntityTypeConfiguration<WarehouseLocation>
{
    public void Configure(EntityTypeBuilder<WarehouseLocation> builder)
    {
        builder.ToTable("WarehouseLocation");

        builder.HasKey(w => w.Id).HasName("PK_WarehouseLocation");
        builder.Property(w => w.Id).ValueGeneratedOnAdd();

        builder.Property(w => w.WarehouseId).IsRequired();
        builder.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(w => w.WarehouseId)
            .HasConstraintName("FK_WarehouseLocation_Warehouse")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(w => w.LocationCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(w => w.LocationName)
            .HasMaxLength(100);

        builder.Property(w => w.LocationType)
            .HasMaxLength(30);

        builder.Property(w => w.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(w => w.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(w => w.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(w => w.CreatedOn).IsRequired();
        builder.Property(w => w.UpdatedBy);
        builder.Property(w => w.UpdatedOn);

        builder.HasIndex(w => new { w.WarehouseId, w.LocationCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
