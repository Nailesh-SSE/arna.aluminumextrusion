using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class BilletHeatingChargeItemConfiguration : IEntityTypeConfiguration<BilletHeatingChargeItem>
{
    public void Configure(EntityTypeBuilder<BilletHeatingChargeItem> builder)
    {
        builder.ToTable("BilletHeatingChargeItem");
        builder.HasKey(e => e.Id).HasName("PK_BilletHeatingChargeItem");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.BilletHeatingChargeId).IsRequired();
        builder.HasOne<BilletHeatingCharge>().WithMany().HasForeignKey(e => e.BilletHeatingChargeId).HasConstraintName("FK_BilletHeatingChargeItem_Charge").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.MaterialIssueItemId).IsRequired();
        builder.HasOne<MaterialIssueItem>().WithMany().HasForeignKey(e => e.MaterialIssueItemId).HasConstraintName("FK_BilletHeatingChargeItem_MaterialIssueItem").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.RawMaterialLotId).IsRequired();
        builder.HasOne<RawMaterialLot>().WithMany().HasForeignKey(e => e.RawMaterialLotId).HasConstraintName("FK_BilletHeatingChargeItem_RawMaterialLot").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.AllocatedQuantity).IsRequired().HasColumnType("decimal(18,3)");
        builder.Property(e => e.AllocatedUomId).IsRequired();
        builder.HasOne<Uom>().WithMany().HasForeignKey(e => e.AllocatedUomId).HasConstraintName("FK_BilletHeatingChargeItem_AllocatedUom").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.HeatedQuantity).IsRequired().HasColumnType("decimal(18,3)");
        builder.Property(e => e.HeatedUomId).IsRequired();
        builder.HasOne<Uom>().WithMany().HasForeignKey(e => e.HeatedUomId).HasConstraintName("FK_BilletHeatingChargeItem_HeatedUom").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.NoOfBillets).IsRequired();
        builder.Property(e => e.BilletDiameter).HasColumnType("decimal(10,2)");
        builder.Property(e => e.BilletLength).HasColumnType("decimal(10,2)");
        builder.Property(e => e.Remarks).HasMaxLength(1000);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();

        builder.HasIndex(e => new { e.BilletHeatingChargeId, e.MaterialIssueItemId })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_BilletHeatingChargeItem_Charge_IssueItem");
    }
}
