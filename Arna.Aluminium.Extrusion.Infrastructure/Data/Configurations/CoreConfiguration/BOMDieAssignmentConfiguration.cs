using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class BOMDieAssignmentConfiguration : IEntityTypeConfiguration<BOMDieAssignment>
{
    public void Configure(EntityTypeBuilder<BOMDieAssignment> builder)
    {
        builder.ToTable("BOMDieAssignment");

        builder.HasKey(d => d.Id).HasName("PK_BOMDieAssignment");
        builder.Property(d => d.Id).ValueGeneratedOnAdd();

        builder.Property(d => d.BillOfMaterialId).IsRequired();
        builder.HasOne<BillOfMaterial>()
            .WithMany()
            .HasForeignKey(d => d.BillOfMaterialId)
            .HasConstraintName("FK_BOMDieAssignment_BillOfMaterial")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(d => d.DieId).IsRequired();
        builder.HasOne<DieMaster>()
            .WithMany()
            .HasForeignKey(d => d.DieId)
            .HasConstraintName("FK_BOMDieAssignment_DieMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.PriorityNo)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(d => d.EffectiveFrom).IsRequired();
        builder.Property(d => d.EffectiveTo);

        builder.Property(d => d.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(d => d.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(d => d.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(d => d.CreatedBy).IsRequired();
        builder.Property(d => d.CreatedOn).IsRequired();

        builder.HasIndex(d => new { d.BillOfMaterialId, d.DieId }, "UQ_BOMDieAssignment_BOM_Die")
            .IsUnique()
            .HasFilter("[IsDelete] = 0");

        builder.HasIndex(d => new { d.BillOfMaterialId }, "UQ_BOMDieAssignment_Default")
            .IsUnique()
            .HasFilter("[IsDefault] = 1 AND [IsActive] = 1 AND [IsDelete] = 0");
    }
}
