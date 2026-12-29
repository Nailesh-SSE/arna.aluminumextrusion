using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class BillOfMaterialItemConfiguration : IEntityTypeConfiguration<BillOfMaterialItem>
{
    public void Configure(EntityTypeBuilder<BillOfMaterialItem> builder)
    {
        builder.ToTable("BillOfMaterialItem");

        builder.HasKey(i => i.Id).HasName("PK_BillOfMaterialItem");
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.BillOfMaterialId).IsRequired();
        builder.HasOne<BillOfMaterial>()
            .WithMany()
            .HasForeignKey(i => i.BillOfMaterialId)
            .HasConstraintName("FK_BillOfMaterialItem_BillOfMaterial")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(i => i.LineNo).IsRequired();

        builder.Property(i => i.ComponentItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(i => i.ComponentItemId)
            .HasConstraintName("FK_BillOfMaterialItem_ComponentItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.AlloyId);
        builder.HasOne<Alloy>()
            .WithMany()
            .HasForeignKey(i => i.AlloyId)
            .HasConstraintName("FK_BillOfMaterialItem_Alloy")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.QuantityPerBase)
            .IsRequired()
            .HasColumnType("decimal(18,6)");

        builder.Property(i => i.UomId).IsRequired();
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(i => i.UomId)
            .HasConstraintName("FK_BillOfMaterialItem_Uom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ScrapPercent)
            .IsRequired()
            .HasColumnType("decimal(9,4)")
            .HasDefaultValue(0m);

        builder.Property(i => i.IssueStageProcessId);
        builder.HasOne<ProcessMaster>()
            .WithMany()
            .HasForeignKey(i => i.IssueStageProcessId)
            .HasConstraintName("FK_BillOfMaterialItem_ProcessMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.IsRequired)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(i => i.Remarks)
            .HasMaxLength(500);

        builder.Property(i => i.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(i => i.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(i => i.CreatedBy).IsRequired();
        builder.Property(i => i.CreatedOn).IsRequired();

        builder.HasIndex(i => new { i.BillOfMaterialId, i.LineNo }, "UQ_BillOfMaterialItem_BillOfMaterialId_LineNo")
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
