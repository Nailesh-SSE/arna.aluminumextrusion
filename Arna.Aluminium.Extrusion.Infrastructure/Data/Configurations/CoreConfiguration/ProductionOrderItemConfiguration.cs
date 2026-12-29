using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProductionOrderItemConfiguration : IEntityTypeConfiguration<ProductionOrderItem>
{
    public void Configure(EntityTypeBuilder<ProductionOrderItem> builder)
    {
        builder.ToTable("ProductionOrderItem");

        builder.HasKey(i => i.Id).HasName("PK_ProductionOrderItem");
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.ProductionOrderId).IsRequired();
        builder.HasOne<ProductionOrder>()
            .WithMany()
            .HasForeignKey(i => i.ProductionOrderId)
            .HasConstraintName("FK_ProductionOrderItem_ProductionOrder")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.LineNo).IsRequired();

        builder.Property(i => i.SalesOrderItemId);
        builder.HasOne<SalesOrderItem>()
            .WithMany()
            .HasForeignKey(i => i.SalesOrderItemId)
            .HasConstraintName("FK_ProductionOrderItem_SalesOrderItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(i => i.ItemId)
            .HasConstraintName("FK_ProductionOrderItem_ItemMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ProfileId);
        builder.HasOne<ProfileMaster>()
            .WithMany()
            .HasForeignKey(i => i.ProfileId)
            .HasConstraintName("FK_ProductionOrderItem_ProfileMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.AlloyId);
        builder.HasOne<Alloy>()
            .WithMany()
            .HasForeignKey(i => i.AlloyId)
            .HasConstraintName("FK_ProductionOrderItem_Alloy")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.TemperId);
        builder.HasOne<Temper>()
            .WithMany()
            .HasForeignKey(i => i.TemperId)
            .HasConstraintName("FK_ProductionOrderItem_Temper")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.RequiredLengthMm).HasColumnType("decimal(18,3)");
        builder.Property(i => i.PlannedQuantity).IsRequired().HasColumnType("decimal(18,6)");

        builder.Property(i => i.UomId).IsRequired();
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(i => i.UomId)
            .HasConstraintName("FK_ProductionOrderItem_Uom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.Remarks).HasMaxLength(1000);
        builder.Property(i => i.DrawingRevision).HasMaxLength(30);
        builder.Property(i => i.ProfileRevisionNo);

        builder.Property(i => i.BOMId);
        builder.HasOne<BillOfMaterial>()
            .WithMany()
            .HasForeignKey(i => i.BOMId)
            .HasConstraintName("FK_ProductionOrderItem_BOM")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ProcessRouteId).IsRequired();
        builder.HasOne<ProcessRouteMaster>()
            .WithMany()
            .HasForeignKey(i => i.ProcessRouteId)
            .HasConstraintName("FK_ProductionOrderItem_ProcessRoute")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.TechnicalFeasibilityReviewId);
        builder.HasOne<TechnicalFeasibilityReview>()
            .WithMany()
            .HasForeignKey(i => i.TechnicalFeasibilityReviewId)
            .HasConstraintName("FK_ProductionOrderItem_TechnicalReview")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.DieId);
        builder.HasOne<DieMaster>()
            .WithMany()
            .HasForeignKey(i => i.DieId)
            .HasConstraintName("FK_ProductionOrderItem_DieMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.FinishMasterId);
        builder.HasOne<FinishMaster>()
            .WithMany()
            .HasForeignKey(i => i.FinishMasterId)
            .HasConstraintName("FK_ProductionOrderItem_FinishMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(i => i.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(i => i.CreatedBy).IsRequired();
        builder.Property(i => i.CreatedOn).IsRequired();

        builder.HasIndex(i => new { i.ProductionOrderId, i.LineNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_ProductionOrderItem_OrderId_LineNo");
    }
}

