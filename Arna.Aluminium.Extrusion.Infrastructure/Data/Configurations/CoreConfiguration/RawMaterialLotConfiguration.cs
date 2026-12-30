using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class RawMaterialLotConfiguration : IEntityTypeConfiguration<RawMaterialLot>
{
    public void Configure(EntityTypeBuilder<RawMaterialLot> builder)
    {
        builder.ToTable("RawMaterialLot");

        builder.HasKey(r => r.Id).HasName("PK_RawMaterialLot");
        builder.Property(r => r.Id).ValueGeneratedOnAdd();

                builder.Property(r => r.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(r => r.CompanyId)
            .HasConstraintName("FK_RawMaterialLot_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(r => r.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(r => r.BranchId)
            .HasConstraintName("FK_RawMaterialLot_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(r => r.PlantId)
            .HasConstraintName("FK_RawMaterialLot_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.LotNumber).IsRequired().HasMaxLength(50);

        builder.Property(r => r.GoodsReceiptItemId);
        builder.HasOne<GoodsReceiptItem>()
            .WithMany()
            .HasForeignKey(r => r.GoodsReceiptItemId)
            .HasConstraintName("FK_RawMaterialLot_GoodsReceiptItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.ItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(r => r.ItemId)
            .HasConstraintName("FK_RawMaterialLot_ItemMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.AlloyId).IsRequired();
        builder.HasOne<Alloy>()
            .WithMany()
            .HasForeignKey(r => r.AlloyId)
            .HasConstraintName("FK_RawMaterialLot_Alloy")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.HeatNumber).IsRequired().HasMaxLength(50);
        builder.Property(r => r.SourceType).IsRequired().HasMaxLength(30);

        builder.Property(r => r.SupplierId);
        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(r => r.SupplierId)
            .HasConstraintName("FK_RawMaterialLot_Supplier")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.DiameterMm).HasColumnType("decimal(18,3)");
        builder.Property(r => r.CutLengthMm).HasColumnType("decimal(18,3)");
        builder.Property(r => r.ReceivedPieces).IsRequired().HasColumnType("decimal(18,6)");
        builder.Property(r => r.CurrentPieces).IsRequired().HasColumnType("decimal(18,6)");
        builder.Property(r => r.ReceivedWeightKg).IsRequired().HasColumnType("decimal(18,6)");
        builder.Property(r => r.CurrentWeightKg).IsRequired().HasColumnType("decimal(18,6)");

        builder.Property(r => r.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(r => r.StatusId)
            .HasConstraintName("FK_RawMaterialLot_Status")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.Remarks).HasMaxLength(500);

        builder.Property(r => r.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(r => r.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(r => r.CreatedBy).IsRequired();
        builder.Property(r => r.CreatedOn).IsRequired();

        builder.HasIndex(r => new { r.BranchId, r.PlantId, r.LotNumber })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_RawMaterialLot_Branch_Plant_LotNumber");
    }
}

