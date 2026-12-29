using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProcessRouteStepConfiguration : IEntityTypeConfiguration<ProcessRouteStep>
{
    public void Configure(EntityTypeBuilder<ProcessRouteStep> builder)
    {
        builder.ToTable("ProcessRouteStep");

        builder.HasKey(p => p.Id).HasName("PK_ProcessRouteStep");
        builder.Property(p => p.Id).ValueGeneratedOnAdd();

        builder.Property(p => p.ProcessRouteMasterId).IsRequired();
        builder.HasOne<ProcessRouteMaster>()
            .WithMany()
            .HasForeignKey(p => p.ProcessRouteMasterId)
            .HasConstraintName("FK_ProcessRouteStep_ProcessRouteMaster")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(p => p.SequenceNo).IsRequired();

        builder.Property(p => p.ProcessId).IsRequired();
        builder.HasOne<ProcessMaster>()
            .WithMany()
            .HasForeignKey(p => p.ProcessId)
            .HasConstraintName("FK_ProcessRouteStep_ProcessMaster")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.MachineTypeId);
        builder.HasOne<MachineType>()
            .WithMany()
            .HasForeignKey(p => p.MachineTypeId)
            .HasConstraintName("FK_ProcessRouteStep_MachineType")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.MachineId);
        builder.HasOne<Machine>()
            .WithMany()
            .HasForeignKey(p => p.MachineId)
            .HasConstraintName("FK_ProcessRouteStep_Machine")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.IsMandatory).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.IsQualityGate).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.QualityPlanCheckpointId);
        builder.Property(p => p.IsOutsourced).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.SetupTimeMinutes).HasColumnType("decimal(10,2)");
        builder.Property(p => p.RunTimeMinutes).HasColumnType("decimal(10,2)");

        builder.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(p => p.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValue(1);
        builder.Property(p => p.CreatedOn).IsRequired();
        builder.Property(p => p.UpdatedBy);
        builder.Property(p => p.UpdatedOn);

        builder.HasIndex(p => new { p.ProcessRouteMasterId, p.SequenceNo })
            .IsUnique()
            .HasFilter("[IsDelete] = 0");
    }
}
