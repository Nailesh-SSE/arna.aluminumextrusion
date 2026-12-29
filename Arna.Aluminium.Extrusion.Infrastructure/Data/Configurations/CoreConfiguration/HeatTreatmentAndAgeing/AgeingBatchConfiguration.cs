using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data.Configurations.CoreConfiguration;

public sealed class AgeingBatchConfiguration : IEntityTypeConfiguration<AgeingBatch>
{
    public void Configure(EntityTypeBuilder<AgeingBatch> builder)
    {
        builder.ToTable("AgeingBatch");
        builder.HasOne<Company>().WithMany().HasForeignKey(record => record.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(record => record.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Plant>().WithMany().HasForeignKey(record => record.PlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.Code).HasMaxLength(50);
        builder.HasIndex(record => new { record.BranchId, record.PlantId, record.Code }).IsUnique();
        builder.HasOne<Machine>().WithMany().HasForeignKey(record => record.FurnaceId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.ChargeDate).HasPrecision(0);
        builder.Property(record => record.StartTime).HasPrecision(0);
        builder.Property(record => record.EndTime).HasPrecision(0);
        builder.HasOne<StatusMaster>().WithMany().HasForeignKey(record => record.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AgeingPlan>().WithMany().HasForeignKey(record => record.AgeingPlanId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.TargetTemperature).HasPrecision(18, 3);
        builder.Property(record => record.ActualPeakTemperature).HasPrecision(18, 3);
        builder.HasOne<Users>().WithMany().HasForeignKey(record => record.OperatorUserId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(record => record.RowVersion).IsRowVersion();
    }
}
