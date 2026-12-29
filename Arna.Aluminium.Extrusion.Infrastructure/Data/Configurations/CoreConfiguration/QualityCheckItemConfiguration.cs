using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class QualityCheckItemConfiguration : IEntityTypeConfiguration<QualityCheckItem>
{
    public void Configure(EntityTypeBuilder<QualityCheckItem> builder)
    {
        builder.ToTable("QualityCheckItem");

        builder.HasKey(i => i.Id).HasName("PK_QualityCheckItem");
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.QualityCheckId).IsRequired();
        builder.HasOne<QualityCheck>()
            .WithMany()
            .HasForeignKey(i => i.QualityCheckId)
            .HasConstraintName("FK_QualityCheckItem_QualityCheck")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.LineNo).IsRequired();

        builder.Property(i => i.GoodsReceiptItemId);
        builder.HasOne<GoodsReceiptItem>()
            .WithMany()
            .HasForeignKey(i => i.GoodsReceiptItemId)
            .HasConstraintName("FK_QualityCheckItem_GoodsReceiptItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.RawMaterialLotId);
        builder.HasOne<RawMaterialLot>()
            .WithMany()
            .HasForeignKey(i => i.RawMaterialLotId)
            .HasConstraintName("FK_QualityCheckItem_RawMaterialLot")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.SampledQuantity).IsRequired().HasColumnType("decimal(18,6)").HasDefaultValue(0m);
        builder.Property(i => i.AcceptedQuantity).IsRequired().HasColumnType("decimal(18,6)").HasDefaultValue(0m);
        builder.Property(i => i.RejectedQuantity).IsRequired().HasColumnType("decimal(18,6)").HasDefaultValue(0m);
        builder.Property(i => i.AcceptedWeightKg).HasColumnType("decimal(18,6)");
        builder.Property(i => i.RejectedWeightKg).HasColumnType("decimal(18,6)");

        builder.Property(i => i.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(i => i.StatusId)
            .HasConstraintName("FK_QualityCheckItem_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ReasonCodeId);
        builder.HasOne<ReasonCode>()
            .WithMany()
            .HasForeignKey(i => i.ReasonCodeId)
            .HasConstraintName("FK_QualityCheckItem_ReasonCode")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.Disposition).IsRequired().HasMaxLength(30).HasDefaultValue("PENDING");
        builder.Property(i => i.IsReleasedToStock).IsRequired().HasDefaultValue(false);
        builder.Property(i => i.Remarks).HasMaxLength(1000);

        builder.Property(i => i.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(i => i.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(i => i.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(i => i.CreatedOn).IsRequired();
        builder.Property(i => i.UpdatedBy);
        builder.Property(i => i.UpdatedOn);

        builder.HasIndex(i => new { i.QualityCheckId, i.LineNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_QualityCheckItem_CheckId_LineNo");
    }
}
