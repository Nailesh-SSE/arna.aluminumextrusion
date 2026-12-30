using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class CoolingLogConfiguration : IEntityTypeConfiguration<CoolingLog>
{
    public void Configure(EntityTypeBuilder<CoolingLog> builder)
    {
        builder.ToTable("CoolingLog");
        builder.HasKey(e => e.Id).HasName("PK_CoolingLog");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_CoolingLog_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_CoolingLog_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_CoolingLog_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOperationId).IsRequired();
        builder.HasOne<ProductionOperation>().WithMany().HasForeignKey(e => e.ProductionOperationId).HasConstraintName("FK_CoolingLog_Operation").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ExtrusionRunId).IsRequired();
        builder.HasOne<ExtrusionRun>().WithMany().HasForeignKey(e => e.ExtrusionRunId).HasConstraintName("FK_CoolingLog_ExtrusionRun").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ExtrusionRunItemId);
        builder.HasOne<ExtrusionRunItem>().WithMany().HasForeignKey(e => e.ExtrusionRunItemId).HasConstraintName("FK_CoolingLog_ExtrusionRunItem").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.MachineId);
        builder.HasOne<Machine>().WithMany().HasForeignKey(e => e.MachineId).HasConstraintName("FK_CoolingLog_Machine").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.OperatorUserId).IsRequired();
        builder.HasOne<Users>().WithMany().HasForeignKey(e => e.OperatorUserId).HasConstraintName("FK_CoolingLog_OperatorUser").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.CoolingMethod).HasMaxLength(50);
        builder.Property(e => e.InputTemperature).HasColumnType("decimal(10,2)");
        builder.Property(e => e.OutputTemperature).HasColumnType("decimal(10,2)");
        builder.Property(e => e.CoolingMedium).HasMaxLength(50);
        builder.Property(e => e.Remarks).HasMaxLength(1000);
        builder.Property(e => e.TargetCoolingExitTemperature).HasColumnType("decimal(10,2)");
        builder.Property(e => e.TargetCoolingRate).HasColumnType("decimal(18,6)");
        builder.Property(e => e.ActualCoolingRate).HasColumnType("decimal(18,6)");
        builder.Property(e => e.FlowRate).HasColumnType("decimal(18,6)");
        builder.Property(e => e.CooledWeight).HasColumnType("decimal(18,3)");

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();
    }
}
