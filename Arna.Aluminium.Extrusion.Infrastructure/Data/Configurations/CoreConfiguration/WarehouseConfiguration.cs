using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouse");

        builder.HasKey(w => w.Id).HasName("PK_Warehouse");
        builder.Property(w => w.Id).ValueGeneratedOnAdd();

                builder.Property(w => w.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(w => w.CompanyId)
            .HasConstraintName("FK_Warehouse_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(w => w.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(w => w.BranchId)
            .HasConstraintName("FK_Warehouse_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(w => w.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(w => w.PlantId)
            .HasConstraintName("FK_Warehouse_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(w => w.WarehouseCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(w => w.WarehouseName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(w => w.WarehouseType)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(w => w.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(w => w.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(w => w.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(w => w.CreatedOn).IsRequired();
        builder.Property(w => w.UpdatedBy);
        builder.Property(w => w.UpdatedOn);

        builder.HasIndex(w => new { w.PlantId, w.WarehouseCode })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
