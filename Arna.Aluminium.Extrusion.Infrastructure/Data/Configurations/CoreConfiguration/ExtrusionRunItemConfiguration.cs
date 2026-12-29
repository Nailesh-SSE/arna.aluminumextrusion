using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ExtrusionRunItemConfiguration : IEntityTypeConfiguration<ExtrusionRunItem>
{
    public void Configure(EntityTypeBuilder<ExtrusionRunItem> builder)
    {
        builder.ToTable("ExtrusionRunItem");
        builder.HasKey(e => e.Id).HasName("PK_ExtrusionRunItem");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.ExtrusionRunId).IsRequired();
        builder.HasOne<ExtrusionRun>().WithMany().HasForeignKey(e => e.ExtrusionRunId).HasConstraintName("FK_ExtrusionRunItem_ExtrusionRun").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.BilletHeatingChargeItemId).IsRequired();
        builder.HasOne<BilletHeatingChargeItem>().WithMany().HasForeignKey(e => e.BilletHeatingChargeItemId).HasConstraintName("FK_ExtrusionRunItem_ChargeItem").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.SequenceNo).IsRequired();
        builder.Property(e => e.InputWeight).HasColumnType("decimal(18,3)");
        builder.Property(e => e.OutputWeight).HasColumnType("decimal(18,3)");
        builder.Property(e => e.ButtScrapWeight).HasColumnType("decimal(18,3)");

        builder.Property(e => e.StatusId).IsRequired();
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(e => e.StatusId).HasConstraintName("FK_ExtrusionRunItem_Status").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.Remarks).HasMaxLength(1000);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();

        builder.HasIndex(e => new { e.ExtrusionRunId, e.SequenceNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0")
            .HasDatabaseName("UQ_ExtrusionRunItem_RunId_SequenceNo");
    }
}
