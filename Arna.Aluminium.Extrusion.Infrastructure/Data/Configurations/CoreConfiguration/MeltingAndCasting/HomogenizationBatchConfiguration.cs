using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class HomogenizationBatchConfiguration : IEntityTypeConfiguration<HomogenizationBatch>
{
    public void Configure(EntityTypeBuilder<HomogenizationBatch> builder)
    {
        builder.ToTable("HomogenizationBatch");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.BatchNo).HasMaxLength(50);
        builder.HasIndex(record => new { record.BranchId, record.PlantId, record.BatchNo }).IsUnique();
        builder.HasOne<MachineProcessMapping>().WithMany().HasForeignKey(record => record.FurnaceMachineProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TargetTemperature).HasPrecision(18, 3);
        builder.Property(record => record.ActualPeakTemperature).HasPrecision(18, 3);
        builder.Property(record => record.StartTime).HasPrecision(0);
        builder.Property(record => record.EndTime).HasPrecision(0);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.OperatorUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
