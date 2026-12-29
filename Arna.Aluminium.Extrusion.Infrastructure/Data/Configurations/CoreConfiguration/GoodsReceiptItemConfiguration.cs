using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class GoodsReceiptItemConfiguration : IEntityTypeConfiguration<GoodsReceiptItem>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptItem> builder)
    {
        builder.ToTable("GoodsReceiptItem");

        builder.HasKey(i => i.Id).HasName("PK_GoodsReceiptItem");
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.GoodsReceiptId).IsRequired();
        builder.HasOne<GoodsReceipt>()
            .WithMany()
            .HasForeignKey(i => i.GoodsReceiptId)
            .HasConstraintName("FK_GoodsReceiptItem_GoodsReceipt")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.LineNo).IsRequired();

        builder.Property(i => i.ItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(i => i.ItemId)
            .HasConstraintName("FK_GoodsReceiptItem_ItemMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.AlloyId);
        builder.HasOne<Alloy>()
            .WithMany()
            .HasForeignKey(i => i.AlloyId)
            .HasConstraintName("FK_GoodsReceiptItem_Alloy")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ReceivedQuantity).IsRequired().HasColumnType("decimal(18,6)");

        builder.Property(i => i.UomId).IsRequired();
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(i => i.UomId)
            .HasConstraintName("FK_GoodsReceiptItem_Uom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ReceivedWeightKg).HasColumnType("decimal(18,6)");
        builder.Property(i => i.HeatNumber).HasMaxLength(50);
        builder.Property(i => i.DiameterMm).HasColumnType("decimal(18,3)");
        builder.Property(i => i.LengthMm).HasColumnType("decimal(18,3)");

        builder.Property(i => i.WarehouseId);
        builder.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(i => i.WarehouseId)
            .HasConstraintName("FK_GoodsReceiptItem_Warehouse")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.WarehouseLocationId);
        builder.HasOne<WarehouseLocation>()
            .WithMany()
            .HasForeignKey(i => i.WarehouseLocationId)
            .HasConstraintName("FK_GoodsReceiptItem_WarehouseLocation")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.DieId);
        builder.HasOne<DieMaster>()
            .WithMany()
            .HasForeignKey(i => i.DieId)
            .HasConstraintName("FK_GoodsReceiptItem_DieMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.Remarks).HasMaxLength(500);

        builder.Property(i => i.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(i => i.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(i => i.CreatedBy).IsRequired();
        builder.Property(i => i.CreatedOn).IsRequired();

        builder.HasIndex(i => new { i.GoodsReceiptId, i.LineNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_GoodsReceiptItem_ReceiptId_LineNo");
    }
}

