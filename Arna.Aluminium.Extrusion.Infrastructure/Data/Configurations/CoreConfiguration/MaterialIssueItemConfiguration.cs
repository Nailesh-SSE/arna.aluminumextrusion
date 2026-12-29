using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class MaterialIssueItemConfiguration : IEntityTypeConfiguration<MaterialIssueItem>
{
    public void Configure(EntityTypeBuilder<MaterialIssueItem> builder)
    {
        builder.ToTable("MaterialIssueItem");

        builder.HasKey(i => i.Id).HasName("PK_MaterialIssueItem");
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.MaterialIssueId).IsRequired();
        builder.HasOne<MaterialIssue>()
            .WithMany()
            .HasForeignKey(i => i.MaterialIssueId)
            .HasConstraintName("FK_MaterialIssueItem_MaterialIssue")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.LineNo).IsRequired();

        builder.Property(i => i.MaterialRequestItemId);
        builder.HasOne<MaterialRequestItem>()
            .WithMany()
            .HasForeignKey(i => i.MaterialRequestItemId)
            .HasConstraintName("FK_MaterialIssueItem_MaterialRequestItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(i => i.ItemId)
            .HasConstraintName("FK_MaterialIssueItem_ItemMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.RawMaterialLotId);
        builder.HasOne<RawMaterialLot>()
            .WithMany()
            .HasForeignKey(i => i.RawMaterialLotId)
            .HasConstraintName("FK_MaterialIssueItem_RawMaterialLot")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.WarehouseId).IsRequired();
        builder.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(i => i.WarehouseId)
            .HasConstraintName("FK_MaterialIssueItem_Warehouse")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.WarehouseLocationId);
        builder.HasOne<WarehouseLocation>()
            .WithMany()
            .HasForeignKey(i => i.WarehouseLocationId)
            .HasConstraintName("FK_MaterialIssueItem_WarehouseLocation")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.IssuedQuantity).IsRequired().HasColumnType("decimal(18,6)");
        builder.Property(i => i.IssuedWeightKg).HasColumnType("decimal(18,6)");

        builder.Property(i => i.UomId).IsRequired();
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(i => i.UomId)
            .HasConstraintName("FK_MaterialIssueItem_Uom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.Remarks).HasMaxLength(500);

        builder.Property(i => i.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(i => i.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(i => i.CreatedBy).IsRequired();
        builder.Property(i => i.CreatedOn).IsRequired();

        builder.HasIndex(i => new { i.MaterialIssueId, i.LineNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_MaterialIssueItem_IssueId_LineNo");
    }
}

