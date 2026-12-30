using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class StockBalanceConfiguration : IEntityTypeConfiguration<StockBalance>
{
    public void Configure(EntityTypeBuilder<StockBalance> builder)
    {
        builder.ToTable("StockBalance");

        builder.HasKey(s => s.Id).HasName("PK_StockBalance");
        builder.Property(s => s.Id).ValueGeneratedOnAdd();

                builder.Property(s => s.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(s => s.CompanyId)
            .HasConstraintName("FK_StockBalance_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(s => s.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(s => s.BranchId)
            .HasConstraintName("FK_StockBalance_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(s => s.PlantId)
            .HasConstraintName("FK_StockBalance_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.WarehouseId).IsRequired();
        builder.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(s => s.WarehouseId)
            .HasConstraintName("FK_StockBalance_Warehouse")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.WarehouseLocationId);
        builder.HasOne<WarehouseLocation>()
            .WithMany()
            .HasForeignKey(s => s.WarehouseLocationId)
            .HasConstraintName("FK_StockBalance_WarehouseLocation")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.ItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(s => s.ItemId)
            .HasConstraintName("FK_StockBalance_ItemMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.RawMaterialLotId);
        builder.HasOne<RawMaterialLot>()
            .WithMany()
            .HasForeignKey(s => s.RawMaterialLotId)
            .HasConstraintName("FK_StockBalance_RawMaterialLot")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.Quantity).IsRequired().HasColumnType("decimal(18,6)");
        builder.Property(s => s.WeightKg).HasColumnType("decimal(18,6)");
        builder.Property(s => s.ReservedQuantity).IsRequired().HasColumnType("decimal(18,6)").HasDefaultValue(0m);
        builder.Property(s => s.ReservedWeightKg).HasColumnType("decimal(18,6)").HasDefaultValue(0m);

        builder.Property(s => s.UomId).IsRequired();
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(s => s.UomId)
            .HasConstraintName("FK_StockBalance_Uom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.LastMovementDate).IsRequired();

        builder.Property(s => s.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(s => s.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(s => s.CreatedBy).IsRequired();
        builder.Property(s => s.CreatedOn).IsRequired();

        builder.HasIndex(s => new { s.BranchId, s.PlantId, s.WarehouseId, s.WarehouseLocationId, s.ItemId, s.RawMaterialLotId })
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("IX_StockBalance_Location_Item_Lot");
    }
}
