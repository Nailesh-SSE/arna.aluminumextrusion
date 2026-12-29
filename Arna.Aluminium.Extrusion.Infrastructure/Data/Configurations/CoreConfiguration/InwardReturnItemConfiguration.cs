using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class InwardReturnItemConfiguration : IEntityTypeConfiguration<InwardReturnItem>
{
    public void Configure(EntityTypeBuilder<InwardReturnItem> builder)
    {
        builder.ToTable("InwardReturnItem");

        builder.HasKey(i => i.Id).HasName("PK_InwardReturnItem");
        builder.Property(i => i.Id).ValueGeneratedOnAdd();

        builder.Property(i => i.InwardReturnId).IsRequired();
        builder.HasOne<InwardReturn>()
            .WithMany()
            .HasForeignKey(i => i.InwardReturnId)
            .HasConstraintName("FK_InwardReturnItem_InwardReturn")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.LineNo).IsRequired();

        builder.Property(i => i.QualityCheckItemId);
        builder.HasOne<QualityCheckItem>()
            .WithMany()
            .HasForeignKey(i => i.QualityCheckItemId)
            .HasConstraintName("FK_InwardReturnItem_QualityCheckItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.RawMaterialLotId);
        builder.HasOne<RawMaterialLot>()
            .WithMany()
            .HasForeignKey(i => i.RawMaterialLotId)
            .HasConstraintName("FK_InwardReturnItem_RawMaterialLot")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.ReturnQuantity).IsRequired().HasColumnType("decimal(18,6)");
        builder.Property(i => i.ReturnWeightKg).HasColumnType("decimal(18,6)");

        builder.Property(i => i.ReasonCodeId);
        builder.HasOne<ReasonCode>()
            .WithMany()
            .HasForeignKey(i => i.ReasonCodeId)
            .HasConstraintName("FK_InwardReturnItem_ReasonCode")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(i => i.Remarks).HasMaxLength(500);

        builder.Property(i => i.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(i => i.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(i => i.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(i => i.CreatedOn).IsRequired();
        builder.Property(i => i.UpdatedBy);
        builder.Property(i => i.UpdatedOn);

        builder.HasIndex(i => new { i.InwardReturnId, i.LineNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_InwardReturnItem_ReturnId_LineNo");
    }
}
