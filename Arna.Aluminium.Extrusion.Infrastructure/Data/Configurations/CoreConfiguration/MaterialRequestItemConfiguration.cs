using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class MaterialRequestItemConfiguration : IEntityTypeConfiguration<MaterialRequestItem>
{
    public void Configure(EntityTypeBuilder<MaterialRequestItem> builder)
    {
        builder.ToTable("MaterialRequestItem");

        builder.HasKey(i => i.Id).HasName("PK_MaterialRequestItem");
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.MaterialRequestId).IsRequired();
        builder.HasOne<MaterialRequest>()
            .WithMany()
            .HasForeignKey(i => i.MaterialRequestId)
            .HasConstraintName("FK_MaterialRequestItem_MaterialRequest")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.LineNo).IsRequired();

        builder.Property(i => i.ProductionOrderItemId);
        builder.HasOne<ProductionOrderItem>()
            .WithMany()
            .HasForeignKey(i => i.ProductionOrderItemId)
            .HasConstraintName("FK_MaterialRequestItem_ProductionOrderItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.BillOfMaterialItemId);
        builder.HasOne<BillOfMaterialItem>()
            .WithMany()
            .HasForeignKey(i => i.BillOfMaterialItemId)
            .HasConstraintName("FK_MaterialRequestItem_BOMItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(i => i.ItemId)
            .HasConstraintName("FK_MaterialRequestItem_ItemMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.AlloyId);
        builder.HasOne<Alloy>()
            .WithMany()
            .HasForeignKey(i => i.AlloyId)
            .HasConstraintName("FK_MaterialRequestItem_Alloy")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.RequestedQuantity).HasColumnType("decimal(18,6)");

        builder.Property(i => i.UomId).IsRequired();
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(i => i.UomId)
            .HasConstraintName("FK_MaterialRequestItem_Uom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.RequestedWeight).HasColumnType("decimal(18,6)");

        builder.Property(i => i.RequiredByProcessId);
        builder.HasOne<ProcessMaster>()
            .WithMany()
            .HasForeignKey(i => i.RequiredByProcessId)
            .HasConstraintName("FK_MaterialRequestItem_ProcessMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.RequiredByDate);
        builder.Property(i => i.Priority).IsRequired().HasDefaultValue(1);
        builder.Property(i => i.Remarks).HasMaxLength(500);

        builder.Property(i => i.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(i => i.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(i => i.CreatedBy).IsRequired();
        builder.Property(i => i.CreatedOn).IsRequired();

        builder.HasIndex(i => new { i.MaterialRequestId, i.LineNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_MaterialRequestItem_RequestId_LineNo");
    }
}

