using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class PackingMaterialConfiguration : IEntityTypeConfiguration<PackingMaterial>
{
    public void Configure(EntityTypeBuilder<PackingMaterial> builder)
    {
        builder.ToTable("PackingMaterial");

        builder.HasKey(p => p.Id).HasName("PK_PackingMaterial");
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

        builder.Property(p => p.ItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(p => p.ItemId)
            .HasConstraintName("FK_PackingMaterial_ItemMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.StandardTareWeight)
            .HasColumnType("decimal(18,6)");

        builder.Property(p => p.TareWeightUomId);
        builder.HasOne<Uom>()
            .WithMany()
            .HasForeignKey(p => p.TareWeightUomId)
            .HasConstraintName("FK_PackingMaterial_Uom")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(p => p.CreatedOn).IsRequired();
        builder.Property(p => p.UpdatedBy);
        builder.Property(p => p.UpdatedOn);

        builder.HasIndex(p => p.ItemId)
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
