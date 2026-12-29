using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class SalesOrderItemConfiguration : IEntityTypeConfiguration<SalesOrderItem>
{
    public void Configure(EntityTypeBuilder<SalesOrderItem> builder)
    {
        builder.ToTable("SalesOrderItem");

        builder.HasKey(i => i.Id).HasName("PK_SalesOrderItem");
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.SalesOrderId).IsRequired();
        builder.HasOne<SalesOrder>()
            .WithMany()
            .HasForeignKey(i => i.SalesOrderId)
            .HasConstraintName("FK_SalesOrderItem_SalesOrder")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(i => i.LineNo).IsRequired();

        builder.Property(i => i.ItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(i => i.ItemId)
            .HasConstraintName("FK_SalesOrderItem_ItemMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ProfileId);
        builder.HasOne<ProfileMaster>()
            .WithMany()
            .HasForeignKey(i => i.ProfileId)
            .HasConstraintName("FK_SalesOrderItem_ProfileMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.AlloyId);
        builder.HasOne<Alloy>()
            .WithMany()
            .HasForeignKey(i => i.AlloyId)
            .HasConstraintName("FK_SalesOrderItem_Alloy")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.TemperId);
        builder.HasOne<Temper>()
            .WithMany()
            .HasForeignKey(i => i.TemperId)
            .HasConstraintName("FK_SalesOrderItem_Temper")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.FinishMasterId);
        builder.HasOne<FinishMaster>()
            .WithMany()
            .HasForeignKey(i => i.FinishMasterId)
            .HasConstraintName("FK_SalesOrderItem_FinishMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.RequiredLengthMm)
            .HasColumnType("decimal(18,3)");

        builder.Property(i => i.OrderQuantity)
            .IsRequired()
            .HasColumnType("decimal(18,3)");

        builder.Property(i => i.UomId).IsRequired();
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(i => i.UomId)
            .HasConstraintName("FK_SalesOrderItem_Uom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.CustomerSpecification)
            .HasMaxLength(2000);

        builder.Property(i => i.Remarks)
            .HasMaxLength(1000);

        builder.Property(i => i.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(i => i.StatusId)
            .HasConstraintName("FK_SalesOrderItem_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.DrawingRevision)
            .HasMaxLength(30);

        builder.Property(i => i.DrawingDocumentPath)
            .HasMaxLength(500);

        builder.Property(i => i.PieceCount);
        builder.Property(i => i.TheoreticalWeightPerPieceKg).HasColumnType("decimal(18,3)");
        builder.Property(i => i.TotalWeightKg).HasColumnType("decimal(18,3)");
        builder.Property(i => i.UnitPrice).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(i => i.TaxPercent).HasColumnType("decimal(5,2)").HasDefaultValue(0);
        builder.Property(i => i.TaxAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(i => i.LineTotal).HasColumnType("decimal(18,2)").HasDefaultValue(0);

        builder.Property(i => i.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(i => i.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(i => i.CreatedBy).IsRequired();
        builder.Property(i => i.CreatedOn).IsRequired();

        builder.HasIndex(i => new { i.SalesOrderId, i.LineNo }, "UQ_SalesOrderItem_SalesOrderId_LineNo")
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
