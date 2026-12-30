using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public class ProductionOperationConfiguration : IEntityTypeConfiguration<ProductionOperation>
{
    public void Configure(EntityTypeBuilder<ProductionOperation> builder)
    {
        builder.ToTable("ProductionOperation");
        builder.HasKey(e => e.Id).HasName("PK_ProductionOperation");
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

                builder.Property(e => e.CompanyId);
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .HasConstraintName("FK_ProductionOperation_Company")
            .OnDelete(DeleteBehavior.Restrict);
builder.Property(e => e.BranchId).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(e => e.BranchId).HasConstraintName("FK_ProductionOperation_Branch").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PlantId).IsRequired();
        builder.HasOne<Plant>().WithMany().HasForeignKey(e => e.PlantId).HasConstraintName("FK_ProductionOperation_Plant").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProductionOrderItemId).IsRequired();
        builder.HasOne<ProductionOrderItem>().WithMany().HasForeignKey(e => e.ProductionOrderItemId).HasConstraintName("FK_ProductionOperation_ProductionOrderItem").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ProcessRouteStepId).IsRequired();
        builder.HasOne<ProcessRouteStep>().WithMany().HasForeignKey(e => e.ProcessRouteStepId).HasConstraintName("FK_ProductionOperation_ProcessRouteStep").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.SequenceNo).IsRequired();

        builder.Property(e => e.ProcessId).IsRequired();
        builder.HasOne<ProcessMaster>().WithMany().HasForeignKey(e => e.ProcessId).HasConstraintName("FK_ProductionOperation_Process").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.MachineId);
        builder.HasOne<Machine>().WithMany().HasForeignKey(e => e.MachineId).HasConstraintName("FK_ProductionOperation_Machine").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.StatusId).IsRequired();
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(e => e.StatusId).HasConstraintName("FK_ProductionOperation_Status").OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ActualStart);
        builder.Property(e => e.ActualEnd);
        builder.Property(e => e.ScheduleStatus).HasMaxLength(30);
        builder.Property(e => e.VarianceMinutes);
        builder.Property(e => e.StartScheduleStatus).HasMaxLength(30);
        builder.Property(e => e.FinishScheduleStatus).HasMaxLength(30);
        builder.Property(e => e.StartVarianceMinutes);
        builder.Property(e => e.FinishVarianceMinutes);

        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.IsDelete).IsRequired().HasDefaultValue(false);
        builder.Property(e => e.CreatedBy).IsRequired();
        builder.Property(e => e.CreatedOn).IsRequired();
    }
}
