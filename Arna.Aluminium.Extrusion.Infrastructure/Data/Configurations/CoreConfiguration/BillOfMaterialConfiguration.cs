using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class BillOfMaterialConfiguration : IEntityTypeConfiguration<BillOfMaterial>
{
    public void Configure(EntityTypeBuilder<BillOfMaterial> builder)
    {
        builder.ToTable("BillOfMaterial");

        builder.HasKey(b => b.Id).HasName("PK_BillOfMaterial");
        builder.Property(b => b.Id).ValueGeneratedOnAdd();

                builder.Property(b => b.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(b => b.CompanyId)
            .HasConstraintName("FK_BillOfMaterial_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(b => b.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(b => b.BranchId)
            .HasConstraintName("FK_BillOfMaterial_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(b => b.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(b => b.PlantId)
            .HasConstraintName("FK_BillOfMaterial_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(b => b.BOMCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.BOMName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(b => b.ParentItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(b => b.ParentItemId)
            .HasConstraintName("FK_BillOfMaterial_ParentItem")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(b => b.ProfileId);
        builder.HasOne<ProfileMaster>()
            .WithMany()
            .HasForeignKey(b => b.ProfileId)
            .HasConstraintName("FK_BillOfMaterial_ProfileMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(b => b.VersionNo)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(b => b.BaseQuantity)
            .IsRequired()
            .HasColumnType("decimal(18,6)");

        builder.Property(b => b.BaseUomId).IsRequired();
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(b => b.BaseUomId)
            .HasConstraintName("FK_BillOfMaterial_BaseUom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(b => b.ProcessRouteId);
        builder.HasOne<ProcessRouteMaster>()
            .WithMany()
            .HasForeignKey(b => b.ProcessRouteId)
            .HasConstraintName("FK_BillOfMaterial_ProcessRouteMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(b => b.EffectiveFrom).IsRequired();
        builder.Property(b => b.EffectiveTo);

        builder.Property(b => b.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(b => b.StatusId)
            .HasConstraintName("FK_BillOfMaterial_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(b => b.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(b => b.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(b => b.IsDelete)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(b => b.CreatedBy).IsRequired();
        builder.Property(b => b.CreatedOn).IsRequired();

        builder.HasIndex(b => new { b.BranchId, b.BOMCode, b.VersionNo }, "UQ_BillOfMaterial_Version")
            .IsUnique()
            .HasFilter("[IsDelete] = 0");

        builder.HasIndex(b => new { b.PlantId, b.ParentItemId }, "UQ_BillOfMaterial_Default")
            .IsUnique()
            .HasFilter("[IsDefault] = 1 AND [IsActive] = 1 AND [IsDelete] = 0");
    }
}
