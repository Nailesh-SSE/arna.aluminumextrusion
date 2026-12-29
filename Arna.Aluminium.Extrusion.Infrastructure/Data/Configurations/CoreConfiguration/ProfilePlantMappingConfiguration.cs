using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProfilePlantMappingConfiguration : IEntityTypeConfiguration<ProfilePlantMapping>
{
    public void Configure(EntityTypeBuilder<ProfilePlantMapping> builder)
    {
        builder.ToTable("ProfilePlantMapping");

        builder.HasKey(m => m.Id).HasName("PK_ProfilePlantMapping");
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

        builder.Property(m => m.ProfileId).IsRequired();
        builder.HasOne<ProfileMaster>()
            .WithMany()
            .HasForeignKey(m => m.ProfileId)
            .HasConstraintName("FK_ProfilePlantMapping_ProfileMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(m => m.PlantId)
            .HasConstraintName("FK_ProfilePlantMapping_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.DefaultProcessRouteId);
        builder.HasOne<ProcessRouteMaster>()
            .WithMany()
            .HasForeignKey(m => m.DefaultProcessRouteId)
            .HasConstraintName("FK_ProfilePlantMapping_ProcessRouteMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(m => m.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(m => m.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(m => m.CreatedOn).IsRequired();
        builder.Property(m => m.UpdatedBy);
        builder.Property(m => m.UpdatedOn);

        builder.HasIndex(m => new { m.ProfileId, m.PlantId })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
