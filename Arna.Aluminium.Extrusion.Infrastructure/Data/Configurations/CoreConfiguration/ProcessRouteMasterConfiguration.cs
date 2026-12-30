using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProcessRouteMasterConfiguration : IEntityTypeConfiguration<ProcessRouteMaster>
{
    public void Configure(EntityTypeBuilder<ProcessRouteMaster> builder)
    {
        builder.ToTable("ProcessRouteMaster");

        builder.HasKey(p => p.Id).HasName("PK_ProcessRouteMaster");
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

                builder.Property(p => p.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(p => p.CompanyId)
            .HasConstraintName("FK_ProcessRouteMaster_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(p => p.BranchId).IsRequired();
        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(p => p.BranchId)
            .HasConstraintName("FK_ProcessRouteMaster_Branch")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.PlantId).IsRequired();
        builder.HasOne<Plant>()
            .WithMany()
            .HasForeignKey(p => p.PlantId)
            .HasConstraintName("FK_ProcessRouteMaster_Plant")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.RouteCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.RouteName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.ProfileId);
        builder.Property(p => p.VersionNo).IsRequired().HasDefaultValue(1);
        builder.Property(p => p.EffectiveFrom).IsRequired();
        builder.Property(p => p.EffectiveTo);

        builder.Property(p => p.StatusId).IsRequired();
        builder.HasOne<StatusMaster>()
            .WithMany()
            .HasForeignKey(p => p.StatusId)
            .HasConstraintName("FK_ProcessRouteMaster_StatusMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(p => p.CreatedOn).IsRequired();
        builder.Property(p => p.UpdatedBy);
        builder.Property(p => p.UpdatedOn);

        builder.HasIndex(p => new { p.PlantId, p.RouteCode, p.VersionNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
