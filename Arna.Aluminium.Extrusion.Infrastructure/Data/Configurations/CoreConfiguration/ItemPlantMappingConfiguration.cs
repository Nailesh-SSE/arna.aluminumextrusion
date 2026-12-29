using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ItemPlantMappingConfiguration : IEntityTypeConfiguration<ItemPlantMapping>
{
    public void Configure(EntityTypeBuilder<ItemPlantMapping> builder)
    {
        builder.ToTable("ItemPlantMapping");

        builder.HasKey(m => m.Id).HasName("PK_ItemPlantMapping");
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

        builder.Property(m => m.ItemId).IsRequired();
        builder.HasOne<ItemMaster>()
            .WithMany()
            .HasForeignKey(m => m.ItemId)
            .HasConstraintName("FK_ItemPlantMapping_ItemMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(m => m.PlantId)
            .HasConstraintName("FK_ItemPlantMapping_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.IsManufactured).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.IsPurchased).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.IsStocked).IsRequired().HasDefaultValue(true);

        builder.Property(m => m.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(m => m.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(m => m.CreatedOn).IsRequired();
        builder.Property(m => m.UpdatedBy);
        builder.Property(m => m.UpdatedOn);

        builder.HasIndex(m => new { m.ItemId, m.PlantId })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
